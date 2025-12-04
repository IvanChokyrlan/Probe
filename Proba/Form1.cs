using Spire.Doc;
using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;
using YourProjectNamespace;

namespace Proba
{
    public partial class Form1 : Form
    {
        private readonly FileProcessor _processor = new FileProcessor();

        private bool isUpdatingCheckState = false;
        private string _currentSourcePath = string.Empty;
        private bool isUpdatingSelectAll = false;
        private Point _lvSourceFilesClickLocation;

        // Навігація
        private string _currentDayFolderPath;
        private DateTime _currentDate;
        private string _currentSurname;

        // Блокування подій для чекбокса "Вибрати все"
        private bool isUpdatingTaskSelectAll = false;

        public Form1()
        {
            InitializeComponent();
            _processor.OnLogMessage += LogToLogListView;

            if (panelNavigation != null) panelNavigation.Visible = false;

            if (btnNavBack != null) btnNavBack.Click += (s, e) => NavigateDate(-1);
            if (btnNavForward != null) btnNavForward.Click += (s, e) => NavigateDate(1);
            if (btnNavOpenSource != null) btnNavOpenSource.Click += BtnOpenSource_Click;
            if (btnNavOpenFile != null) btnNavOpenFile.Click += BtnOpenFile_Click;

            // Підписка на таблиці чек-листа
            if (dgvTab1 != null) dgvTab1.CellContentClick += DgvTask_CellContentClick;
            if (dgvTab2 != null) dgvTab2.CellContentClick += DgvTask_CellContentClick;
            if (dgvTab3 != null) dgvTab3.CellContentClick += DgvTask_CellContentClick;

            if (chkTaskSelectAll != null) chkTaskSelectAll.CheckedChanged += chkTaskSelectAll_CheckedChanged;
            if (tabControl2 != null) tabControl2.SelectedIndexChanged += TabControl2_SelectedIndexChanged;

            InitializePaths();
            SetupControlsFromSettings();
            SetupListViews();
            RefreshTaskTabs(); // Заповнення таблиць

            if (this.lvSourceFiles != null)
            {
                this.lvSourceFiles.KeyDown += ListView_KeyDown;
                this.lvSourceFiles.DoubleClick += lvSourceFiles_DoubleClick;
                this.lvSourceFiles.ItemChecked += lvSourceFiles_ItemChecked;
                this.lvSourceFiles.MouseDown += lvSourceFiles_MouseDown;
                this.lvSourceFiles.ItemCheck += lvSourceFiles_ItemCheck;
            }
            else LogToLogListView("❌ Критична помилка: 'lvSourceFiles' не знайдено.");

            if (this.rbFileOperationMove != null) this.rbFileOperationMove.CheckedChanged += RadioButton_FileOperation_CheckedChanged;
            if (this.rbFileOperationCopy != null) this.rbFileOperationCopy.CheckedChanged += RadioButton_FileOperation_CheckedChanged;
            if (this.rbFileOperationNone != null) this.rbFileOperationNone.CheckedChanged += RadioButton_FileOperation_CheckedChanged;
            if (this.cbArchiveSource != null) this.cbArchiveSource.CheckedChanged += CbArchiveSource_CheckedChanged;


        }

        // -----------------------------------------------------------------
        // === ЛОГІКА ЧЕК-ЛИСТА (TAB CONTROL 2) ===
        // -----------------------------------------------------------------


        public void RefreshTaskTabs()
        {
            if (dgvTab1 == null || dgvTab2 == null || dgvTab3 == null) return;
            RefreshSingleGrid(dgvTab1, 1);
            RefreshSingleGrid(dgvTab2, 2);
            RefreshSingleGrid(dgvTab3, 3);
            UpdateTaskSelectAllState();
        }

        private void RefreshSingleGrid(DataGridView dgv, int optionIndex)
        {
            dgv.Rows.Clear();
            var prefs = _processor.Settings.OrganizationPreferences;
            var status = _processor.Settings.TasksStatus;
            var sortedOrgs = prefs.Keys.OrderBy(k => k).ToList();

            foreach (string orgName in sortedOrgs)
            {
                var options = prefs[orgName];
                bool showInThisTab = false;

                if (optionIndex == 1 && options.Option1) showInThisTab = true;
                if (optionIndex == 2 && options.Option2) showInThisTab = true;
                if (optionIndex == 3 && options.Option3) showInThisTab = true;

                if (showInThisTab)
                {
                    if (!status.ContainsKey(orgName)) status[orgName] = new OrgTaskStatus();
                    var st = status[orgName];
                    bool isChecked = false;
                    string date = "";

                    if (optionIndex == 1) isChecked = st.IsTab1Checked;
                    if (optionIndex == 2) { isChecked = st.IsTab2Checked; date = st.Tab2Date; }
                    if (optionIndex == 3) { isChecked = st.IsTab3Checked; date = st.Tab3Date; }

                    if (optionIndex == 2 || optionIndex == 3)
                        dgv.Rows.Add(orgName, isChecked, date);
                    else
                        dgv.Rows.Add(orgName, isChecked);
                }
            }
        }

        private void DgvTask_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            var dgv = sender as DataGridView;
            if (dgv == null || e.RowIndex < 0 || e.ColumnIndex != 1) return;

            dgv.CommitEdit(DataGridViewDataErrorContexts.Commit); // Фіксуємо зміну

            string orgName = dgv.Rows[e.RowIndex].Cells[0].Value.ToString();
            bool isChecked = Convert.ToBoolean(dgv.Rows[e.RowIndex].Cells[1].Value);

            if (!_processor.Settings.TasksStatus.ContainsKey(orgName))
                _processor.Settings.TasksStatus[orgName] = new OrgTaskStatus();

            var status = _processor.Settings.TasksStatus[orgName];
            bool cancelChange = false;

            if (dgv == dgvTab1)
            {
                status.IsTab1Checked = isChecked;
            }
            else if (dgv == dgvTab2 || dgv == dgvTab3)
            {
                if (isChecked)
                {
                    string newDate = DateTime.Now.ToString("dd.MM");
                    if (dgv == dgvTab2) { status.IsTab2Checked = true; status.Tab2Date = newDate; }
                    if (dgv == dgvTab3) { status.IsTab3Checked = true; status.Tab3Date = newDate; }
                    dgv.Rows[e.RowIndex].Cells[2].Value = newDate;
                }
                else
                {
                    var result = MessageBox.Show($"Зняти відмітку з '{orgName}'?", "Підтвердження", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result == DialogResult.Yes)
                    {
                        if (dgv == dgvTab2) { status.IsTab2Checked = false; status.Tab2Date = ""; }
                        if (dgv == dgvTab3) { status.IsTab3Checked = false; status.Tab3Date = ""; }
                        dgv.Rows[e.RowIndex].Cells[2].Value = "";
                    }
                    else
                    {
                        cancelChange = true;
                    }
                }
            }

            if (cancelChange)
            {
                // Повертаємо галочку назад
                dgv.Rows[e.RowIndex].Cells[1].Value = true;
                dgv.CancelEdit(); // Скасовуємо редагування
            }
            else
            {
                _processor.SaveSettings();
            }

            UpdateTaskSelectAllState();
        }

        private void TabControl2_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateTaskSelectAllState();
        }

        private void chkTaskSelectAll_CheckedChanged(object sender, EventArgs e)
        {
            if (isUpdatingTaskSelectAll) return;

            DataGridView activeDgv = GetActiveDgv();
            if (activeDgv == null || activeDgv.Rows.Count == 0) return;

            bool checkState = chkTaskSelectAll.Checked;
            string dateStr = checkState ? DateTime.Now.ToString("dd.MM") : "";

            if (!checkState)
            {
                if (MessageBox.Show("Зняти всі відмітки?", "Увага", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
                {
                    isUpdatingTaskSelectAll = true;
                    chkTaskSelectAll.Checked = true;
                    isUpdatingTaskSelectAll = false;
                    return;
                }
            }

            foreach (DataGridViewRow row in activeDgv.Rows)
            {
                string orgName = row.Cells[0].Value.ToString();
                row.Cells[1].Value = checkState;

                if (activeDgv.ColumnCount > 2) row.Cells[2].Value = dateStr;

                if (!_processor.Settings.TasksStatus.ContainsKey(orgName))
                    _processor.Settings.TasksStatus[orgName] = new OrgTaskStatus();

                var status = _processor.Settings.TasksStatus[orgName];

                if (activeDgv == dgvTab1) status.IsTab1Checked = checkState;
                if (activeDgv == dgvTab2) { status.IsTab2Checked = checkState; status.Tab2Date = dateStr; }
                if (activeDgv == dgvTab3) { status.IsTab3Checked = checkState; status.Tab3Date = dateStr; }
            }

            _processor.SaveSettings();
        }

        private DataGridView GetActiveDgv()
        {
            if (tabControl2.SelectedTab == page711) return dgvTab1;
            if (tabControl2.SelectedTab == page75tfd) return dgvTab2;
            if (tabControl2.SelectedTab == pageOther) return dgvTab3;
            return null;
        }

        private void UpdateTaskSelectAllState()
        {
            DataGridView activeDgv = GetActiveDgv();
            if (activeDgv == null || activeDgv.Rows.Count == 0)
            {
                isUpdatingTaskSelectAll = true;
                if (chkTaskSelectAll != null) chkTaskSelectAll.Checked = false;
                isUpdatingTaskSelectAll = false;
                return;
            }

            bool allChecked = true;
            foreach (DataGridViewRow row in activeDgv.Rows)
            {
                if (!Convert.ToBoolean(row.Cells[1].Value))
                {
                    allChecked = false;
                    break;
                }
            }

            isUpdatingTaskSelectAll = true;
            if (chkTaskSelectAll != null) chkTaskSelectAll.Checked = allChecked;
            isUpdatingTaskSelectAll = false;
        }

        private void btnExtraOptions_Click(object sender, EventArgs e)
        {
            using (var orgSettingsForm = new OrgSettingsForm(_processor))
            {
                if (orgSettingsForm.ShowDialog() == DialogResult.OK)
                {
                    LogToLogListView("ℹ️ Налаштування організацій оновлено.");
                    RefreshTaskTabs();
                }
            }
        }

        // -----------------------------------------------------------------
        // === НАВІГАЦІЯ (ДАТИ) ===
        // -----------------------------------------------------------------
        private void TryInitNavigation(string targetPath)
        {
            if (panelNavigation == null) return;
            try
            {
                DirectoryInfo dirInfo = new DirectoryInfo(targetPath);
                if (dirInfo.Name.Equals("На 71 ПУСЗ", StringComparison.OrdinalIgnoreCase))
                {
                    DirectoryInfo dayDir = dirInfo.Parent;
                    if (dayDir != null)
                    {
                        string folderName = dayDir.Name;
                        string datePart = folderName.Split(' ')[0];

                        if (DateTime.TryParseExact(datePart, "dd.MM", null, DateTimeStyles.None, out DateTime parsedDate))
                        {
                            int year = DateTime.Now.Year;
                            if (dayDir.Parent != null)
                            {
                                string monthFolderName = dayDir.Parent.Name;
                                string yearPart = monthFolderName.Split(' ').Last();
                                int.TryParse(yearPart, out year);
                            }

                            _currentDate = new DateTime(year, parsedDate.Month, parsedDate.Day);
                            _currentDayFolderPath = dayDir.FullName;
                            _currentSurname = folderName.Substring(datePart.Length).Trim();

                            if (lblNavDate != null) lblNavDate.Text = folderName;
                            panelNavigation.Visible = true;
                            return;
                        }
                    }
                }
            }
            catch { }
            panelNavigation.Visible = false;
        }

        private void NavigateDate(int days)
        {
            DateTime newDate = _currentDate.AddDays(days);
            string newDateStr = newDate.ToString("dd.MM");
            DirectoryInfo currentMonthDir = Directory.GetParent(_currentDayFolderPath);
            if (currentMonthDir == null || currentMonthDir.Parent == null) return;
            string rootDir = currentMonthDir.Parent.FullName;

            var ukrCulture = new CultureInfo("uk-UA");
            string monthName = newDate.ToString("MMMM", ukrCulture);
            monthName = char.ToUpper(monthName[0]) + monthName.Substring(1);
            string newMonthFolderName = $"{newDate.Month:D2} {monthName} {newDate.Year}";
            string targetMonthPath = Path.Combine(rootDir, newMonthFolderName);

            string foundDayPath = null;
            if (Directory.Exists(targetMonthPath))
            {
                var matchingDirs = Directory.GetDirectories(targetMonthPath, $"{newDateStr} *");
                if (matchingDirs.Any()) foundDayPath = matchingDirs.First();
            }

            if (foundDayPath != null) SwitchToFolder(foundDayPath);
            else if (days > 0) CreateNewDateFolder(newDate, targetMonthPath);
            else MessageBox.Show($"Папку за {newDateStr} не знайдено.", "Інфо");
        }

        private void CreateNewDateFolder(DateTime newDate, string targetMonthPath)
        {
            string newDateStr = newDate.ToString("dd.MM");
            string newSurname = ShowInputDialog($"Введіть прізвище для {newDateStr}:", "Нова зміна", _currentSurname);
            if (string.IsNullOrWhiteSpace(newSurname)) return;

            string newDayFolderName = $"{newDateStr} {newSurname}";
            string newFullPath = Path.Combine(targetMonthPath, newDayFolderName);

            try
            {
                Directory.CreateDirectory(newFullPath);
                string newTarget = Path.Combine(newFullPath, "На 71 ПУСЗ");
                Directory.CreateDirectory(newTarget);
                string newSourceDir = Path.Combine(newFullPath, "вихідний");
                Directory.CreateDirectory(newSourceDir);

                string oldSourceDir = Path.Combine(_currentDayFolderPath, "вихідний");
                if (Directory.Exists(oldSourceDir))
                {
                    foreach (var file in Directory.GetFiles(oldSourceDir))
                        File.Copy(file, Path.Combine(newSourceDir, Path.GetFileName(file)), true);
                    LogToLogListView($"✅ Створено: {newDayFolderName}");
                }
                SwitchToFolder(newFullPath);
            }
            catch (Exception ex) { MessageBox.Show($"Помилка: {ex.Message}"); }
        }

        private void SwitchToFolder(string newDayPath)
        {
            string newTarget = Path.Combine(newDayPath, "На 71 ПУСЗ");
            if (!Directory.Exists(newTarget)) Directory.CreateDirectory(newTarget);
            this.txtTargetFolder.Text = newTarget;
            _processor.Settings.LastTargetPath = newTarget;
            _processor.SaveSettings();
            ScanAndDisplaySubFolders(newTarget);
        }

        private void BtnOpenSource_Click(object sender, EventArgs e)
        {
            string p = Path.Combine(_currentDayFolderPath, "вихідний");
            if (Directory.Exists(p)) Process.Start("explorer.exe", p);
            else MessageBox.Show("Папка 'вихідний' не існує!");
        }

        private void BtnOpenFile_Click(object sender, EventArgs e)
        {
            string p = Path.Combine(_currentDayFolderPath, "вихідний");
            if (!Directory.Exists(p)) return;
            var files = Directory.GetFiles(p, "01_2610_*");
            if (files.Any()) try { Process.Start(new ProcessStartInfo(files.First()) { UseShellExecute = true }); } catch { }
            else MessageBox.Show("Файл '01_2610...' не знайдено.");
        }

        private string ShowInputDialog(string text, string caption, string defaultText)
        {
            Form prompt = new Form() { Width = 300, Height = 150, FormBorderStyle = FormBorderStyle.FixedDialog, Text = caption, StartPosition = FormStartPosition.CenterScreen, MaximizeBox = false, MinimizeBox = false };
            Label textLabel = new Label() { Left = 20, Top = 20, Text = text, AutoSize = true };
            TextBox textBox = new TextBox() { Left = 20, Top = 50, Width = 240, Text = defaultText };
            Button confirmation = new Button() { Text = "OK", Left = 180, Width = 80, Top = 80, DialogResult = DialogResult.OK };
            prompt.Controls.Add(textLabel); prompt.Controls.Add(textBox); prompt.Controls.Add(confirmation);
            prompt.AcceptButton = confirmation;
            return prompt.ShowDialog() == DialogResult.OK ? textBox.Text : "";
        }

        // -----------------------------------------------------------------
        // === ІНІЦІАЛІЗАЦІЯ ТА UI ===
        // -----------------------------------------------------------------

        private void InitializePaths()
        {
            if (this.txtTargetFolder != null)
            {
                string lastTargetPath = _processor.Settings.LastTargetPath;
                if (!string.IsNullOrWhiteSpace(lastTargetPath) && Directory.Exists(lastTargetPath))
                {
                    this.txtTargetFolder.Text = lastTargetPath;
                    LogToLogListView($"✅ Завантажено шлях: {lastTargetPath}");
                    ScanAndDisplaySubFolders(lastTargetPath);
                }
            }
        }

        private void SetupControlsFromSettings()
        {
            SetFileOperationMode(_processor.Settings.LastFileOperation);
            if (this.cbArchiveSource != null)
                this.cbArchiveSource.Checked = _processor.Settings.LastArchiveSourceState;
        }

        private void SetFileOperationMode(FileOperationMode mode)
        {
            if (this.rbFileOperationCopy != null) this.rbFileOperationCopy.Checked = (mode == FileOperationMode.Copy);
            if (this.rbFileOperationMove != null) this.rbFileOperationMove.Checked = (mode == FileOperationMode.Move);
            if (this.rbFileOperationNone != null) this.rbFileOperationNone.Checked = (mode == FileOperationMode.None);
        }

        private void SetupListViews()
        {
            if (this.lvLog != null)
            {
                this.lvLog.FullRowSelect = true;
                if (this.lvLog.Columns.Count == 0)
                {
                    this.lvLog.View = View.Details;
                    this.lvLog.Columns.Add("Час", 60);
                    this.lvLog.Columns.Add("Повідомлення", 449);
                }
                this.lvLog.KeyDown += ListView_KeyDown;
            }

            if (this.lvFiles != null)
            {
                this.lvFiles.FullRowSelect = true;
                this.lvFiles.AllowDrop = true;
                this.lvFiles.DragEnter += lvFiles_DragEnter;
                this.lvFiles.DragDrop += lvFiles_DragDrop;
                if (this.lvFiles.Columns.Count == 0)
                {
                    this.lvFiles.View = View.Details;
                    this.lvFiles.Columns.Add("Статус", 48);
                    this.lvFiles.Columns.Add("Об'єкт", 400);
                }
                this.lvFiles.KeyDown += ListView_KeyDown;
            }

            if (this.lvSourceFiles != null)
            {
                this.lvSourceFiles.FullRowSelect = true;
                this.lvSourceFiles.CheckBoxes = true;
                if (this.lvSourceFiles.Columns.Count == 0)
                {
                    this.lvSourceFiles.View = View.Details;
                    this.lvSourceFiles.Columns.Add("Файл", 188);
                }
            }
        }

        private void RadioButton_FileOperation_CheckedChanged(object sender, EventArgs e)
        {
            if (((RadioButton)sender).Checked)
            {
                _processor.Settings.LastFileOperation = GetSelectedFileOperationMode();
                _processor.SaveSettings();
            }
        }

        private void CbArchiveSource_CheckedChanged(object sender, EventArgs e)
        {
            if (this.cbArchiveSource != null)
            {
                _processor.Settings.LastArchiveSourceState = this.cbArchiveSource.Checked;
                _processor.SaveSettings();
            }
        }

        // -----------------------------------------------------------------
        // === ДРУК ===
        // -----------------------------------------------------------------

        private void PrintFile(string filePath, System.Drawing.Printing.PrinterSettings settings, bool firstPageOnly)
        {
            string extension = Path.GetExtension(filePath).ToLowerInvariant();
            if (string.IsNullOrEmpty(settings.PrinterName)) { LogToLogListView("❌ Немає принтера."); return; }

            try
            {
                if (extension == ".docx" || extension == ".doc" || extension == ".rtf" || extension == ".odt")
                {
                    using (Document doc = new Document())
                    {
                        doc.LoadFromFile(filePath);
                        if (firstPageOnly)
                        {
                            settings.PrintRange = PrintRange.SomePages;
                            settings.FromPage = 1;
                            settings.ToPage = 1;
                            doc.PrintDocument.PrinterSettings = settings;
                            doc.PrintDocument.Print();
                            LogToLogListView($"🖨️ DOC (1 стор): '{Path.GetFileName(filePath)}'");
                        }
                        else
                        {
                            int pageCount = doc.GetPageCount();
                            if (pageCount > 2) { LogToLogListView($"❌ Пропущено (>2 стор): '{Path.GetFileName(filePath)}'"); return; }
                            doc.PrintDocument.PrinterSettings = settings;
                            doc.PrintDocument.Print();
                            LogToLogListView($"🖨️ DOC ({pageCount} стор): '{Path.GetFileName(filePath)}'");
                        }
                    }
                }
                else if (extension == ".pdf")
                {
                    PrintPdfWithSystem(filePath, settings);
                }
                else if (extension == ".txt")
                {
                    PrintTextFile(filePath, settings, firstPageOnly);
                }
            }
            catch (Exception ex) { LogToLogListView($"❌ Помилка друку: {ex.Message}"); }
        }

        private void PrintPdfWithSystem(string filePath, System.Drawing.Printing.PrinterSettings settings)
        {
            try
            {
                int pageCount = GetPdfPageCount(filePath);
                if (pageCount > 2) { LogToLogListView($"❌ PDF Пропущено (>2 стор): '{Path.GetFileName(filePath)}'"); return; }

                Process.Start(new ProcessStartInfo
                {
                    Verb = "print",
                    FileName = filePath,
                    UseShellExecute = true,
                    CreateNoWindow = true,
                    WindowStyle = ProcessWindowStyle.Hidden
                }).WaitForInputIdle(3000);
                LogToLogListView($"🖨️ PDF: '{Path.GetFileName(filePath)}'");
            }
            catch (Exception ex) { LogToLogListView($"❌ Помилка PDF: {ex.Message}"); }
        }

        private int GetPdfPageCount(string filePath)
        {
            try { using (StreamReader r = new StreamReader(filePath)) return Math.Max(1, System.Text.RegularExpressions.Regex.Matches(r.ReadToEnd(), @"/Type\s*/Page\b").Count); } catch { return 1; }
        }

        private void PrintTextFile(string filePath, System.Drawing.Printing.PrinterSettings settings, bool firstPageOnly)
        {
            try
            {
                string content = File.ReadAllText(filePath);
                if (!firstPageOnly && EstimateTextPages(content) > 2) { LogToLogListView($"❌ TXT Пропущено."); return; }

                using (PrintDocument pd = new PrintDocument())
                {
                    pd.PrinterSettings = settings;
                    pd.DocumentName = Path.GetFileName(filePath);
                    string[] lines = content.Split('\n');
                    int curLine = 0;

                    pd.PrintPage += (s, e) =>
                    {
                        float y = e.MarginBounds.Top;
                        Font font = new Font("Arial", 10);
                        float h = font.GetHeight(e.Graphics);
                        while (y + h < e.MarginBounds.Bottom && curLine < lines.Length)
                        {
                            e.Graphics.DrawString(lines[curLine++], font, Brushes.Black, e.MarginBounds.Left, y);
                            y += h;
                        }
                        e.HasMorePages = !firstPageOnly && curLine < lines.Length;
                    };
                    pd.Print();
                    LogToLogListView($"🖨️ TXT: '{Path.GetFileName(filePath)}'");
                }
            }
            catch (Exception ex) { LogToLogListView($"❌ Помилка TXT: {ex.Message}"); }
        }

        private int EstimateTextPages(string content) => Math.Max(1, (int)Math.Ceiling(content.Split('\n').Length / 60.0));
        private string GetDuplexDescription(System.Drawing.Printing.Duplex d) => d.ToString();

        private async void btnPrintAndSort_Click(object sender, EventArgs e)
        {
            if (this.lvSourceFiles.Items.Count == 0) { MessageBox.Show("Список порожній."); return; }
            System.Drawing.Printing.PrinterSettings settings;
            bool firstPageOnly;

            using (PrintOptionsForm f = new PrintOptionsForm(_processor.Settings))
            {
                if (f.ShowDialog() != DialogResult.OK) return;
                settings = f.SelectedSettings;
                firstPageOnly = f.FirstPageOnly;
                _processor.SaveSettings();
            }

            LogToLogListView($"==== 🖨️ ДРУК ====");
            var items = this.lvSourceFiles.Items.Cast<ListViewItem>().Where(i => !i.Checked && File.Exists(i.Tag?.ToString())).ToList();

            if (!items.Any()) { LogToLogListView("⚠️ Немає файлів."); return; }

            this.Cursor = Cursors.WaitCursor;
            await Task.Run(() => { foreach (var i in items) { LogSafe($"Обробка: {i.Text}"); PrintFile(i.Tag.ToString(), settings, firstPageOnly); } });
            this.Cursor = Cursors.Default;

            foreach (var i in items) i.Checked = true;
            LogToLogListView("==== 🔄 СОРТУВАННЯ ====");
            btnApplyChanges_Click(sender, e);
        }

        // UI & Helpers
        private void lvSourceFiles_MouseDown(object sender, MouseEventArgs e) => _lvSourceFilesClickLocation = e.Location;
        private void lvSourceFiles_ItemCheck(object sender, ItemCheckEventArgs e) { if (!isUpdatingCheckState && !isUpdatingSelectAll && lvSourceFiles.HitTest(_lvSourceFilesClickLocation).Location != ListViewHitTestLocations.StateImage) e.NewValue = e.CurrentValue; }
        private void lvSourceFiles_DoubleClick(object sender, EventArgs e) { if (lvSourceFiles.SelectedItems.Count > 0) OpenFileFromItem(lvSourceFiles.SelectedItems[0]); }
        private void OpenFileFromItem(ListViewItem item) { try { Process.Start(new ProcessStartInfo(item.Tag.ToString()) { UseShellExecute = true }); } catch { } }
        private void lvSourceFiles_ItemChecked(object sender, ItemCheckedEventArgs e) { if (isUpdatingCheckState) return; isUpdatingCheckState = true; string txt = e.Item.Text.Trim(); e.Item.Text = e.Item.Checked ? (txt.StartsWith("+ ") ? txt : "+ " + txt) : (txt.StartsWith("+ ") ? txt.Substring(2) : txt); isUpdatingCheckState = false; if (!isUpdatingSelectAll) UpdateSelectAllCheckboxState(); }
        private void chkSelectAllFiles_CheckedChanged(object sender, EventArgs e) { if (isUpdatingSelectAll) return; isUpdatingSelectAll = true; lvSourceFiles.BeginUpdate(); foreach (ListViewItem i in lvSourceFiles.Items) i.Checked = ((CheckBox)sender).Checked; lvSourceFiles.EndUpdate(); isUpdatingSelectAll = false; }
        private void UpdateSelectAllCheckboxState() { if (chkSelectAllFiles == null || lvSourceFiles.Items.Count == 0) return; bool all = lvSourceFiles.Items.Cast<ListViewItem>().All(i => i.Checked); if (chkSelectAllFiles.Checked != all) { isUpdatingSelectAll = true; chkSelectAllFiles.Checked = all; isUpdatingSelectAll = false; } }
        private void LogToLogListView(string msg) { if (lvLog.InvokeRequired) lvLog.Invoke(new Action(() => LogToLogListView(msg))); else { var i = new ListViewItem(new[] { DateTime.Now.ToString("HH:mm:ss"), msg }); if (msg.Contains("❌")) i.BackColor = Color.LightCoral; else if (msg.Contains("✅")) i.BackColor = Color.LightGreen; lvLog.Items.Add(i); lvLog.EnsureVisible(lvLog.Items.Count - 1); } }
        private void LogToFilesListView(string ico, string msg) { if (lvFiles.InvokeRequired) lvFiles.Invoke(new Action(() => LogToFilesListView(ico, msg))); else { lvFiles.Items.Add(new ListViewItem(new[] { ico, msg })); lvFiles.EnsureVisible(lvFiles.Items.Count - 1); } }
        private void LogSafe(string m) => LogToLogListView(m);
        private void LogToFilesSafe(string i, string m) => LogToFilesListView(i, m);
        private void ListView_KeyDown(object sender, KeyEventArgs e) { if (e.Control && e.KeyCode == Keys.C) { /* Copy logic */ } }
        private FileOperationMode GetSelectedFileOperationMode() { if (rbFileOperationCopy.Checked) return FileOperationMode.Copy; if (rbFileOperationNone.Checked) return FileOperationMode.None; return FileOperationMode.Move; }
        private SortingMode GetSelectedSortingMode() => SortingMode.KeywordsOnly;

        private void btnSelectFolder_Click(object sender, EventArgs e)
        {
            using (var d = new FolderBrowserDialog())
            {
                // Якщо поточна папка існує, відкриваємо діалог на ній
                if (Directory.Exists(txtTargetFolder.Text))
                    d.SelectedPath = txtTargetFolder.Text;

                if (d.ShowDialog() == DialogResult.OK && !string.IsNullOrWhiteSpace(d.SelectedPath))
                {
                    string selectedPath = d.SelectedPath;

                    // Отримуємо тільки назву папки (без повного шляху)
                    string dirName = new DirectoryInfo(selectedPath).Name;

                    // 🚀 ВАЛІДАЦІЯ: Перевіряємо правильність назви
                    // 1. Це папка "На 71 ПУСЗ"
                    // 2. АБО назва починається з дати (наприклад "16.11...")
                    bool isValid = dirName.Equals("На 71 ПУСЗ", StringComparison.OrdinalIgnoreCase) ||
                                   System.Text.RegularExpressions.Regex.IsMatch(dirName, @"^\d{2}\.\d{2}.*$");

                    if (!isValid)
                    {
                        MessageBox.Show(
                            "⚠️ Увага! Ви обрали папку з неправильним форматом.\n\n" +
                            "Програма очікує папку зміни або цільову папку:\n" +
                            "1. 📅 \"dd.MM Прізвище\" (напр. 16.11 Петренко)\n" +
                            "2. 📂 \"На 71 ПУСЗ\"\n\n" +
                            "Будь ласка, оберіть коректну папку.",
                            "Помилка вибору папки",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );

                        return; // ⛔ Зупиняємо виконання, не зберігаємо цю папку
                    }

                    // Якщо все добре - зберігаємо
                    txtTargetFolder.Text = selectedPath;
                    _processor.Settings.LastTargetPath = selectedPath;
                    _processor.SaveSettings();

                    LogToLogListView($"✅ Обрано папку: {selectedPath}");
                    ScanAndDisplaySubFolders(selectedPath);
                }
            }
        }
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LogToLogListView("🔄 Повне оновлення стану програми...");

            // 1. Перезавантажуємо "мозок" (читаємо JSON файли заново)
            _processor.ReloadAllData();

            // 2. Оновлюємо інтерфейс налаштувань (галочки Copy/Move, Архів)
            SetupControlsFromSettings();

            // 3. Оновлюємо таблиці чек-листів (вдруг змінилися організації або статус)
            RefreshTaskTabs();

            // 4. Оновлюємо списки файлів і папок
            if (Directory.Exists(txtTargetFolder.Text))
            {
                // Це також оновить навігацію (дати)
                ScanAndDisplaySubFolders(txtTargetFolder.Text);
            }

            if (Directory.Exists(_currentSourcePath))
            {
                LoadSourceFiles(_currentSourcePath);
            }

            LogToLogListView("✅ Оновлення завершено.");
        }
        private void btnOpenTarget_Click(object sender, EventArgs e) { if (Directory.Exists(txtTargetFolder.Text)) Process.Start("explorer.exe", txtTargetFolder.Text); }

        private void ScanAndDisplaySubFolders(string path)
        {
            TryInitNavigation(path);
            if (flowLayoutPanelFolders == null) return;
            flowLayoutPanelFolders.Controls.Clear();
            if (!Directory.Exists(path)) return;
            foreach (var d in Directory.GetDirectories(path)) { try { int c = Directory.GetFiles(d).Count(f => (File.GetAttributes(f) & FileAttributes.Hidden) == 0); if (c > 0) { var b = new Button { Text = $"{Path.GetFileName(d)} - {c}", Tag = d, AutoSize = true, Margin = new Padding(5) }; b.Click += SubFolderButton_Click; b.MouseDown += SubFolderButton_MouseDown; flowLayoutPanelFolders.Controls.Add(b); } } catch { } }
        }
        private void SubFolderButton_Click(object s, EventArgs e) { string p = ((Button)s).Tag.ToString(); if (Directory.Exists(p)) { _currentSourcePath = p; LoadSourceFiles(p); } }
        private void SubFolderButton_MouseDown(object s, MouseEventArgs e) { if (e.Button == MouseButtons.Right) { string p = ((Button)s).Tag.ToString(); if (Directory.Exists(p)) Process.Start("explorer.exe", p); } }
        private void LoadSourceFiles(string p) { lvSourceFiles.Items.Clear(); if (!Directory.Exists(p)) return; try { var files = Directory.GetFiles(p, "*", SearchOption.TopDirectoryOnly); lvSourceFiles.BeginUpdate(); isUpdatingCheckState = true; foreach (var f in files) { var i = new ListViewItem(Path.GetFileName(f)) { Tag = f }; if (i.Text.StartsWith("+ ")) i.Checked = true; lvSourceFiles.Items.Add(i); } LogToLogListView($"✅ Знайдено {files.Length} файлів."); } catch { } finally { isUpdatingCheckState = false; lvSourceFiles.EndUpdate(); UpdateSelectAllCheckboxState(); } }

        private void btnEditRules_Click(object sender, EventArgs e) { using (var editor = new RulesEditorForm(_processor)) { editor.ShowDialog(); LogToLogListView("ℹ️ Редактор закрито."); } }
        private void btnMoveToSubfolder_Click(object s, EventArgs e) { if (lvSourceFiles.SelectedItems.Count == 0) return; string sub = ""; using (var f = new SelectFolderForm(_processor)) if (f.ShowDialog() == DialogResult.OK) sub = f.SelectedSubfolderName.Trim(); if (string.IsNullOrEmpty(sub)) return; string root = txtTargetFolder.Text; Directory.CreateDirectory(Path.Combine(root, sub)); foreach (ListViewItem i in lvSourceFiles.SelectedItems) { string p = i.Tag.ToString(); if (File.Exists(p)) { File.Move(p, _processor.GetNewRenamedPath(p, sub, root)); i.Remove(); } } ScanAndDisplaySubFolders(root); }
        private void btnDeleteSelectedFiles_Click(object s, EventArgs e) { if (lvSourceFiles.SelectedItems.Count > 0 && MessageBox.Show("Видалити?", "", MessageBoxButtons.YesNo) == DialogResult.Yes) foreach (ListViewItem i in lvSourceFiles.SelectedItems) try { File.Delete(i.Tag.ToString()); i.Remove(); } catch { } }
        private void btnApplyChanges_Click(object s, EventArgs e) { if (!Directory.Exists(_currentSourcePath)) return; foreach (ListViewItem i in lvSourceFiles.Items) { string p = i.Tag.ToString(); if (File.Exists(p) && Path.GetFileName(p) != i.Text) try { string np = Path.Combine(_currentSourcePath, i.Text); File.Move(p, np); i.Tag = np; } catch { } } LoadSourceFiles(_currentSourcePath); }

        private void lvFiles_DragEnter(object s, DragEventArgs e) => e.Effect = DragDropEffects.Move;
        private async void lvFiles_DragDrop(object s, DragEventArgs e)
        {
            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
            string target = txtTargetFolder.Text;
            if (!Directory.Exists(target)) { MessageBox.Show("Оберіть папку!"); return; }
            var mode = GetSelectedFileOperationMode();
            var sort = GetSelectedSortingMode();
            bool archive = cbArchiveSource.Checked;
            this.Cursor = Cursors.WaitCursor;
            await Task.Run(() =>
            {
                string archivePath = Path.Combine(target, "Всі вхідні");
                if (archive) Directory.CreateDirectory(archivePath);
                foreach (string src in files)
                {
                    try
                    {
                        string temp = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
                        Directory.CreateDirectory(temp);
                        CopyOriginalObjectToTemp(src, temp);
                        HandleArchivesInTemp(temp);
                        FlattenDirectories(temp, temp);
                        CleanUpDirectories(temp);
                        var org = _processor.GetOrganizationByContent(temp);
                        string prefix = (org?.Name ?? "невідома_організація").ToLower();
                        string destName = $"{prefix}{Path.GetExtension(src)}";
                        string finalDest = Path.Combine(archive ? archivePath : target, destName);
                        string uniqueDest = _processor.GetUniqueFilePath(finalDest);
                        if (mode == FileOperationMode.Move) { if (File.GetAttributes(src).HasFlag(FileAttributes.Directory)) { CopyDirectory(src, uniqueDest); Directory.Delete(src, true); } else { File.Copy(src, uniqueDest, true); File.Delete(src); } }
                        else if (mode == FileOperationMode.Copy) { if (File.GetAttributes(src).HasFlag(FileAttributes.Directory)) CopyDirectory(src, uniqueDest); else File.Copy(src, uniqueDest, true); }
                        foreach (string f in Directory.GetFiles(temp)) { var sub = _processor.GetSubFolderByContent(_processor.GetFileTextContent(f), sort); string subName = sub?.FolderName ?? FileProcessor.OTHER_FOLDER; string subDir = Path.Combine(target, subName); Directory.CreateDirectory(subDir); File.Copy(f, _processor.GetUniqueFilePath(Path.Combine(subDir, $"{prefix}_{subName.ToLower()}{Path.GetExtension(f)}")), true); }
                        LogToFilesSafe("✅", $"{Path.GetFileName(src)}\t\t[{prefix}]");
                        try { Directory.Delete(temp, true); } catch { }
                    }
                    catch (Exception ex) { LogToFilesSafe("❌", ex.Message); }
                }
            });
            this.Cursor = Cursors.Default;
            ScanAndDisplaySubFolders(target);
        }

        private void CopyDirectory(string s, string d) { Directory.CreateDirectory(d); foreach (var f in Directory.GetFiles(s)) File.Copy(f, Path.Combine(d, Path.GetFileName(f))); foreach (var sub in Directory.GetDirectories(s)) CopyDirectory(sub, Path.Combine(d, Path.GetFileName(sub))); }
        private void CopyOriginalObjectToTemp(string s, string d) { if (File.GetAttributes(s).HasFlag(FileAttributes.Directory)) CopyDirectory(s, Path.Combine(d, Path.GetFileName(s))); else File.Copy(s, _processor.GetUniqueFilePath(Path.Combine(d, Path.GetFileName(s))), true); }
        private void FlattenDirectories(string r, string t) { foreach (var d in Directory.GetDirectories(r)) { FlattenDirectories(d, t); foreach (var f in Directory.GetFiles(d)) try { File.Move(f, _processor.GetUniqueFilePath(Path.Combine(t, Path.GetFileName(f)))); } catch { } } }
        private void CleanUpDirectories(string r) { foreach (var d in Directory.GetDirectories(r)) try { Directory.Delete(d, true); } catch { } }
        private void HandleArchivesInTemp(string r) { bool f; do { f = false; foreach (var z in Directory.GetFiles(r, "*.zip", SearchOption.AllDirectories)) { try { ZipFile.ExtractToDirectory(z, Path.GetDirectoryName(z)); File.Delete(z); f = true; } catch { } } } while (f); }
    }
}