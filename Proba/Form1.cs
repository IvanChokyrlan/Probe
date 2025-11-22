using Spire.Doc;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization; // Для роботи з назвами місяців
using YourProjectNamespace; // Важливо: тут лежать PrintOptionsForm та RulesEditorForm

namespace Proba
{
    public partial class Form1 : Form
    {
        private readonly FileProcessor _processor = new FileProcessor();

        // Змінні стану
        private bool isUpdatingCheckState = false;
        private string _currentSourcePath = string.Empty;
        private bool isUpdatingSelectAll = false;
        private Point _lvSourceFilesClickLocation;

        // --- ЗМІННІ ДЛЯ НАВІГАЦІЇ ---
        private string _currentDayFolderPath; // Шлях до папки дня (напр. ".../11 Листопад 2025/16.11 Петренко")
        private DateTime _currentDate;        // Дата (16.11.2025)
        private string _currentSurname;       // Прізвище (Петренко)

        public Form1()
        {
            InitializeComponent(); // Ініціалізація елементів з Designer.cs

            _processor.OnLogMessage += LogToLogListView;

            // 1. Налаштування навігації (ховаємо панель до вибору папки)
            if (panelNavigation != null) panelNavigation.Visible = false;

            // Підписки на кнопки навігації (створені в Designer)
            if (btnNavBack != null) btnNavBack.Click += (s, e) => NavigateDate(-1);
            if (btnNavForward != null) btnNavForward.Click += (s, e) => NavigateDate(1);
            if (btnNavOpenSource != null) btnNavOpenSource.Click += BtnOpenSource_Click;
            if (btnNavOpenFile != null) btnNavOpenFile.Click += BtnOpenFile_Click;

            // 2. Завантажуємо шляхи та налаштування
            InitializePaths();
            SetupControlsFromSettings();
            SetupListViews();

            // 3. Підписки на події ListView (Файли)
            if (this.lvSourceFiles != null)
            {
                this.lvSourceFiles.KeyDown += ListView_KeyDown;
                this.lvSourceFiles.DoubleClick += lvSourceFiles_DoubleClick;
                this.lvSourceFiles.ItemChecked += lvSourceFiles_ItemChecked;
                this.lvSourceFiles.MouseDown += lvSourceFiles_MouseDown;
                this.lvSourceFiles.ItemCheck += lvSourceFiles_ItemCheck;
            }
            else
            {
                LogToLogListView("❌ Критична помилка: Елемент 'lvSourceFiles' не ініціалізовано.");
            }

            // 4. Підписки на події налаштувань (Авто-збереження)
            if (this.rbFileOperationMove != null) this.rbFileOperationMove.CheckedChanged += RadioButton_FileOperation_CheckedChanged;
            if (this.rbFileOperationCopy != null) this.rbFileOperationCopy.CheckedChanged += RadioButton_FileOperation_CheckedChanged;
            if (this.rbFileOperationNone != null) this.rbFileOperationNone.CheckedChanged += RadioButton_FileOperation_CheckedChanged;
            if (this.cbArchiveSource != null) this.cbArchiveSource.CheckedChanged += CbArchiveSource_CheckedChanged;

            // 5. Підписка на кнопку редагування правил
            
        }

        // -----------------------------------------------------------------
        // === НАВІГАЦІЯ ТА ЗМІНА ДАТ (CORE LOGIC) ===
        // -----------------------------------------------------------------


        

        private void TryInitNavigation(string targetPath)
        {
            // Якщо панелі немає на формі, виходимо
            if (panelNavigation == null) return;

            try
            {
                DirectoryInfo dirInfo = new DirectoryInfo(targetPath);

                // Перевіряємо, чи ми в папці "На 71 ПУСЗ"
                if (dirInfo.Name.Equals("На 71 ПУСЗ", StringComparison.OrdinalIgnoreCase))
                {
                    DirectoryInfo dayDir = dirInfo.Parent; // Це має бути "16.11 Петренко"
                    if (dayDir != null)
                    {
                        string folderName = dayDir.Name;
                        string datePart = folderName.Split(' ')[0]; // "16.11"

                        // Пробуємо розпізнати дату
                        if (DateTime.TryParseExact(datePart, "dd.MM", null, DateTimeStyles.None, out DateTime parsedDate))
                        {
                            // Пробуємо витягнути рік з папки місяця "11 Листопад 2025"
                            int year = DateTime.Now.Year;
                            if (dayDir.Parent != null)
                            {
                                string monthFolderName = dayDir.Parent.Name; // "11 Листопад 2025"
                                string yearPart = monthFolderName.Split(' ').Last();
                                int.TryParse(yearPart, out year);
                            }

                            _currentDate = new DateTime(year, parsedDate.Month, parsedDate.Day);
                            _currentDayFolderPath = dayDir.FullName;

                            // Вирізаємо прізвище (все, що після дати)
                            _currentSurname = folderName.Substring(datePart.Length).Trim();

                            // Оновлюємо UI
                            if (lblNavDate != null) lblNavDate.Text = folderName;
                            panelNavigation.Visible = true;
                            return;
                        }
                    }
                }
            }
            catch { }

            // Якщо це не папка зміни - ховаємо панель
            panelNavigation.Visible = false;
        }
        private void btnExtraOptions_Click(object sender, EventArgs e)
        {
            // Відкриваємо нашу нову форму з таблицею
            using (var orgSettingsForm = new OrgSettingsForm(_processor))
            {
                if (orgSettingsForm.ShowDialog() == DialogResult.OK)
                {
                    LogToLogListView("ℹ️ Налаштування організацій оновлено.");

                    // Приклад: Як тепер отримати доступ до цих даних у коді:
                    /*
                    if (_processor.Settings.OrganizationPreferences.ContainsKey("НазваОрганізації"))
                    {
                        var options = _processor.Settings.OrganizationPreferences["НазваОрганізації"];
                        if (options.Option1) { ... робимо щось особливе ... }
                    }
                    */
                }
            }
        }
        private void NavigateDate(int days)
        {
            // 1. Вираховуємо нову дату (це може бути перехід на новий місяць/рік)
            DateTime newDate = _currentDate.AddDays(days);
            string newDateStr = newDate.ToString("dd.MM");

            // 2. Отримуємо шлях до кореневої папки (де лежать папки місяців)
            // _currentDayFolderPath = ".../11 Листопад 2025/16.11 Петренко"
            // Parent = ".../11 Листопад 2025"
            // Parent.Parent = "..." (Корінь)
            DirectoryInfo currentMonthDir = Directory.GetParent(_currentDayFolderPath);
            if (currentMonthDir == null || currentMonthDir.Parent == null) return;

            string rootDir = currentMonthDir.Parent.FullName;

            // 3. Генеруємо назву папки місяця для НОВОЇ дати (наприклад, "12 Грудень 2025")
            var ukrCulture = new CultureInfo("uk-UA");
            string monthName = newDate.ToString("MMMM", ukrCulture);
            monthName = char.ToUpper(monthName[0]) + monthName.Substring(1); // Робимо велику літеру

            string newMonthFolderName = $"{newDate.Month:D2} {monthName} {newDate.Year}";
            string targetMonthPath = Path.Combine(rootDir, newMonthFolderName);

            // 4. Шукаємо папку дня ВЖЕ в папці цільового місяця
            string foundDayPath = null;

            if (Directory.Exists(targetMonthPath))
            {
                var matchingDirs = Directory.GetDirectories(targetMonthPath, $"{newDateStr} *");
                if (matchingDirs.Any())
                {
                    foundDayPath = matchingDirs.First();
                }
            }

            // 5. Логіка переходу
            if (foundDayPath != null)
            {
                // Папка існує - переходимо
                SwitchToFolder(foundDayPath);
            }
            else if (days > 0)
            {
                // Папки немає, це рух "Вперед" -> СТВОРЮЄМО
                CreateNewDateFolder(newDate, targetMonthPath);
            }
            else
            {
                MessageBox.Show($"Папку за дату {newDateStr} не знайдено (шукали в '{newMonthFolderName}').", "Інфо", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void CreateNewDateFolder(DateTime newDate, string targetMonthPath)
        {
            string newDateStr = newDate.ToString("dd.MM");

            // Запитуємо прізвище
            string newSurname = ShowInputDialog($"Введіть прізвище для {newDateStr}:", "Нова зміна", _currentSurname);
            if (string.IsNullOrWhiteSpace(newSurname)) return;

            string newDayFolderName = $"{newDateStr} {newSurname}";
            string newFullPath = Path.Combine(targetMonthPath, newDayFolderName);

            try
            {
                // 1. Створюємо структуру (Directory.CreateDirectory автоматично створить і папку місяця, якщо її нема!)
                Directory.CreateDirectory(newFullPath);

                string newTarget = Path.Combine(newFullPath, "На 71 ПУСЗ");
                Directory.CreateDirectory(newTarget);

                string newSourceDir = Path.Combine(newFullPath, "вихідний");
                Directory.CreateDirectory(newSourceDir);

                // 4. Копіюємо файли зі старого "вихідний" в новий
                string oldSourceDir = Path.Combine(_currentDayFolderPath, "вихідний");
                if (Directory.Exists(oldSourceDir))
                {
                    foreach (var file in Directory.GetFiles(oldSourceDir))
                    {
                        File.Copy(file, Path.Combine(newSourceDir, Path.GetFileName(file)), true);
                    }
                    LogToLogListView($"✅ Створено нову зміну в '{Path.GetFileName(targetMonthPath)}'. Файли скопійовано.");
                }
                else
                {
                    LogToLogListView($"✅ Створено нову зміну в '{Path.GetFileName(targetMonthPath)}' (без файлів).");
                }

                // 5. Перемикаємось
                SwitchToFolder(newFullPath);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка створення: {ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SwitchToFolder(string newDayPath)
        {
            string newTarget = Path.Combine(newDayPath, "На 71 ПУСЗ");

            if (!Directory.Exists(newTarget))
            {
                Directory.CreateDirectory(newTarget);
            }

            this.txtTargetFolder.Text = newTarget;
            _processor.Settings.LastTargetPath = newTarget;
            _processor.SaveSettings();

            // Оновлюємо інтерфейс (це також оновить панель навігації)
            ScanAndDisplaySubFolders(newTarget);
        }

        // --- Кнопки швидкого доступу ---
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

        // Власне вікно вводу тексту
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
                    LogToLogListView($"✅ Завантажено останній цільовий шлях: {lastTargetPath}");
                    ScanAndDisplaySubFolders(lastTargetPath);
                }
                else
                {
                    LogToLogListView("ℹ️ Останній цільовий шлях не знайдено або він не існує.");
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
                    this.lvLog.Columns.Add("Повідомлення", 700);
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
                    this.lvFiles.Columns.Add("Статус", 70);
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
                    this.lvSourceFiles.Columns.Add("Файл", 500);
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
            if (string.IsNullOrEmpty(settings.PrinterName)) { LogToLogListView("❌ Не вдалося знайти принтер."); return; }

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
                            LogToLogListView($"🖨️ Word (1 стор): '{Path.GetFileName(filePath)}'");
                        }
                        else
                        {
                            int pageCount = doc.GetPageCount();
                            if (pageCount > 2) { LogToLogListView($"❌ Пропущено (>2 стор): '{Path.GetFileName(filePath)}'"); return; }
                            doc.PrintDocument.PrinterSettings = settings;
                            doc.PrintDocument.Print();
                            LogToLogListView($"🖨️ Word ({pageCount} стор): '{Path.GetFileName(filePath)}'");
                        }
                    }
                }
                else if (extension == ".pdf")
                {
                    if (firstPageOnly) LogToLogListView($"⚠️ PDF: режим 1 сторінки ігнорується.");
                    PrintPdfWithSystem(filePath, settings);
                }
                else if (extension == ".txt")
                {
                    PrintTextFile(filePath, settings, firstPageOnly);
                }
                else LogToLogListView($"⚠️ Невідомий формат: {extension}");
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
            try
            {
                using (StreamReader reader = new StreamReader(filePath))
                    return Math.Max(1, System.Text.RegularExpressions.Regex.Matches(reader.ReadToEnd(), @"/Type\s*/Page\b").Count);
            }
            catch { return 1; }
        }

        private void PrintTextFile(string filePath, System.Drawing.Printing.PrinterSettings settings, bool firstPageOnly)
        {
            try
            {
                string content = File.ReadAllText(filePath);
                if (!firstPageOnly && EstimateTextPages(content) > 2) { LogToLogListView($"❌ TXT Пропущено (>2 стор)."); return; }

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
                if (f.ShowDialog() != DialogResult.OK) { LogToLogListView("⚠️ Друк скасовано."); return; }
                settings = f.SelectedSettings;
                firstPageOnly = f.FirstPageOnly;
                _processor.SaveSettings();
            }

            LogToLogListView($"==== 🖨️ ДРУК ====");
            var items = this.lvSourceFiles.Items.Cast<ListViewItem>().Where(i => !i.Checked && File.Exists(i.Tag?.ToString())).ToList();

            if (!items.Any()) { LogToLogListView("⚠️ Немає файлів."); return; }

            this.Cursor = Cursors.WaitCursor;
            await Task.Run(() =>
            {
                foreach (var item in items)
                {
                    LogSafe($"Обробка: {item.Text}");
                    PrintFile(item.Tag.ToString(), settings, firstPageOnly);
                }
            });
            this.Cursor = Cursors.Default;

            foreach (var item in items) item.Checked = true;
            LogToLogListView("==== 🔄 СОРТУВАННЯ ====");
            btnApplyChanges_Click(sender, e);
        }

        // -----------------------------------------------------------------
        // === UI ЛОГІКА (Список файлів) ===
        // -----------------------------------------------------------------
        private void lvSourceFiles_MouseDown(object sender, MouseEventArgs e) => _lvSourceFilesClickLocation = e.Location;
        private void lvSourceFiles_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (!isUpdatingCheckState && !isUpdatingSelectAll &&
                lvSourceFiles.HitTest(_lvSourceFilesClickLocation).Location != ListViewHitTestLocations.StateImage)
                e.NewValue = e.CurrentValue;
        }
        private void lvSourceFiles_DoubleClick(object sender, EventArgs e)
        {
            if (lvSourceFiles.SelectedItems.Count > 0) OpenFileFromItem(lvSourceFiles.SelectedItems[0]);
        }
        private void OpenFileFromItem(ListViewItem item)
        {
            try { Process.Start(new ProcessStartInfo(item.Tag.ToString()) { UseShellExecute = true }); }
            catch (Exception ex) { LogToLogListView($"❌ Помилка: {ex.Message}"); }
        }

        private void lvSourceFiles_ItemChecked(object sender, ItemCheckedEventArgs e)
        {
            if (isUpdatingCheckState) return;
            isUpdatingCheckState = true;
            string txt = e.Item.Text.Trim();
            e.Item.Text = e.Item.Checked ? (txt.StartsWith("+ ") ? txt : "+ " + txt) : (txt.StartsWith("+ ") ? txt.Substring(2) : txt);
            isUpdatingCheckState = false;
            if (!isUpdatingSelectAll) UpdateSelectAllCheckboxState();
        }

        private void chkSelectAllFiles_CheckedChanged(object sender, EventArgs e)
        {
            if (isUpdatingSelectAll) return;
            isUpdatingSelectAll = true;
            lvSourceFiles.BeginUpdate();
            foreach (ListViewItem i in lvSourceFiles.Items) i.Checked = ((CheckBox)sender).Checked;
            lvSourceFiles.EndUpdate();
            isUpdatingSelectAll = false;
        }

        private void UpdateSelectAllCheckboxState()
        {
            if (chkSelectAllFiles == null || lvSourceFiles.Items.Count == 0) return;
            bool all = lvSourceFiles.Items.Cast<ListViewItem>().All(i => i.Checked);
            if (chkSelectAllFiles.Checked != all) { isUpdatingSelectAll = true; chkSelectAllFiles.Checked = all; isUpdatingSelectAll = false; }
        }

        // -----------------------------------------------------------------
        // === ЛОГУВАННЯ ===
        // -----------------------------------------------------------------
        private void LogToLogListView(string msg)
        {
            if (lvLog.InvokeRequired) lvLog.Invoke(new Action(() => LogToLogListView(msg)));
            else
            {
                var i = new ListViewItem(new[] { DateTime.Now.ToString("HH:mm:ss"), msg });
                if (msg.Contains("❌")) i.BackColor = Color.LightCoral;
                else if (msg.Contains("✅")) i.BackColor = Color.LightGreen;
                else if (msg.Contains("ℹ️")) i.BackColor = Color.LightYellow;
                lvLog.Items.Add(i); lvLog.EnsureVisible(lvLog.Items.Count - 1);
            }
        }
        private void LogToFilesListView(string ico, string msg)
        {
            if (lvFiles.InvokeRequired) lvFiles.Invoke(new Action(() => LogToFilesListView(ico, msg)));
            else { lvFiles.Items.Add(new ListViewItem(new[] { ico, msg })); lvFiles.EnsureVisible(lvFiles.Items.Count - 1); }
        }
        private void LogSafe(string m) => LogToLogListView(m);
        private void LogToFilesSafe(string i, string m) => LogToFilesListView(i, m);
        private void ListView_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.C)
            {
                ListView listView = sender as ListView;
                if (listView == null || listView.SelectedItems.Count == 0) return;

                StringBuilder copyText = new StringBuilder();
                foreach (ListViewItem item in listView.SelectedItems)
                {
                    string line = string.Join("\t", item.SubItems.Cast<ListViewItem.ListViewSubItem>().Select(sub => sub.Text));
                    copyText.AppendLine(line);
                }
                try { Clipboard.SetText(copyText.ToString()); e.Handled = true; }
                catch (Exception ex) { MessageBox.Show($"Помилка копіювання: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }

        // -----------------------------------------------------------------
        // === ФУНКЦІОНАЛ ПАПОК ===
        // -----------------------------------------------------------------
        private void btnSelectFolder_Click(object sender, EventArgs e)
        {
            using (var d = new FolderBrowserDialog())
            {
                if (Directory.Exists(txtTargetFolder.Text)) d.SelectedPath = txtTargetFolder.Text;
                if (d.ShowDialog() == DialogResult.OK)
                {
                    txtTargetFolder.Text = d.SelectedPath;
                    _processor.Settings.LastTargetPath = d.SelectedPath;
                    _processor.SaveSettings();
                    LogToLogListView($"✅ Папка: {d.SelectedPath}");
                    ScanAndDisplaySubFolders(d.SelectedPath);
                }
            }
        }
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LogToLogListView("🔄 Оновлення...");
            if (Directory.Exists(txtTargetFolder.Text)) ScanAndDisplaySubFolders(txtTargetFolder.Text);
            if (Directory.Exists(_currentSourcePath)) LoadSourceFiles(_currentSourcePath);
        }
        private void btnOpenTarget_Click(object sender, EventArgs e)
        {
            if (Directory.Exists(txtTargetFolder.Text)) Process.Start("explorer.exe", txtTargetFolder.Text);
        }

        private void ScanAndDisplaySubFolders(string path)
        {
            // СПРОБУЄМО ІНІЦІАЛІЗУВАТИ НАВІГАЦІЮ (ДАТИ)
            TryInitNavigation(path);

            if (flowLayoutPanelFolders == null) return;
            flowLayoutPanelFolders.Controls.Clear();
            if (!Directory.Exists(path)) return;

            foreach (var d in Directory.GetDirectories(path))
            {
                try
                {
                    int c = Directory.GetFiles(d).Count(f => (File.GetAttributes(f) & FileAttributes.Hidden) == 0);
                    if (c > 0)
                    {
                        var b = new Button { Text = $"{Path.GetFileName(d)} - {c}", Tag = d, AutoSize = true, Margin = new Padding(5) };
                        b.Click += SubFolderButton_Click;
                        b.MouseDown += SubFolderButton_MouseDown;
                        flowLayoutPanelFolders.Controls.Add(b);
                    }
                }
                catch { }
            }
        }

        private void SubFolderButton_Click(object sender, EventArgs e)
        {
            string p = ((Button)sender).Tag.ToString();
            if (Directory.Exists(p)) { _currentSourcePath = p; LoadSourceFiles(p); }
        }

        private void SubFolderButton_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                string p = ((Button)sender).Tag.ToString();
                if (Directory.Exists(p)) Process.Start("explorer.exe", p);
            }
        }

        private void LoadSourceFiles(string p)
        {
            lvSourceFiles.Items.Clear();
            if (!Directory.Exists(p)) return;
            try
            {
                var files = Directory.GetFiles(p, "*", SearchOption.TopDirectoryOnly);
                lvSourceFiles.BeginUpdate(); isUpdatingCheckState = true;
                foreach (var f in files)
                {
                    var i = new ListViewItem(Path.GetFileName(f)) { Tag = f };
                    if (i.Text.StartsWith("+ ")) i.Checked = true;
                    lvSourceFiles.Items.Add(i);
                }
                LogToLogListView($"✅ Знайдено {files.Length} файлів.");
            }
            catch { }
            finally { isUpdatingCheckState = false; lvSourceFiles.EndUpdate(); UpdateSelectAllCheckboxState(); }
        }

        // --- РЕДАГУВАННЯ ПРАВИЛ ---
        private void btnEditRules_Click(object sender, EventArgs e)
        {
            using (var editor = new RulesEditorForm(_processor))
            {
                editor.ShowDialog();
                LogToLogListView("ℹ️ Редактор правил закрито.");
            }
        }

        // --- ОПЕРАЦІЇ З ФАЙЛАМИ ---
        private void btnMoveToSubfolder_Click(object sender, EventArgs e)
        {
            if (lvSourceFiles.SelectedItems.Count == 0) return;
            string sub = "";
            using (var f = new SelectFolderForm(_processor)) if (f.ShowDialog() == DialogResult.OK) sub = f.SelectedSubfolderName.Trim();
            if (string.IsNullOrEmpty(sub)) return;

            string root = txtTargetFolder.Text;
            Directory.CreateDirectory(Path.Combine(root, sub));

            foreach (ListViewItem i in lvSourceFiles.SelectedItems)
            {
                string p = i.Tag.ToString();
                if (File.Exists(p))
                {
                    File.Move(p, _processor.GetNewRenamedPath(p, sub, root));
                    i.Remove();
                }
            }
            ScanAndDisplaySubFolders(root);
        }

        private void btnDeleteSelectedFiles_Click(object sender, EventArgs e)
        {
            if (lvSourceFiles.SelectedItems.Count > 0 && MessageBox.Show("Видалити?", "", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                foreach (ListViewItem i in lvSourceFiles.SelectedItems)
                    try { File.Delete(i.Tag.ToString()); i.Remove(); } catch { }
            }
        }

        private void btnApplyChanges_Click(object sender, EventArgs e)
        {
            if (!Directory.Exists(_currentSourcePath)) return;
            foreach (ListViewItem i in lvSourceFiles.Items)
            {
                string p = i.Tag.ToString();
                if (File.Exists(p) && Path.GetFileName(p) != i.Text)
                {
                    try
                    {
                        string np = Path.Combine(_currentSourcePath, i.Text);
                        File.Move(p, np);
                        i.Tag = np;
                    }
                    catch { }
                }
            }
            LoadSourceFiles(_currentSourcePath);
        }

        // --- DRAG & DROP ---
        private void lvFiles_DragEnter(object sender, DragEventArgs e) => e.Effect = DragDropEffects.Move;
        private async void lvFiles_DragDrop(object sender, DragEventArgs e)
        {
            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
            string target = txtTargetFolder.Text;
            if (!Directory.Exists(target)) { MessageBox.Show("Оберіть цільову папку!"); return; }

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

                        if (mode == FileOperationMode.Move)
                        {
                            if (File.GetAttributes(src).HasFlag(FileAttributes.Directory)) { CopyDirectory(src, uniqueDest); Directory.Delete(src, true); }
                            else { File.Copy(src, uniqueDest, true); File.Delete(src); }
                        }
                        else if (mode == FileOperationMode.Copy)
                        {
                            if (File.GetAttributes(src).HasFlag(FileAttributes.Directory)) CopyDirectory(src, uniqueDest);
                            else File.Copy(src, uniqueDest, true);
                        }

                        foreach (string f in Directory.GetFiles(temp))
                        {
                            var sub = _processor.GetSubFolderByContent(_processor.GetFileTextContent(f), sort);
                            string subName = sub?.FolderName ?? FileProcessor.OTHER_FOLDER;
                            string subDir = Path.Combine(target, subName);
                            Directory.CreateDirectory(subDir);
                            File.Copy(f, _processor.GetUniqueFilePath(Path.Combine(subDir, $"{prefix}_{subName.ToLower()}{Path.GetExtension(f)}")), true);
                        }
                        LogToFilesSafe("✅", Path.GetFileName(src));
                        try { Directory.Delete(temp, true); } catch { }
                    }
                    catch (Exception ex) { LogToFilesSafe("❌", ex.Message); }
                }
            });
            this.Cursor = Cursors.Default;
            ScanAndDisplaySubFolders(target);
        }

        // Helpers
        private FileOperationMode GetSelectedFileOperationMode()
        {
            if (rbFileOperationCopy.Checked) return FileOperationMode.Copy;
            if (rbFileOperationNone.Checked) return FileOperationMode.None;
            return FileOperationMode.Move;
        }
        private SortingMode GetSelectedSortingMode() => SortingMode.KeywordsOnly;

        private void CopyDirectory(string s, string d) { Directory.CreateDirectory(d); foreach (var f in Directory.GetFiles(s)) File.Copy(f, Path.Combine(d, Path.GetFileName(f))); foreach (var sub in Directory.GetDirectories(s)) CopyDirectory(sub, Path.Combine(d, Path.GetFileName(sub))); }
        private void CopyOriginalObjectToTemp(string s, string d) { if (File.GetAttributes(s).HasFlag(FileAttributes.Directory)) CopyDirectory(s, Path.Combine(d, Path.GetFileName(s))); else File.Copy(s, _processor.GetUniqueFilePath(Path.Combine(d, Path.GetFileName(s))), true); }
        private void FlattenDirectories(string r, string t) { foreach (var d in Directory.GetDirectories(r)) { FlattenDirectories(d, t); foreach (var f in Directory.GetFiles(d)) try { File.Move(f, _processor.GetUniqueFilePath(Path.Combine(t, Path.GetFileName(f)))); } catch { } } }
        private void CleanUpDirectories(string r) { foreach (var d in Directory.GetDirectories(r)) try { Directory.Delete(d, true); } catch { } }
        private void HandleArchivesInTemp(string r) { bool f; do { f = false; foreach (var z in Directory.GetFiles(r, "*.zip", SearchOption.AllDirectories)) { try { ZipFile.ExtractToDirectory(z, Path.GetDirectoryName(z)); File.Delete(z); f = true; } catch { } } } while (f); }
    }
}