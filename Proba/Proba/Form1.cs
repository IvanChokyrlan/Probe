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

        private void ProcessArchive(string originalArchivePath)
        {
            // --- Визначення папок ---
            // Тимчасова папка, куди ми КОПІЮЄМО оригінал
            string tempSource = Path.Combine(Path.GetTempPath(), Path.GetFileNameWithoutExtension(originalArchivePath) + "_source");

            // Тимчасова папка, куди ми РОЗПАКОВУЄМО
            string tempExtract = Path.Combine(Path.GetTempPath(), Path.GetFileNameWithoutExtension(originalArchivePath) + "_extract");

            string targetDocFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TargetDocs");
            string targetNestedFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TargetNestedDocs");

            string copiedArchivePath = string.Empty; // Шлях до копії архіву

            try
            {
                // 1. Створення папок
                Directory.CreateDirectory(targetDocFolder);
                Directory.CreateDirectory(targetNestedFolder);
                Directory.CreateDirectory(tempSource);
                Directory.CreateDirectory(tempExtract);

                // 2. КОПІЮВАННЯ оригінального файлу до тимчасової папки
                copiedArchivePath = Path.Combine(tempSource, Path.GetFileName(originalArchivePath));
                File.Copy(originalArchivePath, copiedArchivePath, true); // True = перезаписати, якщо існує
                UpdateStatus(originalArchivePath, $"🔄 Копіювання до тимчасової папки...");


                // 3. Розпакування копії архіву
                ZipFile.ExtractToDirectory(copiedArchivePath, tempExtract);

                // ... (Далі йде ваша існуюча логіка обробки: пошук DOC-файлів 
                // у tempExtract, розпакування вкладеного архіву, копіювання до цільових папок) ...

                // Тут використовуйте tempExtract замість tempDirectory
                var allFiles = Directory.GetFiles(tempExtract, "*", SearchOption.AllDirectories);
                string primaryDocPath = allFiles.FirstOrDefault(f => f.EndsWith(".doc", StringComparison.OrdinalIgnoreCase));
                // ... і так далі, використовуючи tempExtract як робочу папку ...

                // 4. Оновлення статусу
                UpdateStatus(originalArchivePath, "✅ Обробка завершена. Оригінал збережено.");
            }
            catch (Exception ex)
            {
                UpdateStatus(originalArchivePath, $"❌ Помилка обробки: {ex.Message}");
            }
            finally
            {
                // 5. Очищення: видаляємо лише тимчасові папки з КОПІЄЮ та РОЗПАКОВАНИМИ файлами
                if (Directory.Exists(tempSource))
                {
                    Directory.Delete(tempSource, true);
                }
                if (Directory.Exists(tempExtract))
                {
                    Directory.Delete(tempExtract, true);
                }
                // Оригінальний файл залишається на місці!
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
