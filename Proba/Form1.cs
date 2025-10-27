using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proba
{
    public partial class Form1 : Form
    {
        // Припускаємо, що FileProcessor ініціалізовано.
        private readonly FileProcessor _processor = new FileProcessor();
        // Припускаємо, що txtTargetFolder існує на формі.


        public Form1()
        {
            InitializeComponent();

            // Налаштування ListView
            lvFiles.View = View.Details;
            if (lvFiles.Columns.Count == 0)
            {
                lvFiles.Columns.Add("Об'єкт", 250);
            }
            if (lvFiles.Columns.Count > 0)
            {
                lvFiles.Columns[0].Width = 250;
            }

            // Налаштування Drag & Drop
            lvFiles.AllowDrop = true;
            lvFiles.DragEnter += lvFiles_DragEnter;
            lvFiles.DragDrop += lvFiles_DragDrop;
        }

        // -----------------------------------------------------------------
        // ЛОГІКА ВИБОРУ ШЛЯХУ (btnSelectFolder_Click)
        // -----------------------------------------------------------------

        private void btnSelectFolder_Click(object sender, EventArgs e)
        {
            using (var fbd = new FolderBrowserDialog())
            {
                if (fbd.ShowDialog() == DialogResult.OK && !string.IsNullOrWhiteSpace(fbd.SelectedPath))
                {
                    // Якщо у вас помилка, переконайтеся, що 'txtTargetFolder' доступний (оголошений у Form1.Designer.cs)
                    txtTargetFolder.Text = fbd.SelectedPath;
                }
            }
        }

        // -----------------------------------------------------------------
        // DRAG & DROP ЛОГІКА (lvFiles_DragDrop)
        // -----------------------------------------------------------------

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

            // Перевірка цільової папки
            if (string.IsNullOrWhiteSpace(targetRootFolder) || !Directory.Exists(targetRootFolder))
            {
                MessageBox.Show("Будь ласка, спочатку виберіть ЦІЛЬОВУ папку!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            lvFiles.Items.Clear();

            foreach (string sourcePath in filesAndFolders)
            {
                string objectName = Path.GetFileName(sourcePath);
                string tempExtractionPath = null;

                try
                {
                    // =========================================================================
                    // ЕТАП 1: АНАЛІЗ ТА ВИЗНАЧЕННЯ ОРГАНІЗАЦІЇ
                    // =========================================================================

                    tempExtractionPath = Path.Combine(Path.GetTempPath(), "TeleSort_" + Guid.NewGuid().ToString("N"));
                    Directory.CreateDirectory(tempExtractionPath);

                    await Task.Run(() =>
                    {
                        // Припущення, що CopyFilesFlattened та HandleArchivesInTemp існують
                        CopyFilesFlattened(sourcePath, tempExtractionPath);
                        HandleArchivesInTemp(tempExtractionPath);
                    });

                    // Визначаємо Організацію (для обох операцій)
                    OrganizationRule matchedOrg = _processor.GetOrganizationByContent(tempExtractionPath);
                    string organizationPrefix = matchedOrg?.Name ?? "Невідома_Організація";

                    // =========================================================================
                    // ДІЯ А: ПЕРЕЙМЕНУВАННЯ ТА ПЕРЕМІЩЕННЯ ОРИГІНАЛЬНОГО sourcePath В КОРІНЬ
                    // =========================================================================

                    string originalExtension = Path.GetExtension(objectName);
                    string newSourceName = $"{organizationPrefix}{originalExtension}";

                    string finalDestSourcePathWithNewName = Path.Combine(targetRootFolder, newSourceName);
                    string finalSourcePath = _processor.GetUniqueFilePath(finalDestSourcePathWithNewName);
                    string finalSourceName = Path.GetFileName(finalSourcePath);

                    // ПЕРЕМІЩЕННЯ + ПЕРЕЙМЕНУВАННЯ ОРИГІНАЛУ
                    FileAttributes attributes = File.GetAttributes(sourcePath);

                    if (attributes.HasFlag(FileAttributes.Directory))
                    {
                        Directory.Move(sourcePath, finalSourcePath);
                    }
                    else
                    {
                        File.Move(sourcePath, finalSourcePath);
                    }

                    // =========================================================================
                    // ДІЯ Б: СОРТУВАННЯ ТА ПЕРЕМІЩЕННЯ ФАЙЛІВ З TEMP В ПІДПАПКИ ТИПІВ
                    // =========================================================================

                    var allFilesToProcess = Directory.GetFiles(tempExtractionPath, "*", SearchOption.TopDirectoryOnly);
                    List<string> movedFileNames = new List<string>();

                    foreach (string fileInTempPath in allFilesToProcess)
                    {
                        string tempFileName = Path.GetFileName(fileInTempPath);
                        string content = _processor.GetFileTextContent(fileInTempPath);

                        // Визначення Типу Документа (SubFolder)
                        string subFolderName = "Інше";
                        SubFolderRule matchedSubRule = _processor.GetSubFolderByContent(content); // Використовує систему балів

                        if (matchedSubRule != null)
                        {
                            subFolderName = matchedSubRule.FolderName;
                        }

                        // 💡 НОВА ЛОГІКА: ВИВЕДЕННЯ ТЕКСТУ ДЛЯ НЕРОЗПІЗНАНИХ ФАЙЛІВ
                        //if (subFolderName == "Інше")
                        //{
                        //    // Виводимо текст через UI-потік
                        //    lvFiles.Invoke(new Action(() =>
                        //    {
                        //        string displayedContent = content.Length > 2000
                        //          ? content.Substring(0, 2000) + "..."
                        //          : content;

                        //        MessageBox.Show(
                        //          $"Файл: {tempFileName}\n" +
                        //          $"Організація: {organizationPrefix}\n" +
                        //          "Не вдалося визначити тип документа (папка 'Інше').\n\n" +
                        //          $"--- Витягнутий текст для аналізу ---\n\n{displayedContent}",
                        //          "⚠️ Нерозпізнаний тип документа",
                        //          MessageBoxButtons.OK,
                        //          MessageBoxIcon.Warning
                        //        );
                        //    }));
                        //}

                        // Формування імені: Організація_ТипФайлу + Розширення
                        string extension = Path.GetExtension(tempFileName);
                        string newFileName = $"{organizationPrefix}_{subFolderName}{extension}";

                        // 4. Створення фінальної підпапки: [targetRootFolder] \ [Тип_Документа]
                        string finalSubFolder = Path.Combine(targetRootFolder, subFolderName);
                        Directory.CreateDirectory(finalSubFolder);

                        string finalDestPathWithNewName = Path.Combine(finalSubFolder, newFileName);

                        // 5. Отримуємо унікальний шлях
                        string finalDestPath = _processor.GetUniqueFilePath(finalDestPathWithNewName);

                        // 6. Переміщення + Перейменування (з TEMP до фінальної папки типу)
                        File.Move(fileInTempPath, finalDestPath);

                        movedFileNames.Add(Path.GetFileName(finalDestPath));
                    }

                    // Відображення успіху
                    lvFiles.Invoke(new Action(() =>
                    {
                        string summary = movedFileNames.Any() ?
                          $"{movedFileNames.Count} файлів сортовано по типах" : "0 файлів сортовано";
                        lvFiles.Items.Add(new ListViewItem($"✅ Обробка {objectName} завершена. Оригінал: {finalSourceName}. Вміст: {summary}."));
                    }));
                }
                catch (Exception ex)
                {
                    lvFiles.Invoke(new Action(() =>
                    {
                        lvFiles.Items.Add(new ListViewItem($"❌ Помилка обробки {objectName}: {ex.Message}"));
                    }));
                }
                finally
                {
                    // ОЧИЩЕННЯ
                    if (!string.IsNullOrEmpty(tempExtractionPath) && Directory.Exists(tempExtractionPath))
                    {
                        try { Directory.Delete(tempExtractionPath, true); } catch { }
                    }
                }
            }
        }
        // -----------------------------------------------------------------
        // ДОПОМІЖНІ МЕТОДИ (ПЛОСКА СТРУКТУРА)
        // -----------------------------------------------------------------

        /// <summary>
        /// Рекурсивно копіює всі файли з джерела (файл або папка) до цільової папки.
        /// </summary>
        private void CopyFilesFlattened(string sourcePath, string destinationPath)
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
                // Копіюємо файли з поточної папки
                foreach (string file in Directory.GetFiles(sourcePath, "*", SearchOption.TopDirectoryOnly))
                {
                    string destFileName = Path.Combine(destinationPath, Path.GetFileName(file));
                    File.Copy(file, _processor.GetUniqueFilePath(destFileName), true); // Використовуємо _processor
                }

                // Рекурсивно обробляємо вкладені папки
                foreach (string dir in Directory.GetDirectories(sourcePath, "*", SearchOption.TopDirectoryOnly))
                {
                    CopyFilesFlattened(dir, destinationPath);
                }
            }
            else
            {
                // Це ФАЙЛ
                string destFileName = Path.Combine(destinationPath, Path.GetFileName(sourcePath));
                File.Copy(sourcePath, _processor.GetUniqueFilePath(destFileName), true); // Використовуємо _processor
            }
        }

        /// <summary>
        /// Знаходить та розпаковує всі ZIP-архіви у корені тимчасової папки, а потім видаляє їх.
        /// </summary>
        private void HandleArchivesInTemp(string directoryPath)
        {
            while (true)
            {
                var zipArchives = Directory.GetFiles(directoryPath, "*.zip", SearchOption.TopDirectoryOnly).ToList();

                if (!zipArchives.Any())
                    break;

                bool extractedSomething = false;

                foreach (var zipArchivePath in zipArchives.Take(10))
                {
                    try
                    {
                        string extractToDir = Path.GetDirectoryName(zipArchivePath);
                        // Використовується System.IO.Compression.ZipFile.ExtractToDirectory
                        System.IO.Compression.ZipFile.ExtractToDirectory(zipArchivePath, extractToDir);
                        File.Delete(zipArchivePath);
                        extractedSomething = true;
                    }
                    catch (Exception)
                    {
                        // Обробка помилок розпакування
                    }
                }

                if (!extractedSomething)
                    break;
            }
        }
    }
}