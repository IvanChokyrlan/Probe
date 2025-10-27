using System;
using System.IO;
using System.Windows.Forms;
using System.Threading.Tasks;

namespace Proba
{
    public partial class Form1 : Form
    {
        private FileSystemWatcher _watcher;
        private readonly FileProcessor _processor;
        private readonly object _lock = new object(); // Для синхронізації доступу до процесора

        public Form1()
        {
            InitializeComponent();
            _processor = new FileProcessor();

            // Налаштування ListView для логу
            lvLog.View = View.Details;
            lvLog.Columns.Add("Час", 100);
            lvLog.Columns.Add("Повідомлення", 500);

            LogMessage("Система ініціалізована. Виберіть вхідну папку.");
        }

        private void LogMessage(string message)
        {
            if (lvLog.InvokeRequired)
            {
                lvLog.Invoke(new Action(() => LogMessage(message)));
                return;
            }

            ListViewItem item = new ListViewItem(DateTime.Now.ToString("HH:mm:ss"));
            item.SubItems.Add(message);
            lvLog.Items.Insert(0, item);
        }

        private void btnSelectInputFolder_Click(object sender, EventArgs e)
        {
            using (var fbd = new FolderBrowserDialog())
            {
                if (fbd.ShowDialog() == DialogResult.OK && !string.IsNullOrWhiteSpace(fbd.SelectedPath))
                {
                    txtInputFolder.Text = fbd.SelectedPath;
                    SetupWatcher(fbd.SelectedPath);
                    LogMessage($"Встановлено моніторинг папки: {fbd.SelectedPath}");
                }
            }
        }

        private void SetupWatcher(string path)
        {
            if (_watcher != null)
            {
                _watcher.EnableRaisingEvents = false;
                _watcher.Dispose();
            }

            if (!Directory.Exists(path)) return;

            _watcher = new FileSystemWatcher(path, "*.zip") // Моніторинг тільки архівів
            {
                NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite,
                EnableRaisingEvents = true
            };

            // Обробляємо лише подію створення файлу
            _watcher.Created += OnFileCreated;
            LogMessage("Спостерігач запущено.");
        }

        // Обробник, який запускає сортування у фоновому потоці
        private async void OnFileCreated(object sender, FileSystemEventArgs e)
        {
            string filePath = e.FullPath;
            // Короткий час очікування, щоб переконатися, що файл повністю записаний
            await Task.Delay(500);

            // Перевіряємо, чи файл існує і чи не зайнятий іншим процесом
            if (!File.Exists(filePath) || IsFileLocked(filePath))
            {
                await Task.Delay(500);
                if (IsFileLocked(filePath))
                {
                    LogMessage($"Пропуск: Файл {Path.GetFileName(filePath)} зайнятий іншим процесом.");
                    return;
                }
            }

            LogMessage($"Отримано новий файл: {Path.GetFileName(filePath)}");

            // Використовуємо lock, щоб уникнути одночасної обробки кількох телеграм
            lock (_lock)
            {
                // Запуск процесу обробки
                string resultMessage = _processor.ProcessIncomingFile(filePath);
                LogMessage(resultMessage);
            }
        }

        // Допоміжний метод для перевірки, чи файл зайнятий
        private bool IsFileLocked(string path)
        {
            try
            {
                using (FileStream stream = File.Open(path, FileMode.Open, FileAccess.Read, FileShare.None))
                {
                    stream.Close();
                }
            }
            catch (IOException)
            {
                return true; // Файл зайнятий
            }
            return false; // Файл вільний
        }

        protected override void OnClosed(EventArgs e)
        {
            _watcher?.Dispose();
            base.OnClosed(e);
        }
    }
}