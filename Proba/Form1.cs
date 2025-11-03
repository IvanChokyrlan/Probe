using Aspose.Cells.Rendering;
using Aspose.Words.Settings;
using Spire.Doc;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing; // Для System.Drawing.Size (у btnPrintAndSort_Click)
using System.Drawing.Printing;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks; // Для System.Threading.Tasks.Task (якщо використовується)
using System.Windows.Forms;
using YourProjectNamespace;




namespace Proba
{
    // ПРИМІТКА: Припускається, що у Form1.Designer.cs додані:
    // - flowLayoutPanelFolders (FlowLayoutPanel)
    // - btnRefresh (Button)
    // - btnOpenTarget (Button)
    // - btnMoveToSubfolder (Button)
    // - btnDeleteSelectedFiles (Button)
    // - lvSourceFiles (ListView)
    // - txtTargetFolder (TextBox)
    // - lvLog (ListView)
    // - lvFiles (ListView)
    // - cbArchiveSource (CheckBox)
    // - rbFileOperationCopy, rbFileOperationNone (RadioButton - для GetSelectedFileOperationMode)

    public partial class Form1 : Form
    {
        private readonly FileProcessor _processor = new FileProcessor();

        // -----------------------------------------------------------------
        // === ЗМІННІ-ЧЛЕНИ ===
        // -----------------------------------------------------------------
        private bool isUpdatingCheckState = false;
        private string _currentSourcePath = string.Empty;
        private bool isUpdatingSelectAll = false;



        // Посилання на елементи керування (для ініціалізації, якщо вони не в Designer)

        // -----------------------------------------------------------------

        public Form1()
        {
            InitializeComponent();
            _processor.OnLogMessage += LogToLogListView;

            // Динамічний пошук та збереження посилань на ключові елементи
            FindControls();

            // Ініціалізація та завантаження останнього шляху
            InitializePaths();

            // Налаштування ListView
            SetupListViews();

            // Додаткові підписки для lvSourceFiles
            if (lvSourceFiles != null)
            {
                lvSourceFiles.KeyDown += ListView_KeyDown;
                lvSourceFiles.DoubleClick += lvSourceFiles_DoubleClick;
                lvSourceFiles.ItemChecked += lvSourceFiles_ItemChecked; // Додано підписку
            }

        }

        // Ця функція допомагає знайти принтер за замовчуванням




        private void PrintFile(string filePath, System.Drawing.Printing.PrinterSettings settings)
        {
            string extension = Path.GetExtension(filePath).ToLowerInvariant();
            const int MaxPagesOrSheets = 2;

            string printerName = settings.PrinterName;

            if (string.IsNullOrEmpty(printerName))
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
                        // Завантажуємо документ
                        doc.LoadFromFile(filePath);

                        // Отримуємо кількість сторінок
                        int pageCount = doc.GetPageCount();

                        if (pageCount > MaxPagesOrSheets)
                        {
                            LogToLogListView($"❌ Файл '{Path.GetFileName(filePath)}' ПРОПУЩЕНО: {pageCount} сторінок. Ліміт: {MaxPagesOrSheets}.");
                            return;
                        }

                        // Налаштовуємо принтер
                        doc.PrintDocument.PrinterSettings = settings;

                        // Виконуємо друк
                        doc.PrintDocument.Print();

                        LogToLogListView($"🖨️ Документ '{Path.GetFileName(filePath)}' ({pageCount} стор.) успішно відправлено на друк. Режим: {GetDuplexDescription(settings.Duplex)}");
                    }
                }
                else if (extension == ".pdf")
                {
                    // Для PDF використовуємо системний спосіб
                    PrintPdfWithSystem(filePath, settings);
                }
                else if (extension == ".txt")
                {
                    // Для текстових файлів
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
                // Отримуємо кількість сторінок PDF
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
                // Простий спосіб оцінки кількості сторінок PDF
                using (FileStream fs = File.OpenRead(filePath))
                using (StreamReader reader = new StreamReader(fs))
                {
                    string content = reader.ReadToEnd();
                    // Шукаємо кількість входжень "/Type/Page" у PDF
                    System.Text.RegularExpressions.Regex regex = new System.Text.RegularExpressions.Regex(@"/Type\s*/Page\b");
                    var matches = regex.Matches(content);
                    return Math.Max(1, matches.Count);
                }
            }
            catch
            {
                return 1; // Якщо не вдалося визначити, повертаємо 1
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
            // Приблизна оцінка: ~60 рядків на сторінку
            int lines = content.Split('\n').Length;
            return Math.Max(1, (int)Math.Ceiling(lines / 60.0));
        }

        // Допоміжний метод для опису режиму дуплексу
        private string GetDuplexDescription(System.Drawing.Printing.Duplex duplex)
        {
            if (duplex == System.Drawing.Printing.Duplex.Simplex)
                return "односторонній";
            else if (duplex == System.Drawing.Printing.Duplex.Vertical)
                return "двосторонній (вертикальний)";
            else if (duplex == System.Drawing.Printing.Duplex.Horizontal)
                return "двосторонній (горизонтальний)";
            else
                return "невідомий";
        }

        private void btnPrintAndSort_Click(object sender, EventArgs e)
        {
            if (lvSourceFiles.Items.Count == 0)
            {
                MessageBox.Show("Список файлів порожній.", "Інформація", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // ===============================================
            // КРОК 1: ВИКЛИК ОКРЕМОЇ ФОРМИ ДЛЯ НАЛАШТУВАНЬ ДРУКУ
            // ===============================================
            System.Drawing.Printing.PrinterSettings selectedSettings;

            // Створюємо та показуємо нову форму як діалогове вікно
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

            // Відображення обраних налаштувань
            string printerName = selectedSettings.PrinterName;
            string duplexMode = GetDuplexDescription(selectedSettings.Duplex);

            LogToLogListView($"==== 🖨️ ПОЧАТОК ПАКЕТНОГО ДРУКУ на принтер: {printerName} (Режим: {duplexMode}) ====");

            // ===============================================
            // КРОК 2: ДРУК ТА ВІДМІТКА ФАЙЛІВ
            // ===============================================
            var itemsToMarkChecked = new List<ListViewItem>();

            foreach (ListViewItem item in lvSourceFiles.Items)
            {
                if (item.Checked == false)
                {
                    string originalPath = item.Tag?.ToString();

                    if (File.Exists(originalPath))
                    {
                        PrintFile(originalPath, selectedSettings); // Використовуємо налаштування з нової форми
                        itemsToMarkChecked.Add(item);
                    }
                }
            }

            LogToLogListView("==== 🖨️ ПАКЕТНИЙ ДРУК ЗАВЕРШЕНО. ====");

            // ===============================================
            // КРОК 3: ВСТАНОВЛЕННЯ ГАЛОЧОК ТА СОРТУВАННЯ
            // ===============================================
            foreach (var item in itemsToMarkChecked)
            {
                item.Checked = true;
            }
            LogToLogListView("==== 🔄 ЗАПУСК СОРТУВАННЯ (btnApplyChanges)... ====");

            //btnApplyChanges_Click(sender, e);
        }


        private void lvSourceFiles_DoubleClick(object sender, EventArgs e)
        {
            // Припускаємо, що lvSourceFiles - це ваша ListView для файлів.
            if (lvSourceFiles == null || lvSourceFiles.SelectedItems.Count == 0) return;

            ListViewItem selectedItem = lvSourceFiles.SelectedItems[0];

            // 💡 Виправлення: Інвертуємо стан Checked, щоб скасувати ефект кліку.
            selectedItem.Checked = !selectedItem.Checked;

            string filePath = selectedItem.Tag?.ToString();

            if (string.IsNullOrWhiteSpace(filePath) || (!File.Exists(filePath) && !Directory.Exists(filePath)))
            {
                LogToLogListView($"❌ Помилка: Шлях до файлу недійсний або об'єкт не знайдено: {selectedItem.Text}");
                return;
            }

            try
            {
                // Додаємо перевірку, щоб коректно відкривати і файли, і папки
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(filePath) { UseShellExecute = true });
                LogToLogListView($"ℹ️ Відкрито об'єкт: {selectedItem.Text}");
            }
            catch (Exception ex)
            {
                LogToLogListView($"❌ Помилка відкриття об'єкта '{selectedItem.Text}': {ex.Message}");
            }
        }

        private void chkSelectAllFiles_CheckedChanged(object sender, EventArgs e)
        {
            if (lvSourceFiles == null || isUpdatingSelectAll) return;

            bool isChecked = (sender as CheckBox).Checked;

            // Встановлюємо прапор, щоб уникнути виклику UpdateSelectAllCheckboxState для кожного файлу
            isUpdatingSelectAll = true;

            lvSourceFiles.BeginUpdate();
            try
            {
                foreach (ListViewItem item in lvSourceFiles.Items)
                {
                    // Встановлюємо стан Checked для всіх елементів
                    item.Checked = isChecked;
                }
            }
            finally
            {
                lvSourceFiles.EndUpdate();
                isUpdatingSelectAll = false; // Знімаємо прапор
            }

            // Можливо, тут вам потрібно оновити стан інших елементів керування, 
            // які залежать від кількості вибраних файлів.
        }

        // Метод перевіряє, чи всі файли вибрані, і оновлює chkSelectAllFiles
        private void UpdateSelectAllCheckboxState()
        {
            if (lvSourceFiles == null || lvSourceFiles.Items.Count == 0)
            {
                // Якщо список порожній, CheckBox має бути знятий
                if (chkSelectAllFiles.Checked)
                {
                    isUpdatingSelectAll = true;
                    chkSelectAllFiles.Checked = false;
                    isUpdatingSelectAll = false;
                }
                return;
            }

            // Перевіряємо, чи є хоча б один не вибраний елемент
            bool allChecked = true;
            foreach (ListViewItem item in lvSourceFiles.Items)
            {
                if (!item.Checked)
                {
                    allChecked = false;
                    break;
                }
            }

            // Встановлюємо стан, тільки якщо він змінився, щоб уникнути зайвого виклику події
            if (chkSelectAllFiles.Checked != allChecked)
            {
                isUpdatingSelectAll = true;
                chkSelectAllFiles.Checked = allChecked;
                isUpdatingSelectAll = false;
            }
        }




        private void FindControls()
        {
            Control[] foundLvSourceFiles = this.Controls.Find("lvSourceFiles", true);
            if (foundLvSourceFiles.Length > 0)
                lvSourceFiles = foundLvSourceFiles[0] as ListView;

            Control[] foundTxtTargetFolder = this.Controls.Find("txtTargetFolder", true);
            if (foundTxtTargetFolder.Length > 0)
                txtTargetFolder = foundTxtTargetFolder[0] as TextBox;
        }

        private void InitializePaths()
        {
            if (txtTargetFolder != null)
            {
                string lastTargetPath = _processor.LoadLastInputPath();
                if (!string.IsNullOrWhiteSpace(lastTargetPath) && Directory.Exists(lastTargetPath))
                {
                    txtTargetFolder.Text = lastTargetPath;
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
            Control[] foundLvLog = this.Controls.Find("lvLog", true);
            Control[] foundLvFiles = this.Controls.Find("lvFiles", true);

            ListView lvLog = foundLvLog.Length > 0 ? foundLvLog[0] as ListView : null;
            ListView lvFiles = foundLvFiles.Length > 0 ? foundLvFiles[0] as ListView : null;

            if (lvLog != null)
            {
                lvLog.FullRowSelect = true;
                lvLog.HideSelection = false;
                if (lvLog.Columns.Count == 0)
                {
                    lvLog.View = View.Details;
                    lvLog.Columns.Add("Час", 60);
                    lvLog.Columns.Add("Повідомлення", 700);
                }
                lvLog.KeyDown += ListView_KeyDown;
            }

            if (lvFiles != null)
            {
                lvFiles.FullRowSelect = true;
                lvFiles.HideSelection = false;
                if (lvFiles.Columns.Count == 0)
                {
                    lvFiles.View = View.Details;
                    lvFiles.Columns.Add("Статус", 70);
                    lvFiles.Columns.Add("Об'єкт", 400);
                }
                lvFiles.AllowDrop = true;
                lvFiles.DragEnter += lvFiles_DragEnter;
                lvFiles.DragDrop += lvFiles_DragDrop;
                lvFiles.KeyDown += ListView_KeyDown;
            }

            if (lvSourceFiles != null)
            {
                lvSourceFiles.FullRowSelect = true;
                lvSourceFiles.HideSelection = false;
                if (lvSourceFiles.Columns.Count == 0)
                {
                    lvSourceFiles.View = View.Details;
                    lvSourceFiles.Columns.Add("Файл", 500);
                    lvSourceFiles.CheckBoxes = true;
                }
            }
        }

        // -----------------------------------------------------------------
        // === МЕТОДИ ДЛЯ ВИЗНАЧЕННЯ РЕЖИМІВ ===
        // -----------------------------------------------------------------
        private FileOperationMode GetSelectedFileOperationMode()
        {
            Control[] copy = this.Controls.Find("rbFileOperationCopy", true);
            Control[] none = this.Controls.Find("rbFileOperationNone", true);

            if (copy.Length > 0 && (copy[0] as RadioButton)?.Checked == true) return FileOperationMode.Copy;
            if (none.Length > 0 && (none[0] as RadioButton)?.Checked == true) return FileOperationMode.None;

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
            Control[] foundLvLog = this.Controls.Find("lvLog", true);
            if (foundLvLog.Length == 0 || !(foundLvLog[0] is ListView lvLog)) return;

            if (lvLog.InvokeRequired)
            {
                lvLog.Invoke(new Action(() => LogToLogListView(message)));
                return;
            }
            string timestamp = DateTime.Now.ToString("HH:mm:ss");
            var item = new ListViewItem(new[] { timestamp, message });
            if (message.Contains("❌") || message.Contains("Помилка")) item.BackColor = System.Drawing.Color.LightCoral;
            else if (message.Contains("✅")) item.BackColor = System.Drawing.Color.LightGreen;
            else if (message.Contains("⚠️") || message.Contains("[Діагностика]") || message.Contains("примусово")) item.BackColor = System.Drawing.Color.LightYellow;
            lvLog.Items.Add(item);
            if (lvLog.Items.Count > 0) lvLog.EnsureVisible(lvLog.Items.Count - 1);
        }

        private void LogToFilesListView(string statusIcon, string message)
        {
            Control[] foundLvFiles = this.Controls.Find("lvFiles", true);
            if (foundLvFiles.Length == 0 || !(foundLvFiles[0] is ListView lvFiles)) return;

            if (lvFiles.InvokeRequired)
            {
                lvFiles.Invoke(new Action(() => LogToFilesListView(statusIcon, message)));
                return;
            }
            lvFiles.Items.Add(new ListViewItem(new[] { statusIcon, message }));
            if (lvFiles.Items.Count > 0) lvFiles.EnsureVisible(lvFiles.Items.Count - 1);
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
                    for (int i = 0; i < item.SubItems.Count; i++)
                    {
                        copyText.Append(item.SubItems[i].Text);
                        if (i < item.SubItems.Count - 1) copyText.Append("\t");
                    }
                    copyText.AppendLine();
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

        // =========================================================
        // === ФУНКЦІОНАЛ: ОНОВЛЕННЯ ТА ВІДКРИТТЯ ПАПКИ ===
        // =========================================================

        private void RefreshProgramState()
        {
            LogToLogListView("🔄 Оновлення даних програми...");

            if (txtTargetFolder != null && Directory.Exists(txtTargetFolder.Text))
            {
                ScanAndDisplaySubFolders(txtTargetFolder.Text);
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
            if (txtTargetFolder == null || string.IsNullOrWhiteSpace(txtTargetFolder.Text))
            {
                LogToLogListView("⚠️ Неможливо відкрити: Цільова папка не вибрана.");
                return;
            }

            string path = txtTargetFolder.Text;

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
            Control[] foundFlowPanel = this.Controls.Find("flowLayoutPanelFolders", true);
            if (foundFlowPanel.Length == 0 || !(foundFlowPanel[0] is FlowLayoutPanel flowPanel)) return;

            flowPanel.Controls.Clear();
            flowPanel.Visible = false;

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
                        // Шукаємо файли, ігноруючи системні/приховані атрибути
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
                            flowPanel.Controls.Add(button);
                            foldersCount++;
                        }
                    }
                    catch (Exception ex)
                    {
                        LogToLogListView($"❌ Помилка сканування підпапки {Path.GetFileName(dirPath)}: {ex.Message}");
                    }
                }

                LogToLogListView($"✅ Відскановано підпапки цільового шляху. Знайдено {foldersCount} папок з файлами.");
                flowPanel.Visible = true;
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
        // === ЛОГІКА СПИСКУ ФАЙЛІВ ТА ПЕРЕЙМЕНУВАННЯ ===
        // -----------------------------------------------------------------

        private void LoadSourceFiles(string folderPath)
        {
            if (lvSourceFiles == null)
            {
                LogToLogListView($"❌ Внутрішня помилка: ListView 'lvSourceFiles' не ініціалізовано.");
                return;
            }

            lvSourceFiles.Items.Clear();
            if (!Directory.Exists(folderPath))
            {
                LogToLogListView($"❌ Вхідна папка для перейменування не існує: {folderPath}");
                return;
            }

            try
            {
                var files = Directory.GetFiles(folderPath, "*", SearchOption.TopDirectoryOnly);
                LogToLogListView($"✅ Знайдено {files.Length} файлів у папці: {Path.GetFileName(folderPath)}.");

                foreach (var filePath in files)
                {
                    string fileName = Path.GetFileName(filePath);
                    var item = new ListViewItem(fileName)
                    {
                        Tag = filePath
                    };

                    if (fileName.StartsWith("+ "))
                    {
                        item.Checked = true;
                    }

                    lvSourceFiles.Items.Add(item);
                }
            }
            catch (Exception ex)
            {
                LogToLogListView($"❌ Помилка завантаження файлів для перейменування: {ex.Message}");
            }
        }



        private void lvSourceFiles_ItemChecked(object sender, ItemCheckedEventArgs e)
        {
            // Захист від рекурсії: якщо ми програмно змінюємо стан, виходимо.
            if (isUpdatingCheckState) return;

            isUpdatingCheckState = true;

            ListViewItem item = e.Item;
            // Отримуємо текст і видаляємо зайві пробіли на початку та в кінці для чистої перевірки
            string originalText = item.Text.Trim();

            // 💡 ВИПРАВЛЕНО: Використовуємо константу "+" та пробіл
            const string prefix = "+ ";

            if (item.Checked)
            {
                // Якщо вибрано, переконатися, що префікс додано
                if (!originalText.StartsWith(prefix))
                {
                    item.Text = prefix + originalText;
                }
            }
            else
            {
                // Якщо знято, видалити префікс
                if (originalText.StartsWith(prefix))
                {
                    // Беремо частину рядка, починаючи після довжини префікса
                    item.Text = originalText.Substring(prefix.Length);
                }
            }

            isUpdatingCheckState = false;

            // 📢 Синхронізація CheckBox "Вибрати все"
            if (!isUpdatingSelectAll)
            {
                UpdateSelectAllCheckboxState();
            }
        }

        // =========================================================================
        // === КНОПКИ УПРАВЛІННЯ ВИДІЛЕНИМИ ФАЙЛАМИ ===
        // =========================================================================

        private void btnMoveToSubfolder_Click(object sender, EventArgs e)
        {
            if (lvSourceFiles == null || lvSourceFiles.SelectedItems.Count == 0)
            {
                MessageBox.Show("Будь ласка, виберіть файли для переміщення.", "Попередження", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (txtTargetFolder == null || !Directory.Exists(txtTargetFolder.Text))
            {
                MessageBox.Show("Цільова папка не вибрана або не існує.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string newSubfolderName = string.Empty;
            string targetRoot = txtTargetFolder.Text;

            // ВИКОРИСТАННЯ SelectFolderForm
            try
            {
                // Потрібно створити цей клас: SelectFolderForm(string targetRootPath)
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
                MessageBox.Show("Помилка: Клас 'SelectFolderForm' не знайдено. Будь ласка, додайте SelectFolderForm.cs до проєкту.", "Критична помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

            var itemsToProcess = lvSourceFiles.SelectedItems.Cast<ListViewItem>().ToList();

            foreach (ListViewItem item in itemsToProcess)
            {
                string originalPath = item.Tag?.ToString();
                string currentFileName = Path.GetFileNameWithoutExtension(originalPath);
                string extension = Path.GetExtension(originalPath);

                if (string.IsNullOrWhiteSpace(originalPath) || !File.Exists(originalPath))
                {
                    LogToLogListView($"❌ Пропущено: Файл '{item.Text}' не знайдено.");
                    continue;
                }

                try
                {
                    string newPath = _processor.GetNewRenamedPath(originalPath, newSubfolderName, targetRoot);
                    string newFileName = Path.GetFileName(newPath); // Отримуємо вже унікалізоване ім'я

                    if (File.Exists(newPath))
                    {
                        LogToLogListView($"❌ Помилка: Файл '{newFileName}' вже існує у цільовій папці. Пропущено.");
                        continue;
                    }

                    // Використовуємо File.Move для переміщення
                    File.Move(originalPath, newPath);
                    LogToLogListView($"✅ Переміщено: '{item.Text}' -> '{newFileName}' у папку '{newSubfolderName}'");

                    item.Tag = newPath;
                    item.Text = newFileName;
                    item.Remove();
                    successCount++;
                }
                catch (Exception ex)
                {
                    LogToLogListView($"❌ Помилка переміщення '{item.Text}': {ex.Message}");
                }
            }

            LogToLogListView($"==== 🏁 ПЕРЕМІЩЕННЯ ЗАВЕРШЕНО. Успішно переміщено: {successCount} файлів. ====");

            if (txtTargetFolder != null)
            {
                ScanAndDisplaySubFolders(txtTargetFolder.Text);
            }
        }

        private void btnDeleteSelectedFiles_Click(object sender, EventArgs e)
        {
            if (lvSourceFiles == null || lvSourceFiles.SelectedItems.Count == 0)
            {
                MessageBox.Show("Будь ласка, виберіть файли для видалення.", "Попередження", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var itemsToProcess = lvSourceFiles.SelectedItems.Cast<ListViewItem>().ToList();

            DialogResult confirm = MessageBox.Show(
                $"Ви впевнені, що хочете остаточно ВИДАЛИТИ {itemsToProcess.Count} вибраних файлів? Ця дія незворотна.",
                "Підтвердження видалення",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirm == DialogResult.No) return;

            LogToLogListView("==== 🗑️ ВИДАЛЕННЯ ВИБРАНИХ ФАЙЛІВ ====");
            int successCount = 0;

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

            LogToLogListView($"==== 🏁 ВИДАЛЕННЯ ЗАВЕРШЕНО. Успішно видалено: {successCount} файлів. ====");
        }

        // =========================================================
        // === ЛОГІКА ЗАСТОСУВАННЯ ЗМІН (ПЕРЕЙМЕНУВАННЯ) ===
        // =========================================================

        private void btnApplyChanges_Click(object sender, EventArgs e)
        {
            if (lvSourceFiles == null) return;

            string sourcePath = _currentSourcePath;

            if (string.IsNullOrWhiteSpace(sourcePath) || !Directory.Exists(sourcePath))
            {
                MessageBox.Show("Будь ласка, спочатку виберіть папку для перейменування, натиснувши одну з кнопок зверху.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            LogToLogListView("==== 💾 ЗАСТОСУВАННЯ ЗМІН ІМЕН ФАЙЛІВ ====");
            int changesCount = 0;

            // Створюємо список, оскільки колекція SelectedItems може змінюватися при видаленні
            foreach (ListViewItem item in lvSourceFiles.Items.Cast<ListViewItem>().ToList())
            {
                string originalPath = item.Tag?.ToString();

                if (string.IsNullOrWhiteSpace(originalPath) || !File.Exists(originalPath))
                {
                    LogToLogListView($"❌ Помилка: Оригінальний файл для '{item.Text}' не знайдено або шлях недійсний. Видалення запису.");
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
                        // File.Move для перейменування на тому ж диску
                        File.Move(originalPath, newPath);
                        LogToLogListView($"✅ Перейменовано: '{currentFileName}' -> '{desiredFileName}'");

                        item.Tag = newPath;
                        item.Text = desiredFileName; // Оновлюємо відображувану назву
                        changesCount++;
                    }
                    catch (Exception ex)
                    {
                        LogToLogListView($"❌ Помилка перейменування '{currentFileName}': {ex.Message}");
                    }
                }
            }

            LogToLogListView($"==== 🏁 ЗАСТОСУВАННЯ ЗМІН ЗАВЕРШЕНО. Змінено: {changesCount} файлів. ====");

            // Після перейменування оновлюємо список
            LoadSourceFiles(sourcePath);

            if (txtTargetFolder != null)
            {
                ScanAndDisplaySubFolders(txtTargetFolder.Text);
            }
        }

        // -----------------------------------------------------------------
        // ЛОГІКА DRAG & DROP ТА ВИБІР ЦІЛЬОВОЇ ПАПКИ
        // -----------------------------------------------------------------

        private void btnSelectFolder_Click(object sender, EventArgs e)
        {
            if (txtTargetFolder == null) return;

            string currentTargetPath = txtTargetFolder.Text;
            string initialPath = Directory.Exists(currentTargetPath) ? currentTargetPath : AppDomain.CurrentDomain.BaseDirectory;

            using (var fbd = new FolderBrowserDialog())
            {
                fbd.SelectedPath = initialPath;

                if (fbd.ShowDialog() == DialogResult.OK && !string.IsNullOrWhiteSpace(fbd.SelectedPath))
                {
                    txtTargetFolder.Text = fbd.SelectedPath;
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
                return;
            }
            e.Effect = DragDropEffects.None;
        }

        private async void lvFiles_DragDrop(object sender, DragEventArgs e)
        {
            if (txtTargetFolder == null) return;

            Control[] foundLvFiles = this.Controls.Find("lvFiles", true);
            Control[] foundLvLog = this.Controls.Find("lvLog", true);
            if (foundLvFiles.Length == 0 || !(foundLvFiles[0] is ListView lvFiles)) return;
            if (foundLvLog.Length == 0 || !(foundLvLog[0] is ListView lvLog)) return;

            string[] filesAndFolders = (string[])e.Data.GetData(DataFormats.FileDrop);
            string targetRootFolder = txtTargetFolder.Text;

            if (string.IsNullOrWhiteSpace(targetRootFolder) || !Directory.Exists(targetRootFolder))
            {
                MessageBox.Show("Будь ласка, спочатку виберіть ЦІЛЬОВУ папку!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            lvFiles.Items.Clear();
            lvLog.Items.Clear();

            SortingMode currentSortingMode = GetSelectedSortingMode();
            FileOperationMode currentFileOperationMode = GetSelectedFileOperationMode();

            bool archiveSourceEnabled = false;
            Control[] foundControls = this.Controls.Find("cbArchiveSource", true);
            if (foundControls.Length > 0 && foundControls[0] is CheckBox cb)
            {
                archiveSourceEnabled = cb.Checked;
            }

            const string ALL_INBOX_FOLDER = "Всі вхідні";
            string finalRootForSource = targetRootFolder;

            if (archiveSourceEnabled)
            {
                finalRootForSource = Path.Combine(targetRootFolder, ALL_INBOX_FOLDER);
                if (!Directory.Exists(finalRootForSource))
                {
                    Directory.CreateDirectory(finalRootForSource);
                    LogToLogListView($"ℹ️ Створено папку для архівування оригіналів: {ALL_INBOX_FOLDER}");
                }
                LogToLogListView("✅ Увімкнено архівування оригіналу до папки 'Всі вхідні'.");
            }


            foreach (string sourcePath in filesAndFolders)
            {
                string objectName = Path.GetFileName(sourcePath);
                string tempExtractionPath = null;

                LogToLogListView($"==== 🚀 ПОЧАТОК ОБРОБКИ ОБ'ЄКТА: {objectName} (Сортування: {currentSortingMode}, Операція: {currentFileOperationMode}) ====");

                try
                {
                    // 1. АНАЛІЗ ТА ПІДГОТОВКА ФАЙЛІВ В ТИМЧАСОВУ ПАПКУ
                    LogToLogListView("➡️ ЕТАП 1: Копіювання, розпакування та 'сплющення' в TEMP...");
                    tempExtractionPath = Path.Combine(Path.GetTempPath(), "TeleSort_" + Guid.NewGuid().ToString("N"));
                    Directory.CreateDirectory(tempExtractionPath);

                    await Task.Run(() =>
                    {
                        // 1.1. Копіюємо оригінал (файл або папку) в TEMP
                        CopyOriginalObjectToTemp(sourcePath, tempExtractionPath);

                        // 1.2. Обробляємо архіви
                        HandleArchivesInTemp(tempExtractionPath);

                        // 1.3. 'СПЛЮЩЕННЯ' (Витягуємо всі файли з усіх вкладених папок у корінь TEMP)
                        LogToLogListView("   Проводиться 'сплющення' (вилучення з вкладених папок).");
                        FlattenDirectories(tempExtractionPath, tempExtractionPath);

                        // 1.4. ОЧИЩЕННЯ (Видаляємо усі папки, що залишилися)
                        CleanUpDirectories(tempExtractionPath);
                    });

                    LogToLogListView("   Підготовка файлів завершена. Вміст TEMP готовий до аналізу.");

                    // 2. ВИЗНАЧЕННЯ ОРГАНІЗАЦІЇ
                    LogToLogListView("➡️ ЕТАП 2: Аналіз вмісту для визначення Організації...");
                    OrganizationRule matchedOrg = _processor.GetOrganizationByContent(tempExtractionPath);

                    string organizationPrefix = (matchedOrg?.Name ?? "невідома_організація").ToLowerInvariant();

                    // 3. ОБРОБКА ОРИГІНАЛУ (ПЕРЕЙМЕНУВАННЯ ТА ПЕРЕМІЩЕННЯ/КОПІЮВАННЯ)

                    string originalExtension = Path.GetExtension(objectName);

                    // ІМ'Я ОРИГІНАЛУ = ТІЛЬКИ ПРЕФІКС ОРГАНІЗАЦІЇ + РОЗШИРЕННЯ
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
                            else // FileOperationMode.Copy
                            {
                                CopyDirectory(sourcePath, finalSourcePath);
                                operationMessage = "перейменовано та скопійовано (Папка)";
                            }
                        }
                        else if (currentFileOperationMode == FileOperationMode.Move)
                        {
                            File.Copy(sourcePath, finalSourcePath, overwrite: true);
                            File.Delete(sourcePath);
                            operationMessage = "перейменовано та переміщено (Copy+Delete)";
                        }
                        else // FileOperationMode.Copy
                        {
                            File.Copy(sourcePath, finalSourcePath, true);
                            operationMessage = "перейменовано та скопійовано";
                        }
                    }

                    string finalPathDisplay = archiveSourceEnabled ?
                        $"{ALL_INBOX_FOLDER}/{finalSourceName}" :
                        finalSourceName;

                    LogToLogListView($"   Оригінал {operationMessage}. Шлях: {finalPathDisplay}");

                    // 4. СОРТУВАННЯ ТА ПЕРЕМІЩЕННЯ ФАЙЛІВ З TEMP
                    LogToLogListView($"➡️ ЕТАП 3: Сортування вмісту (Режим: {currentSortingMode})...");

                    var allFilesToProcess = Directory.GetFiles(tempExtractionPath, "*", SearchOption.TopDirectoryOnly);
                    LogToLogListView($"   Знайдено {allFilesToProcess.Length} файлів для сортування.");

                    List<string> movedFileNames = new List<string>();

                    foreach (string fileInTempPath in allFilesToProcess)
                    {
                        string tempFileName = Path.GetFileName(fileInTempPath);
                        LogToLogListView($"   - Обробка файлу: {tempFileName}");

                        string content = _processor.GetFileTextContent(fileInTempPath);

                        if (string.IsNullOrWhiteSpace(content))
                        {
                            LogToLogListView($"     ⚠️ Вміст файлу порожній. Неможливо визначити тип.");
                        }
                        else
                        {
                            LogToLogListView($"     ✅ Вміст витягнуто ({content.Length} символів).");
                        }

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

                        // Нова назва файлу (ТІЛЬКИ ОРГАНІЗАЦІЯ_ТИП)
                        string newFileNameForContent = $"{organizationPrefix}_{subFolderName.ToLowerInvariant()}{extension}";

                        string finalSubFolder = Path.Combine(targetRootFolder, subFolderName);
                        Directory.CreateDirectory(finalSubFolder);

                        string finalDestPathWithNewName = Path.Combine(finalSubFolder, newFileNameForContent);
                        string finalDestPath = _processor.GetUniqueFilePath(finalDestPathWithNewName);

                        // Переміщення з TEMP до цільової папки (Copy+Delete)
                        File.Copy(fileInTempPath, finalDestPath, overwrite: true);
                        File.Delete(fileInTempPath);
                        LogToLogListView($"     ➡️ Переміщено (Copy+Delete) до: {Path.GetFileName(finalSubFolder)}/{Path.GetFileName(finalDestPath)}");

                        movedFileNames.Add(Path.GetFileName(finalDestPath));
                    }

                    // 5. ФІНАЛЬНИЙ ВИВІД В LVFILES
                    string summary = movedFileNames.Any() ?
                        $"{movedFileNames.Count} файлів сортовано по типах" : "0 файлів сортовано";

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

            // ОНОВЛЕННЯ КНОПОК ПІСЛЯ СОРТУВАННЯ
            ScanAndDisplaySubFolders(targetRootFolder);
        }

        // -----------------------------------------------------------------
        // ДОПОМІЖНІ МЕТОДИ DRAG & DROP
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
            FileAttributes attributes;
            try
            {
                attributes = File.GetAttributes(sourcePath);
            }
            catch (FileNotFoundException)
            {
                return;
            }

            if (attributes.HasFlag(FileAttributes.Directory))
            {
                // Рекурсивне копіювання папки
                CopyDirectory(sourcePath, Path.Combine(destinationPath, Path.GetFileName(sourcePath)));
            }
            else
            {
                // Копіювання файлу
                string destFileName = Path.Combine(destinationPath, Path.GetFileName(sourcePath));
                File.Copy(sourcePath, _processor.GetUniqueFilePath(destFileName), true);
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
                        LogToLogListView($"   ❌ Помилка ПЕРЕМІЩЕННЯ файлу під час сплющення {fileName}: {ex.Message}");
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
                    LogToLogListView("      Архівів не знайдено. Завершення обробки.");
                    break;
                }

                List<string> successfullyExtracted = new List<string>();

                foreach (var zipArchivePath in zipArchives)
                {
                    try
                    {
                        string extractToDir = Path.GetDirectoryName(zipArchivePath);
                        string zipFileName = Path.GetFileName(zipArchivePath);

                        LogToLogListView($"      - Розпакування: {zipFileName} (у {Path.GetFileName(extractToDir)})...");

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
                    try
                    {
                        File.Delete(path);
                    }
                    catch (Exception ex)
                    {
                        LogToLogListView($"      ❌ Помилка видалення архіву {Path.GetFileName(path)}: {ex.Message}");
                    }
                }

            } while (archivesFound);
        }
    }
}