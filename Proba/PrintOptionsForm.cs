using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace YourProjectNamespace // Замініть на ваш реальний простір імен
{
    public partial class PrintOptionsForm : Form
    {
        // 🚀 Публічна властивість для повернення результатів
        public PrinterSettings SelectedSettings { get; private set; }

        public PrintOptionsForm()
        {
            InitializeComponent(); // Викликається для ініціалізації елементів форми

            // --- Налаштування за замовчуванням ---
            SelectedSettings = new PrinterSettings();

            // ✅ Встановлюємо двосторонній вертикальний друк за замовчуванням
            Duplex defaultDuplex = Duplex.Vertical;

            // Отримуємо системний принтер за замовчуванням
            string defaultPrinterName = SelectedSettings.PrinterName;

            // --- Створення елементів (як було в оригіналі, але тут вони створюються у формі) ---
            this.Text = "Налаштування друку";
            this.Size = new Size(400, 250);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // ComboBox для вибору принтера
            Label printerLabel = new Label() { Text = "Принтер:", Left = 20, Top = 20, Width = 80 };
            ComboBox printerComboBox = new ComboBox() { Left = 120, Top = 20, Width = 250, DropDownStyle = ComboBoxStyle.DropDownList };

            // GroupBox для вибору двостороннього друку
            GroupBox duplexGroup = new GroupBox() { Text = "Двосторонній друк", Left = 20, Top = 60, Width = 350, Height = 80 };

            RadioButton duplexNone = new RadioButton() { Text = "Односторонній", Left = 10, Top = 20, Width = 100, Checked = (defaultDuplex == Duplex.Simplex) };
            RadioButton duplexVertical = new RadioButton() { Text = "Двосторонній (вертикальний)", Left = 10, Top = 45, Width = 180, Checked = (defaultDuplex == Duplex.Vertical) };
            RadioButton duplexHorizontal = new RadioButton() { Text = "Двосторонній (горизонтальний)", Left = 200, Top = 20, Width = 180, Checked = (defaultDuplex == Duplex.Horizontal) };

            // Кнопки
            Button okButton = new Button() { Text = "Друк", Left = 140, Top = 160, Width = 80 };
            Button cancelButton = new Button() { Text = "Скасувати", Left = 230, Top = 160, Width = 80 };

            // Заповнюємо список принтерів та встановлюємо за замовчуванням
            int defaultIndex = -1;
            int i = 0;
            foreach (string printer in PrinterSettings.InstalledPrinters)
            {
                printerComboBox.Items.Add(printer);
                if (printer == defaultPrinterName)
                    defaultIndex = i;
                i++;
            }
            if (printerComboBox.Items.Count > 0)
                printerComboBox.SelectedIndex = (defaultIndex != -1) ? defaultIndex : 0;

            // --- Обробники подій та логіка збереження ---
            okButton.Click += (s, args) =>
            {
                // Зберігаємо вибрані налаштування перед закриттям
                SelectedSettings.PrinterName = printerComboBox.SelectedItem?.ToString();

                if (duplexVertical.Checked)
                    SelectedSettings.Duplex = Duplex.Vertical;
                else if (duplexHorizontal.Checked)
                    SelectedSettings.Duplex = Duplex.Horizontal;
                else
                    SelectedSettings.Duplex = Duplex.Simplex;

                this.DialogResult = DialogResult.OK;
            };
            cancelButton.Click += (s, args) => { this.DialogResult = DialogResult.Cancel; };

            // Додаємо елементи на форму
            duplexGroup.Controls.AddRange(new Control[] { duplexNone, duplexVertical, duplexHorizontal });
            this.Controls.AddRange(new Control[] {
                printerLabel, printerComboBox, duplexGroup, okButton, cancelButton
            });
        }
    }
}