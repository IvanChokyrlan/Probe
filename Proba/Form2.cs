using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;
using System.Collections.Generic;

namespace Proba
{
    public partial class SelectFolderForm : Form
    {
        // Нам більше не потрібен _targetRootPath, але потрібен FileProcessor для правил
        private readonly FileProcessor _processor;
        public string SelectedSubfolderName { get; private set; } = string.Empty;

        // Константи для розрахунку розмірів
        private const int MAX_HEIGHT = 700;
        private const int ITEM_HEIGHT = 22;

        // Змінюємо конструктор, щоб приймати FileProcessor
        public SelectFolderForm(FileProcessor processor)
        {
            InitializeComponent();
            _processor = processor ?? throw new ArgumentNullException(nameof(processor));
            this.Text = "Вибір цільової підпапки";

            LoadSubfolderRules();
            SetupDynamicLayout();
        }

        // -----------------------------------------------------------------
        // ДИНАМІЧНЕ НАЛАШТУВАННЯ РОЗМІРУ ТА ЛЕЙАУТУ
        // -----------------------------------------------------------------
        private void SetupDynamicLayout()
        {
            // (Логіка динамічного розміру залишається, але використовує ListBox)
            int itemCount = lbExistingFolders.Items.Count;
            int desiredListBoxHeight = itemCount * ITEM_HEIGHT;

            if (itemCount > 15)
            {
                desiredListBoxHeight = 15 * ITEM_HEIGHT;
            }

            lbExistingFolders.Height = desiredListBoxHeight + 10;

            int newHeight = lbExistingFolders.Bottom + btnConfirm.Height + 55;

            if (newHeight > MAX_HEIGHT)
            {
                newHeight = MAX_HEIGHT;
            }

            this.ClientSize = new Size(this.ClientSize.Width, newHeight);

            // Репозиціонування кнопок (вирівнювання по низу)
            btnConfirm.Location = new Point(this.ClientSize.Width - btnCancel.Width - btnConfirm.Width - 25, this.ClientSize.Height - btnConfirm.Height - 15);
            btnCancel.Location = new Point(this.ClientSize.Width - btnCancel.Width - 15, this.ClientSize.Height - btnCancel.Height - 15);

            // Встановлення ширини ListBox
            lbExistingFolders.Width = this.ClientSize.Width - 30;
        }

        // -----------------------------------------------------------------
        // МЕТОДИ ДЛЯ ЗАВАНТАЖЕННЯ СПИСКУ (З ПРАВИЛ)
        // -----------------------------------------------------------------

        private void LoadSubfolderRules()
        {
            lbExistingFolders.Items.Clear();
            List<string> folderNames = new List<string>();

            try
            {
                // Отримуємо назви папок з правил сортування (SubFolderRules.json)
                var rules = _processor.GetSubFolderRules();
                if (rules != null)
                {
                    folderNames.AddRange(rules.Select(r => r.FolderName));
                }

                // Додаємо папку "Інше" (якщо її немає в правилах)
                if (!folderNames.Contains(FileProcessor.OTHER_FOLDER, StringComparer.OrdinalIgnoreCase))
                {
                    folderNames.Insert(0, FileProcessor.OTHER_FOLDER);
                }

                // Сортуємо список для зручності
                folderNames = folderNames.OrderBy(n => n, StringComparer.OrdinalIgnoreCase).ToList();

                // Додаємо до ListBox
                lbExistingFolders.Items.AddRange(folderNames.Cast<object>().ToArray());

                // Встановлюємо перший елемент за замовчуванням
                if (lbExistingFolders.Items.Count > 0)
                {
                    lbExistingFolders.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка завантаження правил сортування: {ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                // Залишаємо принаймні опцію 'Інше'
                if (!lbExistingFolders.Items.Contains(FileProcessor.OTHER_FOLDER))
                {
                    lbExistingFolders.Items.Add(FileProcessor.OTHER_FOLDER);
                    lbExistingFolders.SelectedIndex = 0;
                }
            }
        }

        // -----------------------------------------------------------------
        // ОБРОБКА ПОДІЙ (Залишається без змін)
        // -----------------------------------------------------------------

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (lbExistingFolders.SelectedItem == null)
            {
                MessageBox.Show("Будь ласка, виберіть папку зі списку.", "Попередження", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SelectedSubfolderName = lbExistingFolders.SelectedItem.ToString();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void lbExistingFolders_DoubleClick(object sender, EventArgs e)
        {
            if (lbExistingFolders.SelectedItem != null)
            {
                btnConfirm_Click(sender, e);
            }
        }
    }
}