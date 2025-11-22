using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Proba
{
    public partial class OrgSettingsForm : Form
    {
        private readonly FileProcessor _processor;
        private DataGridView dgvSettings;
        private Button btnSave;
        private Button btnCancel;

        public OrgSettingsForm(FileProcessor processor)
        {
            _processor = processor;
            SetupUI();
            LoadData();
        }

        private void SetupUI()
        {
            this.Text = "Налаштування Організацій";
            this.Size = new Size(600, 500);
            this.StartPosition = FormStartPosition.CenterParent;

            // 1. Таблиця (DataGridView)
            dgvSettings = new DataGridView();
            dgvSettings.Dock = DockStyle.Top;
            dgvSettings.Height = 400;
            dgvSettings.AllowUserToAddRows = false; // Забороняємо додавати рядки вручну
            dgvSettings.AllowUserToDeleteRows = false;
            dgvSettings.RowHeadersVisible = false; // Ховаємо бічну смугу
            dgvSettings.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSettings.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Додаємо колонки
            // Колонку з назвою робимо "Тільки для читання"
            var colName = new DataGridViewTextBoxColumn { HeaderText = "Організація", Name = "colName", ReadOnly = true };

            // Колонки з чекбоксами
            var colOpt1 = new DataGridViewCheckBoxColumn { HeaderText = "Опція 1", Name = "colOpt1" };
            var colOpt2 = new DataGridViewCheckBoxColumn { HeaderText = "Опція 2", Name = "colOpt2" };
            var colOpt3 = new DataGridViewCheckBoxColumn { HeaderText = "Опція 3", Name = "colOpt3" };

            dgvSettings.Columns.AddRange(colName, colOpt1, colOpt2, colOpt3);
            this.Controls.Add(dgvSettings);

            // 2. Кнопки
            btnSave = new Button { Text = "Зберегти", DialogResult = DialogResult.OK, Location = new Point(380, 415), Size = new Size(100, 35), BackColor = Color.LightGreen };
            btnSave.Click += BtnSave_Click;

            btnCancel = new Button { Text = "Скасувати", DialogResult = DialogResult.Cancel, Location = new Point(490, 415), Size = new Size(90, 35) };

            this.Controls.Add(btnSave);
            this.Controls.Add(btnCancel);
            this.AcceptButton = btnSave;
            this.CancelButton = btnCancel;
        }

        private void LoadData()
        {
            // 1. Отримуємо список організацій з правил (OrganizationRules.json)
            var orgNames = _processor.GetOrganizationNames();

            // 2. Отримуємо збережені налаштування (sorter_settings.json)
            var prefs = _processor.Settings.OrganizationPreferences;

            foreach (string orgName in orgNames)
            {
                bool opt1 = false, opt2 = false, opt3 = false;

                // Якщо для цієї організації вже є налаштування — беремо їх
                if (prefs.ContainsKey(orgName))
                {
                    opt1 = prefs[orgName].Option1;
                    opt2 = prefs[orgName].Option2;
                    opt3 = prefs[orgName].Option3;
                }

                // Додаємо рядок у таблицю
                dgvSettings.Rows.Add(orgName, opt1, opt2, opt3);
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            // Очищаємо старі налаштування в пам'яті, щоб перезаписати актуальними
            var prefs = _processor.Settings.OrganizationPreferences;

            // Проходимо по всіх рядках таблиці
            foreach (DataGridViewRow row in dgvSettings.Rows)
            {
                string orgName = row.Cells["colName"].Value.ToString();
                bool val1 = Convert.ToBoolean(row.Cells["colOpt1"].Value);
                bool val2 = Convert.ToBoolean(row.Cells["colOpt2"].Value);
                bool val3 = Convert.ToBoolean(row.Cells["colOpt3"].Value);

                // Створюємо об'єкт налаштувань
                if (!prefs.ContainsKey(orgName))
                {
                    prefs[orgName] = new OrgOptions();
                }

                prefs[orgName].Option1 = val1;
                prefs[orgName].Option2 = val2;
                prefs[orgName].Option3 = val3;
            }

            // Зберігаємо у файл
            _processor.SaveSettings();

            this.Close();
        }
    }
}