using System;
using System.IO;
using System.Windows.Forms;
using System.Text;
using System.Threading.Tasks;
using System.Linq;
using System.IO.Compression;
using System.Collections.Generic;

namespace Proba
{
    // ПРИМІТКА: Припускається, що в Form1.Designer.cs є необхідні елементи.
    public partial class Form1 : Form
    {
        private readonly FileProcessor _processor = new FileProcessor();

        public Form1()
        {
            InitializeComponent();
            _processor.OnLogMessage += LogToLogListView;

            string lastTargetPath = _processor.LoadLastInputPath();
            if (!string.IsNullOrWhiteSpace(lastTargetPath) && Directory.Exists(lastTargetPath))
            {
                txtTargetFolder.Text = lastTargetPath;
                LogToLogListView($"✅ Завантажено останній цільовий шлях: {lastTargetPath}");
            }
            else
            {
                LogToLogListView("ℹ️ Останній цільовий шлях не знайдено або він не існує.");
            }

            lvLog.FullRowSelect = true;
            lvFiles.FullRowSelect = true;
            lvLog.HideSelection = false;
            lvFiles.HideSelection = false;

            if (lvFiles.Columns.Count == 0)
            {
                lvFiles.View = View.Details;
                lvFiles.Columns.Add("Статус", 70);
                lvFiles.Columns.Add("Об'єкт", 400);
            }
            if (lvLog.Columns.Count == 0)
            {
                lvLog.View = View.Details;
                lvLog.Columns.Add("Час", 60);
                lvLog.Columns.Add("Повідомлення", 700);
            }

            lvFiles.AllowDrop = true;
            lvFiles.DragEnter += lvFiles_DragEnter;
            lvFiles.DragDrop += lvFiles_DragDrop;

            lvLog.KeyDown += ListView_KeyDown;
            lvFiles.KeyDown += ListView_KeyDown;
        }

        // -----------------------------------------------------------------
        // МЕТОДИ ДЛЯ ВИЗНАЧЕННЯ РЕЖИМІВ
        // -----------------------------------------------------------------

        private FileOperationMode GetSelectedFileOperationMode()
        {
            if (rbFileOperationCopy.Checked) return FileOperationMode.Copy;
            if (rbFileOperationNone.Checked) return FileOperationMode.None;
            return FileOperationMode.Move;
        }

        private SortingMode GetSelectedSortingMode()
        {
            return SortingMode.KeywordsOnly;
        }

        // -----------------------------------------------------------------
        // МЕТОДИ ЛОГУВАННЯ
        // -----------------------------------------------------------------

        private void LogToLogListView(string message)
        {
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
            if (lvFiles.InvokeRequired)
            {
                lvFiles.Invoke(new Action(() => LogToFilesListView(statusIcon, message)));
                return;
            }
            lvFiles.Items.Add(new ListViewItem(new[] { statusIcon, message }));
            if (lvFiles.Items.Count > 0) lvFiles.EnsureVisible(lvFiles.Items.Count - 1);
        }

        // -----------------------------------------------------------------
        // МЕТОД ДЛЯ КОПІЮВАННЯ (Ctrl+C)
        // -----------------------------------------------------------------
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

        // -----------------------------------------------------------------
        // ЛОГІКА DRAG & DROP (ОСНОВНИЙ МЕТОД)
        // -----------------------------------------------------------------

        private void btnSelectFolder_Click(object sender, EventArgs e)
        {
            using (var fbd = new FolderBrowserDialog())
            {
                if (fbd.ShowDialog() == DialogResult.OK && !string.IsNullOrWhiteSpace(fbd.SelectedPath))
                {
                    txtTargetFolder.Text = fbd.SelectedPath;
                    _processor.SaveLastInputPath(fbd.SelectedPath);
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
                            Directory.Move(sourcePath, finalSourcePath);
                            operationMessage = "перейменовано та переміщено (Папка)";
                        }
                        else if (currentFileOperationMode == FileOperationMode.Move)
                        {
                            File.Move(sourcePath, finalSourcePath);
                            operationMessage = "перейменовано та переміщено";
                        }
                        else // FileOperationMode.Copy
                        {
                            if (isDirectory)
                                CopyDirectory(sourcePath, finalSourcePath); // Використовуємо локальний CopyDirectory
                            else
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
                        string newFileNameForContent = $"{organizationPrefix}_{subFolderName.Replace('.', '_').ToLowerInvariant()}{extension}";

                        string finalSubFolder = Path.Combine(targetRootFolder, subFolderName);
                        Directory.CreateDirectory(finalSubFolder);

                        string finalDestPathWithNewName = Path.Combine(finalSubFolder, newFileNameForContent);
                        string finalDestPath = _processor.GetUniqueFilePath(finalDestPathWithNewName);

                        File.Move(fileInTempPath, finalDestPath);
                        LogToLogListView($"     ➡️ Переміщено до: {Path.GetFileName(finalSubFolder)}/{Path.GetFileName(finalDestPath)}");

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
        }

        // -----------------------------------------------------------------
        // ДОПОМІЖНІ МЕТОДИ (КОПІЮВАННЯ ТА РОЗПАКУВАННЯ)
        // -----------------------------------------------------------------

        // Цей метод потрібен для копіювання папок при режимі "Copy"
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
                CopyDirectory(sourcePath, Path.Combine(destinationPath, Path.GetFileName(sourcePath)));
            }
            else
            {
                string destFileName = Path.Combine(destinationPath, Path.GetFileName(sourcePath));
                File.Copy(sourcePath, _processor.GetUniqueFilePath(destFileName), true);
            }
        }

        private void FlattenDirectories(string rootDirectory, string targetRoot)
        {
            // Перебираємо всі підпапки на поточному рівні
            foreach (string dir in Directory.GetDirectories(rootDirectory, "*", SearchOption.TopDirectoryOnly))
            {
                // Рекурсивний виклик для обробки вкладених папок
                FlattenDirectories(dir, targetRoot);

                // Після обробки вкладених папок, переміщуємо всі файли з поточної підпапки в кореневу TEMP
                foreach (string file in Directory.GetFiles(dir, "*", SearchOption.TopDirectoryOnly))
                {
                    string fileName = Path.GetFileName(file);
                    string destFileName = Path.Combine(targetRoot, fileName);

                    try
                    {
                        // *** ГОЛОВНЕ ВИПРАВЛЕННЯ: ЗАВЖДИ ОТРИМУЄМО УНІКАЛЬНИЙ ШЛЯХ ПЕРЕД КОПІЮВАННЯМ/ПЕРЕМІЩЕННЯМ ***
                        string uniqueDestPath = _processor.GetUniqueFilePath(destFileName);

                        // Переміщуємо, а не копіюємо (тому що це TEMP-папка, і нам більше не потрібен файл у підпапці)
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

            // Цикл працює доти, доки знаходяться та успішно розпаковуються архіви.
            do
            {
                archivesFound = false;
                iteration++;
                LogToLogListView($"      Ітерація {iteration}: Пошук архівів.");

                // Шукаємо всі .zip файли в directoryPath і всіх його підпапках (SearchOption.AllDirectories)
                var zipArchives = Directory.GetFiles(directoryPath, "*.zip", SearchOption.AllDirectories).ToList();

                if (!zipArchives.Any())
                {
                    LogToLogListView("      Архівів не знайдено. Завершення обробки.");
                    break;
                }

                foreach (var zipArchivePath in zipArchives)
                {
                    try
                    {
                        // Важливо: розпаковуємо вміст архіву в ТУ Ж САМУ ПАПКУ, де знаходиться архів.
                        // Це дозволить вмісту архівів (включаючи інші архіви) потрапити в ту ж структуру.
                        string extractToDir = Path.GetDirectoryName(zipArchivePath);
                        string zipFileName = Path.GetFileName(zipArchivePath);

                        LogToLogListView($"      - Розпакування: {zipFileName} (у {Path.GetFileName(extractToDir)})...");

                        // Використовуємо 'true' для перезапису існуючих файлів
                        ZipFile.ExtractToDirectory(zipArchivePath, extractToDir);

                        File.Delete(zipArchivePath);
                        LogToLogListView($"      - Архів успішно розпаковано та видалено.");
                        archivesFound = true;
                    }
                    catch (Exception ex)
                    {
                        LogToLogListView($"   ❌ Помилка розпакування {Path.GetFileName(zipArchivePath)}: {ex.Message}");
                    }
                }
            } while (archivesFound && iteration < 100); // Обмеження ітерацій для запобігання нескінченному циклу

            if (iteration >= 100)
            {
                LogToLogListView("❌ Увага: Досягнуто ліміту ітерацій розпакування архівів. Можливо, залишились вкладені архіви.");
            }
        }

        // Метод-заглушка
        private bool LogShouldContainTemplateMatch(ListView logView)
        {
            return false;
        }
    }
}