using System;
using System.IO;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.Linq;

namespace Proba
{
    public partial class Form1 : Form
    {
        // Припускаємо, що у вас є елементи: 
        // txtTargetFolder (TextBox)
        // lvFiles (ListView, для Drag & Drop)
        // lvLog (ListView, для логування)

        private readonly FileProcessor _processor;
        private readonly object _lock = new object();

        public Form1()
        {
            InitializeComponent();
            try
            {
                _processor = new FileProcessor();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Критична помилка ініціалізації: {ex.Message}. Перевірте config.json.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            // Налаштування DragDrop для lvFiles
            lvFiles.AllowDrop = true;
            lvFiles.DragEnter += lvFiles_DragEnter;
            lvFiles.DragDrop += lvFiles_DragDrop;

            // Налаштування lvLog 
            if (lvLog != null)
            {
                lvLog.View = View.Details;
                lvLog.Columns.Add("Час", 100);
                lvLog.Columns.Add("Повідомлення", 500);
            }

            LogMessage("Система ініціалізована. Готова до прийому архівів.");
        }

        private void LogMessage(string message)
        {
            // Безпечний виклик з різних потоків для оновлення логу
            if (lvLog != null && lvLog.InvokeRequired)
            {
                lvLog.Invoke(new Action(() => LogMessage(message)));
                return;
            }

            if (lvLog != null)
            {
                ListViewItem item = new ListViewItem(DateTime.Now.ToString("HH:mm:ss"));
                item.SubItems.Add(message);
                lvLog.Items.Insert(0, item);
            }
        }

        private void btnSelectFolder_Click(object sender, EventArgs e)
        {
            using (var fbd = new FolderBrowserDialog())
            {
                if (fbd.ShowDialog() == DialogResult.OK && !string.IsNullOrWhiteSpace(fbd.SelectedPath))
                {
                    txtTargetFolder.Text = fbd.SelectedPath;
                    LogMessage($"Цільова папка встановлена: {fbd.SelectedPath}");
                }
            }
        }

        // =================================================================
        // DRAG & DROP ЛОГІКА
        // =================================================================

        private void lvFiles_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effect = DragDropEffects.Copy;
                return;
            }
            e.Effect = DragDropEffects.None;
        }

        private async void lvFiles_DragDrop(object sender, DragEventArgs e)
        {
            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
            string targetFolder = txtTargetFolder.Text;

            if (string.IsNullOrWhiteSpace(targetFolder) || !Directory.Exists(targetFolder))
            {
                MessageBox.Show("Будь ласка, спочатку виберіть ЦІЛЬОВУ папку!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            foreach (string archivePath in files.Where(f => !File.GetAttributes(f).HasFlag(FileAttributes.Directory)))
            {
                if (!archivePath.ToLower().EndsWith(".zip") && !archivePath.ToLower().EndsWith(".rar"))
                {
                    LogMessage($"Попередження: Пропущено '{Path.GetFileName(archivePath)}' - не схоже на архів ZIP/RAR.");
                    continue;
                }

                LogMessage($"Початок обробки архіву: {Path.GetFileName(archivePath)}");

                await Task.Run(() =>
                {
                    // Блокування, щоб уникнути конфліктів ресурсів при одночасній обробці архівів
                    lock (_lock)
                    {
                        try
                        {
                            string resultMessage = _processor.ProcessIncomingFile(archivePath, targetFolder);
                            LogMessage(resultMessage);
                        }
                        catch (Exception ex)
                        {
                            LogMessage($"КРИТИЧНА ПОМИЛКА під час обробки: {ex.Message}");
                        }
                    }
                });
            }
        }
    }
}