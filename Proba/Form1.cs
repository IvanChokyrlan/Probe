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
using YourProjectNamespace; // Переконайтеся, що цей namespace правильний

namespace Proba
{
    public partial class Form1 : Form
    {
        private readonly FileProcessor _processor = new FileProcessor();

        // -----------------------------------------------------------------
        // === ЗМІННІ-ЧЛЕНИ ===
        // -----------------------------------------------------------------
        private bool isUpdatingCheckState = false;
        private string _currentSourcePath = string.Empty;
        private bool isUpdatingSelectAll = false;

        // Поле для збереження місця кліку
        private Point _lvSourceFilesClickLocation;

        public Form1()
        {
            InitializeComponent();
            _processor.OnLogMessage += LogToLogListView;

            InitializePaths();
            SetupListViews();

            // Підписки для lvSourceFiles
            if (this.lvSourceFiles != null)
            {
                this.lvSourceFiles.KeyDown += ListView_KeyDown;
                this.lvSourceFiles.DoubleClick += lvSourceFiles_DoubleClick;
                this.lvSourceFiles.ItemChecked += lvSourceFiles_ItemChecked;

                // Нові підписки для виправлення поведінки чекбоксу
                this.lvSourceFiles.MouseDown += lvSourceFiles_MouseDown;
                this.lvSourceFiles.ItemCheck += lvSourceFiles_ItemCheck;
            }
            else
            {
                LogToLogListView("❌ Критична помилка: Елемент 'lvSourceFiles' не ініціалізовано.");
            }
        }

        private void InitializePaths()
        {
            if (this.txtTargetFolder != null)
            {
                string lastTargetPath = _processor.LoadLastInputPath();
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

        private void SetupListViews()
        {
            if (this.lvLog != null)
            {
                this.lvLog.FullRowSelect = true;
                this.lvLog.HideSelection = false;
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
                this.lvFiles.HideSelection = false;
                if (this.lvFiles.Columns.Count == 0)
                {
                    this.lvFiles.View = View.Details;
                    this.lvFiles.Columns.Add("Статус", 70);
                    this.lvFiles.Columns.Add("Об'єкт", 400);
                }
                this.lvFiles.AllowDrop = true;
                this.lvFiles.DragEnter += lvFiles_DragEnter;
                this.lvFiles.DragDrop += lvFiles_DragDrop;
                this.lvFiles.KeyDown += ListView_KeyDown;
            }

            if (this.lvSourceFiles != null)
            {
                this.lvSourceFiles.FullRowSelect = true;
                this.lvSourceFiles.HideSelection = false;
                if (this.lvSourceFiles.Columns.Count == 0)
                {
                    this.lvSourceFiles.View = View.Details;
                    this.lvSourceFiles.Columns.Add("Файл", 500);
                    this.lvSourceFiles.CheckBoxes = true;
                }
            }
        }

        // -----------------------------------------------------------------
        // === ЛОГІКА ДРУКУ ===
        // -----------------------------------------------------------------

        private void PrintFile(string filePath, System.Drawing.Printing.PrinterSettings settings)
        {
            string extension = Path.GetExtension(filePath).ToLowerInvariant();
            const int MaxPagesOrSheets = 2;

            if (string.IsNullOrEmpty(settings.PrinterName))
            {
                LogToLogListView("❌ Не вдалося знайти принтер.");
                return;
            }

            try
            {
                if (extension == ".docx" || extension == ".doc" || extension == ".rtf" || extension == ".odt")
                {
                    using (Document doc = new Document())
                    {
                        doc.LoadFromFile(filePath);
                        int pageCount = doc.GetPageCount();

                        if (pageCount > MaxPagesOrSheets)
                        {
                            LogToLogListView($"❌ Файл '{Path.GetFileName(filePath)}' ПРОПУЩЕНО: {pageCount} сторінок. Ліміт: {MaxPagesOrSheets}.");
                            return;
                        }

                        doc.PrintDocument.PrinterSettings = settings;
                        doc.PrintDocument.Print();
                        LogToLogListView($"🖨️ Документ '{Path.GetFileName(filePath)}' ({pageCount} стор.) успішно відправлено на друк. Режим: {GetDuplexDescription(settings.Duplex)}");
                    }
                }
                else if (extension == ".pdf")
                {
                    PrintPdfWithSystem(filePath, settings);
                }
                else if (extension == ".txt")
                {
                    PrintTextFile(filePath, settings);
                }
                else
                {
                    LogToLogListView($"⚠️ Файл '{Path.GetFileName(filePath)}' пропущено: непідтримуваний формат.");
                }
            }
            catch (Exception ex)
            {
                LogToLogListView($"❌ Помилка при обробці файлу '{Path.GetFileName(filePath)}': {ex.Message}");
            }
        }

        private void PrintPdfWithSystem(string filePath, System.Drawing.Printing.PrinterSettings settings)
        {
            try
            {
                int pageCount = GetPdfPageCount(filePath);
                const int MaxPagesOrSheets = 2;

                if (pageCount > MaxPagesOrSheets)
                {
                    LogToLogListView($"❌ Файл '{Path.GetFileName(filePath)}' ПРОПУЩЕНО: {pageCount} сторінок. Ліміт: {MaxPagesOrSheets}.");
                    return;
                }

                ProcessStartInfo printInfo = new ProcessStartInfo()
                {
                    Verb = "print",
                    FileName = filePath,
                    UseShellExecute = true,
                    CreateNoWindow = true,
                    WindowStyle = ProcessWindowStyle.Hidden
                };

                Process process = new Process();
                process.StartInfo = printInfo;
                process.Start();
                process.WaitForInputIdle(3000);

                LogToLogListView($"🖨️ PDF '{Path.GetFileName(filePath)}' ({pageCount} стор.) успішно відправлено на друк.");
            }
            catch (Exception ex)
            {
                LogToLogListView($"❌ Помилка друку PDF: {ex.Message}");
            }
        }

        private int GetPdfPageCount(string filePath)
        {
            try
            {
                using (FileStream fs = File.OpenRead(filePath))
                using (StreamReader reader = new StreamReader(fs))
                {
                    string content = reader.ReadToEnd();
                    System.Text.RegularExpressions.Regex regex = new System.Text.RegularExpressions.Regex(@"/Type\s*/Page\b");
                    var matches = regex.Matches(content);
                    return Math.Max(1, matches.Count);
                }
            }
            catch
            {
                return 1;
            }
        }

        private void PrintTextFile(string filePath, System.Drawing.Printing.PrinterSettings settings)
        {
            try
            {
                string content = File.ReadAllText(filePath);
                int estimatedPages = EstimateTextPages(content);
                const int MaxPagesOrSheets = 2;

                if (estimatedPages > MaxPagesOrSheets)
                {
                    LogToLogListView($"❌ Файл '{Path.GetFileName(filePath)}' ПРОПУЩЕНО: ~{estimatedPages} сторінок. Ліміт: {MaxPagesOrSheets}.");
                    return;
                }

                using (PrintDocument printDoc = new PrintDocument())
                {
                    printDoc.PrinterSettings = settings;
                    printDoc.DocumentName = Path.GetFileName(filePath);

                    string[] lines = content.Split('\n');
                    int currentLine = 0;

                    printDoc.PrintPage += (sender, e) =>
                    {
                        float yPos = e.MarginBounds.Top;
                        Font font = new Font("Arial", 10);
                        float lineHeight = font.GetHeight(e.Graphics);
                        int linesPerPage = (int)(e.MarginBounds.Height / lineHeight);

                        for (int i = 0; i < linesPerPage && currentLine < lines.Length; i++)
                        {
                            e.Graphics.DrawString(lines[currentLine], font, Brushes.Black,
                                e.MarginBounds.Left, yPos);
                            yPos += lineHeight;
                            currentLine++;
                        }
                        e.HasMorePages = currentLine < lines.Length;
                    };

                    printDoc.Print();
                    LogToLogListView($"🖨️ Текстовий файл '{Path.GetFileName(filePath)}' успішно відправлено на друк.");
                }
            }
            catch (Exception ex)
            {
                LogToLogListView($"❌ Помилка друку текстового файлу: {ex.Message}");
            }
        }

        private int EstimateTextPages(string content)
        {
            int lines = content.Split('\n').Length;
            return Math.Max(1, (int)Math.Ceiling(lines / 60.0));
        }

        private string GetDuplexDescription(System.Drawing.Printing.Duplex duplex)
        {
            switch (duplex)
            {
                case System.Drawing.Printing.Duplex.Simplex:
                    return "односторонній";
                case System.Drawing.Printing.Duplex.Vertical:
                    return "двосторонній (вертикальний)";
                case System.Drawing.Printing.Duplex.Horizontal:
                    return "двосторонній (горизонтальний)";
                default:
                    return "невідомий";
            }
        }

        private void btnPrintAndSort_Click(object sender, EventArgs e)
        {
            if (this.lvSourceFiles.Items.Count == 0)
            {
                MessageBox.Show("Список файлів порожній.", "Інформація", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            System.Drawing.Printing.PrinterSettings selectedSettings;

            using (PrintOptionsForm printForm = new PrintOptionsForm())
            {
                if (printForm.ShowDialog() == DialogResult.OK)
                {
                    selectedSettings = printForm.SelectedSettings;
                }
                else
                {
                    LogToLogListView("⚠️ Друк скасовано користувачем.");
                    return;
                }
            }

            string printerName = selectedSettings.PrinterName;
            string duplexMode = GetDuplexDescription(selectedSettings.Duplex);

            LogToLogListView($"==== 🖨️ ПОЧАТОК ПАКЕТНОГО ДРУКУ на принтер: {printerName} (Режим: {duplexMode}) ====");

            var itemsToMarkChecked = new List<ListViewItem>();

            foreach (ListViewItem item in this.lvSourceFiles.Items)
            {
                if (item.Checked == false)
                {
                    string originalPath = item.Tag?.ToString();
                    if (File.Exists(originalPath))
                    {
                        PrintFile(originalPath, selectedSettings);
                        itemsToMarkChecked.Add(item);
                    }
                }
            }

            LogToLogListView("==== 🖨️ ПАКЕТНИЙ ДРУК ЗАВЕРШЕНО. ====");

            foreach (var item in itemsToMarkChecked)
            {
                item.Checked = true;
            }
            LogToLogListView("==== 🔄 ЗАПУСК СОРТУВАННЯ (btnApplyChanges)... ====");
            // btnApplyChanges_Click(sender, e);
        }

        // -----------------------------------------------------------------
        // === ЛОГІКА СПИСКУ ФАЙЛІВ (LVSOURCEFILES) ===
        // -----------------------------------------------------------------

        private void lvSourceFiles_MouseDown(object sender, MouseEventArgs e)
        {
            // Зберігаємо місце кліку
            _lvSourceFilesClickLocation = e.Location;
        }

        private void lvSourceFiles_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            // Якщо ми програмно оновлюємо (з LoadSourceFiles або ItemChecked), нічого не робимо
            if (isUpdatingCheckState) return;

            // Дозволяємо зміну, лише якщо ми в процесі оновлення "Вибрати все"
            if (isUpdatingSelectAll) return;

            var hitTest = this.lvSourceFiles.HitTest(_lvSourceFilesClickLocation);

            // Якщо клік був НЕ на самому чекбоксі (StateImage)
            if (hitTest.Location != ListViewHitTestLocations.StateImage)
            {
                // Скасовуємо зміну
                e.NewValue = e.CurrentValue;
            }
        }

        private void lvSourceFiles_DoubleClick(object sender, EventArgs e)
        {
            if (this.lvSourceFiles == null || this.lvSourceFiles.SelectedItems.Count == 0) return;

            ListViewItem selectedItem = this.lvSourceFiles.SelectedItems[0];

            // "Хак" більше не потрібен
            // selectedItem.Checked = !selectedItem.Checked; 

            OpenFileFromItem(selectedItem);
        }

        private void OpenFileFromItem(ListViewItem item)
        {
            string filePath = item.Tag?.ToString();

            if (string.IsNullOrWhiteSpace(filePath) || (!File.Exists(filePath) && !Directory.Exists(filePath)))
            {
                LogToLogListView($"❌ Помилка: Шлях до файлу недійсний або об'єкт не знайдено: {item.Text}");
                return;
            }

            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(filePath) { UseShellExecute = true });
                LogToLogListView($"ℹ️ Відкрито об'єкт: {item.Text}");
            }
            catch (Exception ex)
            {
                LogToLogListView($"❌ Помилка відкриття об'єкта '{item.Text}': {ex.Message}");
            }
        }

        private void lvSourceFiles_ItemChecked(object sender, ItemCheckedEventArgs e)
        {
            // Захист від рекурсії ItemCheck -> ItemChecked
            if (isUpdatingCheckState) return;
            isUpdatingCheckState = true;

            ListViewItem item = e.Item;
            string originalText = item.Text.Trim();
            const string prefix = "+ ";

            if (item.Checked)
            {
                if (!originalText.StartsWith(prefix))
                {
                    item.Text = prefix + originalText;
                }
            }
            else
            {
                if (originalText.StartsWith(prefix))
                {
                    item.Text = originalText.Substring(prefix.Length);
                }
            }

            isUpdatingCheckState = false;

            if (!isUpdatingSelectAll)
            {
                UpdateSelectAllCheckboxState();
            }
        }

        private void chkSelectAllFiles_CheckedChanged(object sender, EventArgs e)
        {
            if (this.lvSourceFiles == null || isUpdatingSelectAll) return;

            bool isChecked = (sender as CheckBox).Checked;

            // Встановлюємо прапор, щоб ItemCheck не блокував цю зміну
            isUpdatingSelectAll = true;

            this.lvSourceFiles.BeginUpdate();
            try
            {
                foreach (ListViewItem item in this.lvSourceFiles.Items)
                {
                    item.Checked = isChecked;
                }
            }
            finally
            {
                this.lvSourceFiles.EndUpdate();
                isUpdatingSelectAll = false;
            }
        }

        private void UpdateSelectAllCheckboxState()
        {
            if (this.lvSourceFiles == null || this.chkSelectAllFiles == null) return;

            if (this.lvSourceFiles.Items.Count == 0)
            {
                if (this.chkSelectAllFiles.Checked)
                {
                    isUpdatingSelectAll = true;
                    this.chkSelectAllFiles.Checked = false;
                    isUpdatingSelectAll = false;
                }
                return;
            }

            bool allChecked = this.lvSourceFiles.Items.Cast<ListViewItem>().All(item => item.Checked);

            if (this.chkSelectAllFiles.Checked != allChecked)
            {
                isUpdatingSelectAll = true;
                this.chkSelectAllFiles.Checked = allChecked;
                isUpdatingSelectAll = false;
            }
        }

        // -----------------------------------------------------------------
        // === МЕТОДИ ДЛЯ ВИЗНАЧЕННЯ РЕЖИМІВ ===
        // -----------------------------------------------------------------
        private FileOperationMode GetSelectedFileOperationMode()
        {
            if (this.rbFileOperationCopy?.Checked == true) return FileOperationMode.Copy;
            if (this.rbFileOperationNone?.Checked == true) return FileOperationMode.None;
            return FileOperationMode.Move;
        }

        private SortingMode GetSelectedSortingMode()
        {
            return SortingMode.KeywordsOnly;
        }

        // -----------------------------------------------------------------
        // === МЕТОДИ ЛОГУВАННЯ ТА УТИЛІТИ ===
        // -----------------------------------------------------------------
        private void LogToLogListView(string message)
        {
            if (this.lvLog == null) return;

            if (this.lvLog.InvokeRequired)
            {
                this.lvLog.Invoke(new Action(() => LogToLogListView(message)));
                return;
            }
            string timestamp = DateTime.Now.ToString("HH:mm:ss");
            var item = new ListViewItem(new[] { timestamp, message });
            if (message.Contains("❌") || message.Contains("Помилка")) item.BackColor = System.Drawing.Color.LightCoral;
            else if (message.Contains("✅")) item.BackColor = System.Drawing.Color.LightGreen;
            else if (message.Contains("⚠️") || message.Contains("[Діагностика]") || message.Contains("примусово")) item.BackColor = System.Drawing.Color.LightYellow;

            this.lvLog.Items.Add(item);
            if (this.lvLog.Items.Count > 0) this.lvLog.EnsureVisible(this.lvLog.Items.Count - 1);
        }

        private void LogToFilesListView(string statusIcon, string message)
        {
            if (this.lvFiles == null) return;

            if (this.lvFiles.InvokeRequired)
            {
                this.lvFiles.Invoke(new Action(() => LogToFilesListView(statusIcon, message)));
                return;
            }
            this.lvFiles.Items.Add(new ListViewItem(new[] { statusIcon, message }));
            if (this.lvFiles.Items.Count > 0) this.lvFiles.EnsureVisible(this.lvFiles.Items.Count - 1);
        }

        private void ListView_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.C)
            {
                ListView listView = sender as ListView;
                if (listView == null || listView.SelectedItems.Count == 0) return;
                var copyText = new StringBuilder();
                foreach (ListViewItem item in listView.SelectedItems)
                {
                    string line = string.Join("\t", item.SubItems.Cast<ListViewItem.ListViewSubItem>().Select(sub => sub.Text));
                    copyText.AppendLine(line);
                }
                try
                {
                    Clipboard.SetText(copyText.ToString());
                    e.Handled = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Помилка копіювання: {ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // -----------------------------------------------------------------
        // === ФУНКЦІОНАЛ: ОНОВЛЕННЯ ТА ВІДКРИТТЯ ПАПКИ ===
        // -----------------------------------------------------------------

        private void RefreshProgramState()
        {
            LogToLogListView("🔄 Оновлення даних програми...");

            if (this.txtTargetFolder != null && Directory.Exists(this.txtTargetFolder.Text))
            {
                ScanAndDisplaySubFolders(this.txtTargetFolder.Text);
            }

            if (!string.IsNullOrWhiteSpace(_currentSourcePath) && Directory.Exists(_currentSourcePath))
            {
                LoadSourceFiles(_currentSourcePath);
            }

            LogToLogListView("✅ Оновлення завершено.");
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshProgramState();
        }

        private void btnOpenTarget_Click(object sender, EventArgs e)
        {
            if (this.txtTargetFolder == null || string.IsNullOrWhiteSpace(this.txtTargetFolder.Text))
            {
                LogToLogListView("⚠️ Неможливо відкрити: Цільова папка не вибрана.");
                return;
            }

            string path = this.txtTargetFolder.Text;

            if (Directory.Exists(path))
            {
                try
                {
                    System.Diagnostics.Process.Start("explorer.exe", path);
                    LogToLogListView($"ℹ️ Відкрито цільову папку: {path}");
                }
                catch (Exception ex)
                {
                    LogToLogListView($"❌ Помилка відкриття папки: {ex.Message}");
                }
            }
            else
            {
                LogToLogListView($"❌ Папка не існує: {path}");
            }
        }

        // -----------------------------------------------------------------
        // === ЛОГІКА ДИНАМІЧНИХ КНОПОК ПАПОК ===
        // -----------------------------------------------------------------

        private void ScanAndDisplaySubFolders(string targetPath)
        {
            if (this.flowLayoutPanelFolders == null)
            {
                LogToLogListView("❌ Критична помилка: Елемент 'flowLayoutPanelFolders' не знайдено.");
                return;
            }

            this.flowLayoutPanelFolders.Controls.Clear();
            this.flowLayoutPanelFolders.Visible = false;

            if (string.IsNullOrWhiteSpace(targetPath) || !Directory.Exists(targetPath))
            {
                LogToLogListView("ℹ️ Неможливо сканувати: Цільова папка не існує.");
                return;
            }

            try
            {
                var subDirectories = Directory.GetDirectories(targetPath, "*", SearchOption.TopDirectoryOnly);
                int foldersCount = 0;

                foreach (string dirPath in subDirectories)
                {
                    try
                    {
                        int fileCount = Directory.GetFiles(dirPath, "*", SearchOption.TopDirectoryOnly)
                                             .Count(f => (File.GetAttributes(f) & (FileAttributes.Hidden | FileAttributes.System)) == 0);

                        if (fileCount > 0)
                        {
                            string folderName = Path.GetFileName(dirPath);
                            string buttonText = $"{folderName} - {fileCount}";

                            var button = new Button
                            {
                                Text = buttonText,
                                Tag = dirPath,
                                AutoSize = true,
                                Margin = new Padding(5)
                            };

                            button.Click += SubFolderButton_Click;
                            this.flowLayoutPanelFolders.Controls.Add(button);
                            foldersCount++;
                        }
                    }
                    catch (Exception ex)
                    {
                        LogToLogListView($"❌ Помилка сканування підпапки {Path.GetFileName(dirPath)}: {ex.Message}");
                    }
                }

                LogToLogListView($"✅ Відскановано підпапки цільового шляху. Знайдено {foldersCount} папок з файлами.");
                this.flowLayoutPanelFolders.Visible = true;
            }
            catch (Exception ex)
            {
                LogToLogListView($"❌ Критична помилка сканування цільової папки: {ex.Message}");
            }
        }

        private void SubFolderButton_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null) return;

            string folderPath = btn.Tag?.ToString();

            if (string.IsNullOrWhiteSpace(folderPath) || !Directory.Exists(folderPath))
            {
                LogToLogListView($"❌ Недійсний шлях папки: {folderPath}");
                return;
            }

            _currentSourcePath = folderPath;
            LogToLogListView($"ℹ️ Папка для перейменування вибрана: {Path.GetFileName(folderPath)}");
            LoadSourceFiles(folderPath);
        }

        // -----------------------------------------------------------------
        // === ЗАВАНТАЖЕННЯ/ОБРОБКА СПИСКУ ФАЙЛІВ ДЛЯ РЕДАГУВАННЯ ===
        // -----------------------------------------------------------------

        private void LoadSourceFiles(string folderPath)
        {
            if (this.lvSourceFiles == null)
            {
                LogToLogListView($"❌ Внутрішня помилка: ListView 'lvSourceFiles' не ініціалізовано.");
                return;
            }

            this.lvSourceFiles.Items.Clear();
            if (!Directory.Exists(folderPath))
            {
                LogToLogListView($"❌ Вхідна папка для перейменування не існує: {folderPath}");
                return;
            }

            try
            {
                var files = Directory.GetFiles(folderPath, "*", SearchOption.TopDirectoryOnly);
                LogToLogListView($"✅ Знайдено {files.Length} файлів у папці: {Path.GetFileName(folderPath)}.");

                this.lvSourceFiles.BeginUpdate();

                // Встановлюємо прапор, щоб ItemCheck не блокував
                isUpdatingCheckState = true;

                foreach (var filePath in files)
                {
                    string fileName = Path.GetFileName(filePath);
                    var item = new ListViewItem(fileName)
                    {
                        Tag = filePath
                    };

                    if (fileName.StartsWith("+ "))
                    {
                        // Цей рядок тепер не буде блокуватися
                        item.Checked = true;
                    }

                    this.lvSourceFiles.Items.Add(item);
                }
            }
            catch (Exception ex)
            {
                LogToLogListView($"❌ Помилка завантаження файлів для перейменування: {ex.Message}");
            }
            finally
            {
                // Знімаємо прапор
                isUpdatingCheckState = false;

                this.lvSourceFiles.EndUpdate();
                UpdateSelectAllCheckboxState();
            }
        }

        private void btnMoveToSubfolder_Click(object sender, EventArgs e)
        {
            if (this.lvSourceFiles == null || this.lvSourceFiles.SelectedItems.Count == 0)
            {
                MessageBox.Show("Будь ласка, виберіть файли для переміщення.", "Попередження", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (this.txtTargetFolder == null || !Directory.Exists(this.txtTargetFolder.Text))
            {
                MessageBox.Show("Цільова папка не вибрана або не існує.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string newSubfolderName = string.Empty;
            string targetRoot = this.txtTargetFolder.Text;

            try
            {
                using (var selectForm = new SelectFolderForm(_processor))
                {
                    if (selectForm.ShowDialog() == DialogResult.OK)
                    {
                        newSubfolderName = selectForm.SelectedSubfolderName.Trim();
                    }
                }
            }
            catch (TypeLoadException)
            {
                MessageBox.Show("Помилка: Клас 'SelectFolderForm' не знайдено.", "Критична помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LogToLogListView("❌ Критична помилка: Клас SelectFolderForm не знайдено.");
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка при виклику форми вибору папки: {ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LogToLogListView($"❌ Помилка: {ex.Message}");
                return;
            }

            if (string.IsNullOrWhiteSpace(newSubfolderName))
            {
                LogToLogListView("ℹ️ Операцію переміщення скасовано або не вибрано папку.");
                return;
            }

            string finalDestFolder = Path.Combine(targetRoot, newSubfolderName);
            Directory.CreateDirectory(finalDestFolder);

            LogToLogListView($"==== 🚚 ПЕРЕМІЩЕННЯ ДО ПАПКИ '{newSubfolderName}' ====");
            int successCount = 0;

            var itemsToProcess = this.lvSourceFiles.SelectedItems.Cast<ListViewItem>().ToList();

            this.lvSourceFiles.BeginUpdate();
            try
            {
                foreach (ListViewItem item in itemsToProcess)
                {
                    string originalPath = item.Tag?.ToString();
                    if (string.IsNullOrWhiteSpace(originalPath) || !File.Exists(originalPath))
                    {
                        LogToLogListView($"❌ Пропущено: Файл '{item.Text}' не знайдено.");
                        continue;
                    }

                    try
                    {
                        string newPath = _processor.GetNewRenamedPath(originalPath, newSubfolderName, targetRoot);
                        string newFileName = Path.GetFileName(newPath);

                        if (File.Exists(newPath))
                        {
                            LogToLogListView($"❌ Помилка: Файл '{newFileName}' вже існує у цільовій папці. Пропущено.");
                            continue;
                        }

                        File.Move(originalPath, newPath);
                        LogToLogListView($"✅ Переміщено: '{item.Text}' -> '{newFileName}' у папку '{newSubfolderName}'");
                        item.Remove();
                        successCount++;
                    }
                    catch (Exception ex)
                    {
                        LogToLogListView($"❌ Помилка переміщення '{item.Text}': {ex.Message}");
                    }
                }
            }
            finally
            {
                this.lvSourceFiles.EndUpdate();
            }

            LogToLogListView($"==== 🏁 ПЕРЕМІЩЕННЯ ЗАВЕРШЕНО. Успішно переміщено: {successCount} файлів. ====");
            UpdateSelectAllCheckboxState();

            if (this.txtTargetFolder != null)
            {
                ScanAndDisplaySubFolders(this.txtTargetFolder.Text);
            }
        }

        private void btnDeleteSelectedFiles_Click(object sender, EventArgs e)
        {
            if (this.lvSourceFiles == null || this.lvSourceFiles.SelectedItems.Count == 0)
            {
                MessageBox.Show("Будь ласка, виберіть файли для видалення.", "Попередження", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var itemsToProcess = this.lvSourceFiles.SelectedItems.Cast<ListViewItem>().ToList();
            DialogResult confirm = MessageBox.Show(
                $"Ви впевнені, що хочете остаточно ВИДАЛИТИ {itemsToProcess.Count} вибраних файлів? Ця дія незворотна.",
                "Підтвердження видалення", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm == DialogResult.No) return;

            LogToLogListView("==== 🗑️ ВИДАЛЕННЯ ВИБРАНИХ ФАЙЛІВ ====");
            int successCount = 0;

            this.lvSourceFiles.BeginUpdate();
            try
            {
                foreach (ListViewItem item in itemsToProcess)
                {
                    string originalPath = item.Tag?.ToString();
                    if (string.IsNullOrWhiteSpace(originalPath) || !File.Exists(originalPath))
                    {
                        LogToLogListView($"❌ Пропущено: Файл '{item.Text}' не знайдено.");
                        item.Remove();
                        continue;
                    }

                    try
                    {
                        File.Delete(originalPath);
                        LogToLogListView($"✅ Видалено: {item.Text}");
                        item.Remove();
                        successCount++;
                    }
                    catch (Exception ex)
                    {
                        LogToLogListView($"❌ Помилка видалення '{item.Text}': {ex.Message}");
                    }
                }
            }
            finally
            {
                this.lvSourceFiles.EndUpdate();
            }

            LogToLogListView($"==== 🏁 ВИДАЛЕННЯ ЗАВЕРШЕНО. Успішно видалено: {successCount} файлів. ====");
            UpdateSelectAllCheckboxState();
        }

        private void btnApplyChanges_Click(object sender, EventArgs e)
        {
            if (this.lvSourceFiles == null) return;
            string sourcePath = _currentSourcePath;

            if (string.IsNullOrWhiteSpace(sourcePath) || !Directory.Exists(sourcePath))
            {
                MessageBox.Show("Будь ласка, спочатку виберіть папку для перейменування.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            LogToLogListView("==== 💾 ЗАСТОСУВАННЯ ЗМІН ІМЕН ФАЙЛІВ ====");
            int changesCount = 0;
            var itemsToProcess = this.lvSourceFiles.Items.Cast<ListViewItem>().ToList();

            this.lvSourceFiles.BeginUpdate();
            try
            {
                foreach (ListViewItem item in itemsToProcess)
                {
                    string originalPath = item.Tag?.ToString();
                    if (string.IsNullOrWhiteSpace(originalPath) || !File.Exists(originalPath))
                    {
                        LogToLogListView($"❌ Помилка: Оригінальний файл для '{item.Text}' не знайдено. Видалення запису.");
                        item.Remove();
                        continue;
                    }

                    string currentFileName = Path.GetFileName(originalPath);
                    string desiredFileName = item.Text;
                    string newPath = Path.Combine(sourcePath, desiredFileName);

                    if (currentFileName != desiredFileName)
                    {
                        try
                        {
                            File.Move(originalPath, newPath);
                            LogToLogListView($"✅ Перейменовано: '{currentFileName}' -> '{desiredFileName}'");
                            item.Tag = newPath;
                            changesCount++;
                        }
                        catch (Exception ex)
                        {
                            LogToLogListView($"❌ Помилка перейменування '{currentFileName}': {ex.Message}");
                        }
                    }
                }
            }
            finally
            {
                this.lvSourceFiles.EndUpdate();
            }

            LogToLogListView($"==== 🏁 ЗАСТОСУВАННЯ ЗМІН ЗАВЕРШЕНО. Змінено: {changesCount} файлів. ====");
            LoadSourceFiles(sourcePath);

            if (this.txtTargetFolder != null)
            {
                ScanAndDisplaySubFolders(this.txtTargetFolder.Text);
            }
        }

        // -----------------------------------------------------------------
        // === ЛОГІКА DRAG & DROP ТА ВИБІР ЦІЛЬОВОЇ ПАПКИ ===
        // -----------------------------------------------------------------

        private void btnSelectFolder_Click(object sender, EventArgs e)
        {
            if (this.txtTargetFolder == null) return;
            string currentTargetPath = this.txtTargetFolder.Text;
            string initialPath = Directory.Exists(currentTargetPath) ? currentTargetPath : AppDomain.CurrentDomain.BaseDirectory;

            using (var fbd = new FolderBrowserDialog())
            {
                fbd.SelectedPath = initialPath;
                if (fbd.ShowDialog() == DialogResult.OK && !string.IsNullOrWhiteSpace(fbd.SelectedPath))
                {
                    this.txtTargetFolder.Text = fbd.SelectedPath;
                    _processor.SaveLastInputPath(fbd.SelectedPath);
                    LogToLogListView($"✅ Нова цільова папка вибрана: {fbd.SelectedPath}");
                    ScanAndDisplaySubFolders(fbd.SelectedPath);
                }
            }
        }

        private void lvFiles_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effect = DragDropEffects.Move;
            }
            else
            {
                e.Effect = DragDropEffects.None;
            }
        }

        private async void lvFiles_DragDrop(object sender, DragEventArgs e)
        {
            if (this.txtTargetFolder == null || this.lvFiles == null || this.lvLog == null) return;

            string[] filesAndFolders = (string[])e.Data.GetData(DataFormats.FileDrop);
            string targetRootFolder = this.txtTargetFolder.Text;

            if (string.IsNullOrWhiteSpace(targetRootFolder) || !Directory.Exists(targetRootFolder))
            {
                MessageBox.Show("Будь ласка, спочатку виберіть ЦІЛЬОВУ папку!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            this.lvFiles.Items.Clear();
            this.lvLog.Items.Clear();

            SortingMode currentSortingMode = GetSelectedSortingMode();
            FileOperationMode currentFileOperationMode = GetSelectedFileOperationMode();
            bool archiveSourceEnabled = this.cbArchiveSource?.Checked == true;
            const string ALL_INBOX_FOLDER = "Всі вхідні";
            string finalRootForSource = targetRootFolder;

            if (archiveSourceEnabled)
            {
                finalRootForSource = Path.Combine(targetRootFolder, ALL_INBOX_FOLDER);
                Directory.CreateDirectory(finalRootForSource);
                LogToLogListView($"ℹ️ Створено папку для архівування оригіналів: {ALL_INBOX_FOLDER}");
            }

            foreach (string sourcePath in filesAndFolders)
            {
                string objectName = Path.GetFileName(sourcePath);
                string tempExtractionPath = null;
                LogToLogListView($"==== 🚀 ПОЧАТОК ОБРОБКИ ОБ'ЄКТА: {objectName} ====");

                try
                {
                    LogToLogListView("➡️ ЕТАП 1: Копіювання, розпакування та 'сплющення' в TEMP...");
                    tempExtractionPath = Path.Combine(Path.GetTempPath(), "TeleSort_" + Guid.NewGuid().ToString("N"));
                    Directory.CreateDirectory(tempExtractionPath);

                    await Task.Run(() =>
                    {
                        CopyOriginalObjectToTemp(sourcePath, tempExtractionPath);
                        HandleArchivesInTemp(tempExtractionPath);
                        LogToLogListView("   Проводиться 'сплющення'...");
                        FlattenDirectories(tempExtractionPath, tempExtractionPath);
                        CleanUpDirectories(tempExtractionPath);
                    });

                    LogToLogListView("   Підготовка файлів завершена.");
                    LogToLogListView("➡️ ЕТАП 2: Аналіз вмісту для визначення Організації...");

                    OrganizationRule matchedOrg = _processor.GetOrganizationByContent(tempExtractionPath);
                    string organizationPrefix = (matchedOrg?.Name ?? "невідома_організація").ToLowerInvariant();

                    string originalExtension = Path.GetExtension(objectName);
                    string newSourceName = $"{organizationPrefix}{originalExtension}";
                    string finalDestSourcePathWithNewName = Path.Combine(finalRootForSource, newSourceName);
                    string finalSourcePath = _processor.GetUniqueFilePath(finalDestSourcePathWithNewName);
                    string finalSourceName = Path.GetFileName(finalSourcePath);
                    FileAttributes attributes = File.GetAttributes(sourcePath);
                    string operationMessage = "залишено без змін";

                    if (currentFileOperationMode != FileOperationMode.None)
                    {
                        bool isDirectory = attributes.HasFlag(FileAttributes.Directory);
                        if (isDirectory)
                        {
                            if (currentFileOperationMode == FileOperationMode.Move)
                            {
                                CopyDirectory(sourcePath, finalSourcePath);
                                Directory.Delete(sourcePath, recursive: true);
                                operationMessage = "перейменовано та переміщено (Папка, Copy+Delete)";
                            }
                            else // Copy
                            {
                                CopyDirectory(sourcePath, finalSourcePath);
                                operationMessage = "перейменовано та скопійовано (Папка)";
                            }
                        }
                        else // Is a file
                        {
                            if (currentFileOperationMode == FileOperationMode.Move)
                            {
                                File.Copy(sourcePath, finalSourcePath, overwrite: true);
                                File.Delete(sourcePath);
                                operationMessage = "перейменовано та переміщено (Copy+Delete)";
                            }
                            else // Copy
                            {
                                File.Copy(sourcePath, finalSourcePath, true);
                                operationMessage = "перейменовано та скопійовано";
                            }
                        }
                    }

                    string finalPathDisplay = archiveSourceEnabled ? $"{ALL_INBOX_FOLDER}/{finalSourceName}" : finalSourceName;
                    LogToLogListView($"   Оригінал {operationMessage}. Шлях: {finalPathDisplay}");
                    LogToLogListView($"➡️ ЕТАП 3: Сортування вмісту...");

                    var allFilesToProcess = Directory.GetFiles(tempExtractionPath, "*", SearchOption.TopDirectoryOnly);
                    LogToLogListView($"   Знайдено {allFilesToProcess.Length} файлів для сортування.");
                    List<string> movedFileNames = new List<string>();

                    foreach (string fileInTempPath in allFilesToProcess)
                    {
                        string tempFileName = Path.GetFileName(fileInTempPath);
                        string content = _processor.GetFileTextContent(fileInTempPath);
                        if (!string.IsNullOrWhiteSpace(content))
                            LogToLogListView($"   - Обробка файлу: {tempFileName} ({content.Length} символів).");
                        else
                            LogToLogListView($"   - Обробка файлу: {tempFileName} (Вміст порожній).");

                        string subFolderName = FileProcessor.OTHER_FOLDER;
                        SubFolderRule matchedSubRule = _processor.GetSubFolderByContent(content, currentSortingMode);

                        if (matchedSubRule != null)
                        {
                            subFolderName = matchedSubRule.FolderName;
                            LogToLogListView($"     ✅ Тип визначено: {subFolderName}.");
                        }
                        else
                        {
                            LogToLogListView($"     ⚠️ Тип не визначено. Призначено папку: {subFolderName}.");
                        }

                        string extension = Path.GetExtension(tempFileName);
                        string newFileNameForContent = $"{organizationPrefix}_{subFolderName.ToLowerInvariant()}{extension}";
                        string finalSubFolder = Path.Combine(targetRootFolder, subFolderName);
                        Directory.CreateDirectory(finalSubFolder);

                        string finalDestPathWithNewName = Path.Combine(finalSubFolder, newFileNameForContent);
                        string finalDestPath = _processor.GetUniqueFilePath(finalDestPathWithNewName);

                        File.Copy(fileInTempPath, finalDestPath, overwrite: true);
                        File.Delete(fileInTempPath);
                        LogToLogListView($"     ➡️ Переміщено до: {Path.GetFileName(finalSubFolder)}/{Path.GetFileName(finalDestPath)}");
                        movedFileNames.Add(Path.GetFileName(finalDestPath));
                    }

                    string summary = movedFileNames.Any() ? $"{movedFileNames.Count} файлів сортовано" : "0 файлів сортовано";
                    LogToFilesListView("✅", $"{objectName} (Орг.: {organizationPrefix}). Вміст: {summary}.");
                }
                catch (Exception ex)
                {
                    LogToFilesListView("❌", $"{objectName}: Критична помилка: {ex.Message}");
                    LogToLogListView($"❌ Критична помилка обробки {objectName}: {ex.Message}");
                }
                finally
                {
                    if (!string.IsNullOrEmpty(tempExtractionPath) && Directory.Exists(tempExtractionPath))
                    {
                        try { Directory.Delete(tempExtractionPath, true); } catch { }
                    }
                    LogToLogListView("==== Очищення тимчасової папки завершено. ====");
                }
            }
            ScanAndDisplaySubFolders(targetRootFolder);
        }

        // -----------------------------------------------------------------
        // === ДОПОМІЖНІ МЕТОДИ DRAG & DROP ===
        // -----------------------------------------------------------------

        private void CopyDirectory(string sourceDir, string destinationDir)
        {
            var dir = new DirectoryInfo(sourceDir);
            if (!dir.Exists) throw new DirectoryNotFoundException($"Source directory not found: {dir.FullName}");

            Directory.CreateDirectory(destinationDir);

            foreach (FileInfo file in dir.GetFiles())
            {
                string targetFilePath = Path.Combine(destinationDir, file.Name);
                file.CopyTo(targetFilePath, true);
            }

            foreach (DirectoryInfo subDir in dir.GetDirectories())
            {
                string newDestinationDir = Path.Combine(destinationDir, subDir.Name);
                CopyDirectory(subDir.FullName, newDestinationDir);
            }
        }

        private void CopyOriginalObjectToTemp(string sourcePath, string destinationPath)
        {
            try
            {
                FileAttributes attributes = File.GetAttributes(sourcePath);
                if (attributes.HasFlag(FileAttributes.Directory))
                {
                    CopyDirectory(sourcePath, Path.Combine(destinationPath, Path.GetFileName(sourcePath)));
                }
                else
                {
                    string destFileName = Path.Combine(destinationPath, Path.GetFileName(sourcePath));
                    File.Copy(sourcePath, _processor.GetUniqueFilePath(destFileName), true);
                }
            }
            catch (FileNotFoundException)
            {
                LogToLogListView($"⚠️ Файл не знайдено під час копіювання в TEMP: {sourcePath}");
            }
            catch (Exception ex)
            {
                LogToLogListView($"❌ Помилка копіювання в TEMP: {ex.Message}");
            }
        }

        private void FlattenDirectories(string rootDirectory, string targetRoot)
        {
            foreach (string dir in Directory.GetDirectories(rootDirectory, "*", SearchOption.TopDirectoryOnly))
            {
                FlattenDirectories(dir, targetRoot);
                foreach (string file in Directory.GetFiles(dir, "*", SearchOption.TopDirectoryOnly))
                {
                    string fileName = Path.GetFileName(file);
                    string destFileName = Path.Combine(targetRoot, fileName);
                    try
                    {
                        string uniqueDestPath = _processor.GetUniqueFilePath(destFileName);
                        File.Move(file, uniqueDestPath);
                    }
                    catch (Exception ex)
                    {
                        LogToLogListView($"   ❌ Помилка переміщення файлу під час сплющення {fileName}: {ex.Message}");
                    }
                }
            }
        }

        private void CleanUpDirectories(string rootDirectory)
        {
            var directoriesToDelete = Directory.GetDirectories(rootDirectory, "*", SearchOption.TopDirectoryOnly);
            foreach (var dir in directoriesToDelete)
            {
                try
                {
                    LogToLogListView($"   Видалення тимчасової вкладеної папки: {Path.GetFileName(dir)}");
                    Directory.Delete(dir, true);
                }
                catch (Exception ex)
                {
                    LogToLogListView($"   ❌ Помилка видалення вкладеної папки {Path.GetFileName(dir)}: {ex.Message}");
                }
            }
        }

        private void HandleArchivesInTemp(string directoryPath)
        {
            LogToLogListView("   Запуск рекурсивної обробки архівів...");
            bool archivesFound;
            int iteration = 0;
            do
            {
                archivesFound = false;
                iteration++;
                LogToLogListView($"      Ітерація {iteration}: Пошук архівів.");

                var zipArchives = Directory.GetFiles(directoryPath, "*.zip", SearchOption.AllDirectories).ToList();
                if (!zipArchives.Any())
                {
                    LogToLogListView("      Архівів не знайдено.");
                    break;
                }

                List<string> successfullyExtracted = new List<string>();
                foreach (var zipArchivePath in zipArchives)
                {
                    try
                    {
                        string extractToDir = Path.GetDirectoryName(zipArchivePath);
                        string zipFileName = Path.GetFileName(zipArchivePath);
                        LogToLogListView($"      - Розпакування: {zipFileName}...");

                        ZipFile.ExtractToDirectory(zipArchivePath, extractToDir);
                        successfullyExtracted.Add(zipArchivePath);
                        archivesFound = true;
                    }
                    catch (Exception ex)
                    {
                        LogToLogListView($"      ❌ Помилка розпакування {Path.GetFileName(zipArchivePath)}: {ex.Message}");
                    }
                }

                foreach (var path in successfullyExtracted)
                {
                    try { File.Delete(path); }
                    catch (Exception ex)
                    {
                        LogToLogListView($"      ❌ Помилка видалення архіву {Path.GetFileName(path)}: {ex.Message}");
                    }
                }
            } while (archivesFound);
        }
    }
}