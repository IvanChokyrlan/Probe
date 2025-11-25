using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace Proba
{
    public partial class RulesEditorForm : Form
    {
        // Placeholder
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern Int32 SendMessage(IntPtr hWnd, int msg, int wParam, [MarshalAs(UnmanagedType.LPWStr)] string lParam);
        private const int EM_SETCUEBANNER = 0x1501;

        private readonly FileProcessor _processor;
        private List<SubFolderRule> _tempFolderRules;
        private List<OrganizationRule> _tempOrgRules;

        public RulesEditorForm(FileProcessor processor)
        {
            InitializeComponent();
            _processor = processor;

            _tempFolderRules = _processor.GetSubFolderRulesCopy();
            _tempOrgRules = _processor.GetOrganizationRulesCopy();

            // Placeholder текст
            SendMessage(txtFolderKeyInput.Handle, EM_SETCUEBANNER, 0, "Введіть слово...");
            SendMessage(txtOrgKeyInput.Handle, EM_SETCUEBANNER, 0, "Введіть слово...");

            // --- ПРИВ'ЯЗКА ПОДІЙ (щоб не писати це в Designer) ---

            // 1. Вкладка ПАПКИ
            lbFolders.SelectedIndexChanged += (s, e) => LoadSelectedFolder();
            btnFolderAdd.Click += (s, e) => AddFolder();
            btnFolderDelete.Click += (s, e) => DeleteFolder();
            btnFolderUp.Click += (s, e) => MoveFolder(true);
            btnFolderDown.Click += (s, e) => MoveFolder(false);
            txtFolderName.TextChanged += (s, e) => UpdateFolderName();

            lbFolderKeywords.SelectedIndexChanged += (s, e) => SelectFolderKeyword();
            btnFolderKeyAdd.Click += (s, e) => AddFolderKey();
            btnFolderKeyEdit.Click += (s, e) => EditFolderKey();
            btnFolderKeyDelete.Click += (s, e) => DeleteFolderKey();
            btnFolderKeyUp.Click += (s, e) => MoveFolderKey(true);
            btnFolderKeyDown.Click += (s, e) => MoveFolderKey(false);
            txtFolderKeyInput.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { AddFolderKey(); e.SuppressKeyPress = true; } };

            // 2. Вкладка ОРГАНІЗАЦІЇ
            lbOrgs.SelectedIndexChanged += (s, e) => LoadSelectedOrg();
            btnOrgAdd.Click += (s, e) => AddOrg();
            btnOrgDelete.Click += (s, e) => DeleteOrg();
            btnOrgUp.Click += (s, e) => MoveOrg(true);
            btnOrgDown.Click += (s, e) => MoveOrg(false);
            txtOrgName.TextChanged += (s, e) => UpdateOrgName();

            lbOrgKeywords.SelectedIndexChanged += (s, e) => SelectOrgKeyword();
            btnOrgKeyAdd.Click += (s, e) => AddOrgKey();
            btnOrgKeyEdit.Click += (s, e) => EditOrgKey();
            btnOrgKeyDelete.Click += (s, e) => DeleteOrgKey();
            btnOrgKeyUp.Click += (s, e) => MoveOrgKey(true);
            btnOrgKeyDown.Click += (s, e) => MoveOrgKey(false);
            txtOrgKeyInput.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { AddOrgKey(); e.SuppressKeyPress = true; } };

            // Початкове завантаження
            RefreshFolderList();
            RefreshOrgList();
        }

        // ============================
        // ЛОГІКА ПАПОК (Folders)
        // ============================
        private void RefreshFolderList()
        {
            int sel = lbFolders.SelectedIndex;
            lbFolders.Items.Clear();
            foreach (var r in _tempFolderRules) lbFolders.Items.Add(r.FolderName);
            if (sel >= 0 && sel < lbFolders.Items.Count) lbFolders.SelectedIndex = sel;
        }

        private void LoadSelectedFolder()
        {
            int idx = lbFolders.SelectedIndex;
            lbFolderKeywords.Items.Clear();
            txtFolderKeyInput.Clear();
            if (idx < 0) { txtFolderName.Enabled = false; txtFolderName.Clear(); return; }

            txtFolderName.Enabled = true;
            var rule = _tempFolderRules[idx];
            txtFolderName.Text = rule.FolderName;
            if (rule.ContentKeywords != null) foreach (var k in rule.ContentKeywords) lbFolderKeywords.Items.Add(k);
        }

        private void AddFolder()
        {
            _tempFolderRules.Add(new SubFolderRule { FolderName = "Нова Папка", ContentKeywords = new List<string>() });
            RefreshFolderList();
            lbFolders.SelectedIndex = lbFolders.Items.Count - 1;
        }

        private void DeleteFolder()
        {
            int idx = lbFolders.SelectedIndex;
            if (idx >= 0 && MessageBox.Show("Видалити папку?", "Увага", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                _tempFolderRules.RemoveAt(idx);
                RefreshFolderList();
            }
        }

        private void MoveFolder(bool up)
        {
            int idx = lbFolders.SelectedIndex;
            if (idx < 0) return;
            int newIdx = up ? idx - 1 : idx + 1;
            if (newIdx < 0 || newIdx >= _tempFolderRules.Count) return;

            var temp = _tempFolderRules[idx];
            _tempFolderRules[idx] = _tempFolderRules[newIdx];
            _tempFolderRules[newIdx] = temp;
            RefreshFolderList();
            lbFolders.SelectedIndex = newIdx;
        }

        private void UpdateFolderName()
        {
            int idx = lbFolders.SelectedIndex;
            if (idx >= 0) _tempFolderRules[idx].FolderName = txtFolderName.Text;
        }

        private void SelectFolderKeyword()
        {
            if (lbFolderKeywords.SelectedItem != null) txtFolderKeyInput.Text = lbFolderKeywords.SelectedItem.ToString();
        }

        private void AddFolderKey()
        {
            int idx = lbFolders.SelectedIndex;
            string val = txtFolderKeyInput.Text.Trim();
            if (idx < 0 || string.IsNullOrEmpty(val)) return;

            if (_tempFolderRules[idx].ContentKeywords == null) _tempFolderRules[idx].ContentKeywords = new List<string>();
            _tempFolderRules[idx].ContentKeywords.Add(val);
            lbFolderKeywords.Items.Add(val);
            txtFolderKeyInput.Clear();
        }

        private void EditFolderKey()
        {
            int fIdx = lbFolders.SelectedIndex;
            int kIdx = lbFolderKeywords.SelectedIndex;
            string val = txtFolderKeyInput.Text.Trim();
            if (fIdx < 0 || kIdx < 0 || string.IsNullOrEmpty(val)) return;

            _tempFolderRules[fIdx].ContentKeywords[kIdx] = val;
            lbFolderKeywords.Items[kIdx] = val;
        }

        private void DeleteFolderKey()
        {
            int fIdx = lbFolders.SelectedIndex;
            int kIdx = lbFolderKeywords.SelectedIndex;
            if (fIdx >= 0 && kIdx >= 0)
            {
                _tempFolderRules[fIdx].ContentKeywords.RemoveAt(kIdx);
                lbFolderKeywords.Items.RemoveAt(kIdx);
            }
        }

        private void MoveFolderKey(bool up)
        {
            int fIdx = lbFolders.SelectedIndex;
            int kIdx = lbFolderKeywords.SelectedIndex;
            if (fIdx < 0 || kIdx < 0) return;

            var list = _tempFolderRules[fIdx].ContentKeywords;
            int newKIdx = up ? kIdx - 1 : kIdx + 1;
            if (newKIdx < 0 || newKIdx >= list.Count) return;

            string temp = list[kIdx];
            list[kIdx] = list[newKIdx];
            list[newKIdx] = temp;

            // Оновлюємо UI
            lbFolderKeywords.Items[kIdx] = list[kIdx];
            lbFolderKeywords.Items[newKIdx] = list[newKIdx];
            lbFolderKeywords.SelectedIndex = newKIdx;
        }

        // ============================
        // ЛОГІКА ОРГАНІЗАЦІЙ (Orgs) - Аналогічно
        // ============================
        private void RefreshOrgList()
        {
            int sel = lbOrgs.SelectedIndex;
            lbOrgs.Items.Clear();
            foreach (var r in _tempOrgRules) lbOrgs.Items.Add(r.Name);
            if (sel >= 0 && sel < lbOrgs.Items.Count) lbOrgs.SelectedIndex = sel;
        }

        private void LoadSelectedOrg()
        {
            int idx = lbOrgs.SelectedIndex;
            lbOrgKeywords.Items.Clear();
            txtOrgKeyInput.Clear();
            if (idx < 0) { txtOrgName.Enabled = false; txtOrgName.Clear(); return; }

            txtOrgName.Enabled = true;
            var rule = _tempOrgRules[idx];
            txtOrgName.Text = rule.Name;
            if (rule.Keywords != null) foreach (var k in rule.Keywords) lbOrgKeywords.Items.Add(k);
        }

        private void AddOrg()
        {
            _tempOrgRules.Add(new OrganizationRule { Name = "Нова Організація", Keywords = new List<string>() });
            RefreshOrgList();
            lbOrgs.SelectedIndex = lbOrgs.Items.Count - 1;
        }

        private void DeleteOrg()
        {
            int idx = lbOrgs.SelectedIndex;
            if (idx >= 0 && MessageBox.Show("Видалити організацію?", "Увага", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                _tempOrgRules.RemoveAt(idx);
                RefreshOrgList();
            }
        }

        private void MoveOrg(bool up)
        {
            int idx = lbOrgs.SelectedIndex;
            if (idx < 0) return;
            int newIdx = up ? idx - 1 : idx + 1;
            if (newIdx < 0 || newIdx >= _tempOrgRules.Count) return;

            var temp = _tempOrgRules[idx];
            _tempOrgRules[idx] = _tempOrgRules[newIdx];
            _tempOrgRules[newIdx] = temp;
            RefreshOrgList();
            lbOrgs.SelectedIndex = newIdx;
        }

        private void UpdateOrgName()
        {
            int idx = lbOrgs.SelectedIndex;
            if (idx >= 0) _tempOrgRules[idx].Name = txtOrgName.Text;
        }

        private void SelectOrgKeyword()
        {
            if (lbOrgKeywords.SelectedItem != null) txtOrgKeyInput.Text = lbOrgKeywords.SelectedItem.ToString();
        }

        private void AddOrgKey()
        {
            int idx = lbOrgs.SelectedIndex;
            string val = txtOrgKeyInput.Text.Trim();
            if (idx < 0 || string.IsNullOrEmpty(val)) return;

            if (_tempOrgRules[idx].Keywords == null) _tempOrgRules[idx].Keywords = new List<string>();
            _tempOrgRules[idx].Keywords.Add(val);
            lbOrgKeywords.Items.Add(val);
            txtOrgKeyInput.Clear();
        }

        private void EditOrgKey()
        {
            int fIdx = lbOrgs.SelectedIndex;
            int kIdx = lbOrgKeywords.SelectedIndex;
            string val = txtOrgKeyInput.Text.Trim();
            if (fIdx < 0 || kIdx < 0 || string.IsNullOrEmpty(val)) return;

            _tempOrgRules[fIdx].Keywords[kIdx] = val;
            lbOrgKeywords.Items[kIdx] = val;
        }

        private void DeleteOrgKey()
        {
            int fIdx = lbOrgs.SelectedIndex;
            int kIdx = lbOrgKeywords.SelectedIndex;
            if (fIdx >= 0 && kIdx >= 0)
            {
                _tempOrgRules[fIdx].Keywords.RemoveAt(kIdx);
                lbOrgKeywords.Items.RemoveAt(kIdx);
            }
        }

        private void MoveOrgKey(bool up)
        {
            int fIdx = lbOrgs.SelectedIndex;
            int kIdx = lbOrgKeywords.SelectedIndex;
            if (fIdx < 0 || kIdx < 0) return;

            var list = _tempOrgRules[fIdx].Keywords;
            int newKIdx = up ? kIdx - 1 : kIdx + 1;
            if (newKIdx < 0 || newKIdx >= list.Count) return;

            string temp = list[kIdx];
            list[kIdx] = list[newKIdx];
            list[newKIdx] = temp;

            lbOrgKeywords.Items[kIdx] = list[kIdx];
            lbOrgKeywords.Items[newKIdx] = list[newKIdx];
            lbOrgKeywords.SelectedIndex = newKIdx;
        }

        // --- ЗБЕРЕЖЕННЯ ТА ЗАКРИТТЯ ---
        private void btnSave_Click(object sender, EventArgs e)
        {
            _processor.SaveSubFolderRules(_tempFolderRules);
            _processor.SaveOrganizationRules(_tempOrgRules);

            _processor.CleanupMissingOrganizations(_tempOrgRules);
            MessageBox.Show("Правила збережено!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}