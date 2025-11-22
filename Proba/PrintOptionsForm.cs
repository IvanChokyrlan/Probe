using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using Proba; // 🚀 ВАЖЛИВО: Додано using Proba, щоб бачити UserSettings

namespace YourProjectNamespace
{
    public partial class PrintOptionsForm : Form
    {
        public PrinterSettings SelectedSettings { get; private set; }
        public bool FirstPageOnly { get; private set; }

        // Елементи керування
        private ComboBox printerComboBox;
        private RadioButton duplexNone;
        private RadioButton duplexVertical;
        private RadioButton duplexHorizontal;
        private CheckBox chkFirstPageOnly;

        private UserSettings _settings; // Поле для налаштувань

        // --- ОНОВЛЕНИЙ КОНСТРУКТОР ---
        public PrintOptionsForm(UserSettings settings)
        {
            _settings = settings;
            SelectedSettings = new PrinterSettings();

            // --- Завантажуємо збережені налаштування ---
            Duplex defaultDuplex = _settings.DefaultDuplex;
            string defaultPrinterName = _settings.DefaultPrinterName;
            bool defaultFirstPage = _settings.DefaultFirstPageOnly;
            // -----------------------------------------

            InitializeComponent();

            // --- Ручна побудова інтерфейсу (як у вашому коді) ---
            this.Text = "Налаштування друку";
            this.Size = new Size(400, 290);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            Label printerLabel = new Label() { Text = "Принтер:", Left = 20, Top = 20, Width = 80 };
            printerComboBox = new ComboBox() { Left = 120, Top = 20, Width = 250, DropDownStyle = ComboBoxStyle.DropDownList };

            GroupBox duplexGroup = new GroupBox() { Text = "Двосторонній друк", Left = 20, Top = 60, Width = 350, Height = 80 };

            duplexNone = new RadioButton() { Text = "Односторонній", Left = 10, Top = 20, Width = 100, Checked = (defaultDuplex == Duplex.Simplex) };
            duplexVertical = new RadioButton() { Text = "Двосторонній (вертикальний)", Left = 10, Top = 45, Width = 180, Checked = (defaultDuplex == Duplex.Vertical) };
            duplexHorizontal = new RadioButton() { Text = "Двосторонній (горизонтальний)", Left = 200, Top = 20, Width = 180, Checked = (defaultDuplex == Duplex.Horizontal) };

            chkFirstPageOnly = new CheckBox()
            {
                Text = "Друк тільки першої сторінки (ігнорувати ліміти)",
                Left = 20,
                Top = 155,
                Width = 350,
                AutoSize = true,
                Checked = defaultFirstPage // Використовуємо збережене
            };

            Button okButton = new Button() { Text = "Друк", Left = 140, Top = 195, Width = 80, DialogResult = DialogResult.OK };
            Button cancelButton = new Button() { Text = "Скасувати", Left = 230, Top = 195, Width = 80, DialogResult = DialogResult.Cancel };

            // Завантаження принтерів
            int defaultIndex = -1;
            int i = 0;
            foreach (string printer in PrinterSettings.InstalledPrinters)
            {
                printerComboBox.Items.Add(printer);
                // Використовуємо збережений принтер
                if (printer == defaultPrinterName)
                    defaultIndex = i;
                i++;
            }

            if (printerComboBox.Items.Count > 0)
                printerComboBox.SelectedIndex = (defaultIndex != -1) ? defaultIndex : 0;

            okButton.Click += (s, args) =>
            {
                SelectedSettings.PrinterName = printerComboBox.SelectedItem?.ToString();
                FirstPageOnly = chkFirstPageOnly.Checked;

                if (duplexVertical.Checked)
                    SelectedSettings.Duplex = Duplex.Vertical;
                else if (duplexHorizontal.Checked)
                    SelectedSettings.Duplex = Duplex.Horizontal;
                else
                    SelectedSettings.Duplex = Duplex.Simplex;

                // --- ОНОВЛЮЄМО ОБ'ЄКТ НАЛАШТУВАНЬ ---
                _settings.DefaultPrinterName = SelectedSettings.PrinterName;
                _settings.DefaultDuplex = SelectedSettings.Duplex;
                _settings.DefaultFirstPageOnly = FirstPageOnly;
            };

            duplexGroup.Controls.AddRange(new Control[] { duplexNone, duplexVertical, duplexHorizontal });
            this.Controls.AddRange(new Control[] { printerLabel, printerComboBox, duplexGroup, chkFirstPageOnly, okButton, cancelButton });

            this.AcceptButton = okButton;
            this.CancelButton = cancelButton;
        }
    }
}