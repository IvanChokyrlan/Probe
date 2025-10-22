using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Proba
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }



        private async void Form1_DragDrop(object sender, DragEventArgs e)
        {
            string[] files = (String[])e.Data.GetData(DataFormats.FileDrop);


            foreach (string filePath in files)
            {

                lstArchives.Items.Add($"📥 Додано: {Path.GetFileName(filePath)}");
                await Task.Run(() => ProcessArchive(filePath));


            }


        }

        private void Form1_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effect = DragDropEffects.Copy;
            }
            else
            {
                e.Effect = DragDropEffects.None;
            }
        }

        private void archiveWatcher_Created(object sender, System.IO.FileSystemEventArgs e)
        {
            this.Invoke((MethodInvoker)delegate
            {
                string newFilePath = e.FullPath;
                MessageBox.Show($"Новий архів в папці: {newFilePath}");
            });
        }

        private void ProcessArchive(string archivePath)
        {
            string tempDirectory = Path.Combine(Path.GetTempPath(), Path.GetFileNameWithoutExtension(archivePath) + "_temp");
            string targetDocFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TargetDocs");
            string targetNestedFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TargetNested");


            Directory.CreateDirectory(tempDirectory);
            Directory.CreateDirectory(targetDocFolder);


            try
            {
                // 1. Створення тимчасової папки та розпакування головного архіву
                Directory.CreateDirectory(tempDirectory);
                ZipFile.ExtractToDirectory(archivePath, tempDirectory);

                // 2. Пошук першого DOC-файлу та вкладеного архіву
                var allFiles = Directory.GetFiles(tempDirectory, "*", SearchOption.AllDirectories);
                string primaryDocPath = allFiles.FirstOrDefault(f => f.EndsWith(".doc", StringComparison.OrdinalIgnoreCase));
                string nestedArchivePath = allFiles.FirstOrDefault(f => f.EndsWith(".zip", StringComparison.OrdinalIgnoreCase) && f != archivePath);

                if (primaryDocPath != null)
                {
                    // 3.1. Копіювання та перейменування основного DOC-файлу
                    string newPrimaryName = $"Primary_{Path.GetFileNameWithoutExtension(archivePath)}_{DateTime.Now.Ticks}.doc";
                    string targetPrimaryPath = Path.Combine(targetDocFolder, newPrimaryName);

                    File.Copy(primaryDocPath, targetPrimaryPath, true);
                    UpdateStatus(archivePath, $"Primary DOC скопійовано: {newPrimaryName}");
                }
                else
                {
                    UpdateStatus(archivePath, "⚠️ Основний DOC не знайдено!");
                }

                if (nestedArchivePath != null)
                {
                    // 3.2. Розпакування вкладеного архіву
                    string nestedTempDir = Path.Combine(tempDirectory, "nested_temp");
                    Directory.CreateDirectory(nestedTempDir);
                    ZipFile.ExtractToDirectory(nestedArchivePath, nestedTempDir);

                    // 3.3. Пошук DOC-файлу у вкладеному архіві
                    string nestedDocPath = Directory.GetFiles(nestedTempDir, "*.doc", SearchOption.AllDirectories)
                                                    .FirstOrDefault();

                    if (nestedDocPath != null)
                    {
                        // 3.4. Копіювання та перейменування вкладеного DOC-файлу
                        string newNestedName = $"Nested_{Path.GetFileNameWithoutExtension(archivePath)}_{DateTime.Now.Ticks}.doc";
                        string targetNestedPath = Path.Combine(targetNestedFolder, newNestedName);

                        File.Copy(nestedDocPath, targetNestedPath, true);
                        UpdateStatus(archivePath, $"Nested DOC скопійовано: {newNestedName}");
                    }
                    else
                    {
                        UpdateStatus(archivePath, "⚠️ DOC у вкладеному архіві не знайдено!");
                    }

                    // Очищення тимчасової папки вкладеного архіву
                    Directory.Delete(nestedTempDir, true);
                }
                else
                {
                    UpdateStatus(archivePath, "⚠️ Вкладений ZIP-архів не знайдено!");
                }

                // 3. Оновлення статусу в ListBox (потрібен Invoke)
                UpdateStatus(archivePath, "✅ Обробка завершена.");
            }
            catch (Exception ex)
            {
                UpdateStatus(archivePath, $"❌ Помилка: {ex.Message}");
            }
            finally
            {
                // 4. Очищення тимчасової папки
                if (Directory.Exists(tempDirectory))
                {
                    Directory.Delete(tempDirectory, true);
                }
            }


        }
        private void UpdateStatus(string originalPath, string status)
        {
            // Для оновлення елементів UI з фонового потоку використовуємо Invoke
            this.Invoke((MethodInvoker)delegate
            {
                // Знаходимо рядок з цим файлом
                for (int i = 0; i < lstArchives.Items.Count; i++)
                {
                    if (lstArchives.Items[i].ToString().Contains(Path.GetFileName(originalPath)))
                    {
                        lstArchives.Items[i] = $"{status} ({Path.GetFileName(originalPath)})";
                        break;
                    }
                }
            });
        }










    }
}
