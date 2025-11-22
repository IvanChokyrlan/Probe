namespace Proba
{
    partial class RulesEditorForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabFolders = new System.Windows.Forms.TabPage();
            this.splitFolders = new System.Windows.Forms.SplitContainer();
            this.groupFoldersList = new System.Windows.Forms.GroupBox();
            this.lbFolders = new System.Windows.Forms.ListBox();
            this.panelFolderListButtons = new System.Windows.Forms.Panel();
            this.btnFolderDown = new System.Windows.Forms.Button();
            this.btnFolderUp = new System.Windows.Forms.Button();
            this.btnFolderDelete = new System.Windows.Forms.Button();
            this.btnFolderAdd = new System.Windows.Forms.Button();
            this.groupFolderDetails = new System.Windows.Forms.GroupBox();
            this.groupFolderKeys = new System.Windows.Forms.GroupBox();
            this.lbFolderKeywords = new System.Windows.Forms.ListBox();
            this.panelFolderKeyInput = new System.Windows.Forms.Panel();
            this.btnFolderKeyEdit = new System.Windows.Forms.Button();
            this.btnFolderKeyDown = new System.Windows.Forms.Button();
            this.btnFolderKeyUp = new System.Windows.Forms.Button();
            this.btnFolderKeyDelete = new System.Windows.Forms.Button();
            this.btnFolderKeyAdd = new System.Windows.Forms.Button();
            this.txtFolderKeyInput = new System.Windows.Forms.TextBox();
            this.txtFolderName = new System.Windows.Forms.TextBox();
            this.lblFolderName = new System.Windows.Forms.Label();
            this.tabOrgs = new System.Windows.Forms.TabPage();
            this.splitOrgs = new System.Windows.Forms.SplitContainer();
            this.groupOrgsList = new System.Windows.Forms.GroupBox();
            this.lbOrgs = new System.Windows.Forms.ListBox();
            this.panelOrgListButtons = new System.Windows.Forms.Panel();
            this.btnOrgDown = new System.Windows.Forms.Button();
            this.btnOrgUp = new System.Windows.Forms.Button();
            this.btnOrgDelete = new System.Windows.Forms.Button();
            this.btnOrgAdd = new System.Windows.Forms.Button();
            this.groupOrgDetails = new System.Windows.Forms.GroupBox();
            this.groupOrgKeys = new System.Windows.Forms.GroupBox();
            this.lbOrgKeywords = new System.Windows.Forms.ListBox();
            this.panelOrgKeyInput = new System.Windows.Forms.Panel();
            this.btnOrgKeyEdit = new System.Windows.Forms.Button();
            this.btnOrgKeyDown = new System.Windows.Forms.Button();
            this.btnOrgKeyUp = new System.Windows.Forms.Button();
            this.btnOrgKeyDelete = new System.Windows.Forms.Button();
            this.btnOrgKeyAdd = new System.Windows.Forms.Button();
            this.txtOrgKeyInput = new System.Windows.Forms.TextBox();
            this.txtOrgName = new System.Windows.Forms.TextBox();
            this.lblOrgName = new System.Windows.Forms.Label();
            this.panelBottom = new System.Windows.Forms.Panel();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.tabControl.SuspendLayout();
            this.tabFolders.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitFolders)).BeginInit();
            this.splitFolders.Panel1.SuspendLayout();
            this.splitFolders.Panel2.SuspendLayout();
            this.splitFolders.SuspendLayout();
            this.groupFoldersList.SuspendLayout();
            this.panelFolderListButtons.SuspendLayout();
            this.groupFolderDetails.SuspendLayout();
            this.groupFolderKeys.SuspendLayout();
            this.panelFolderKeyInput.SuspendLayout();
            this.tabOrgs.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitOrgs)).BeginInit();
            this.splitOrgs.Panel1.SuspendLayout();
            this.splitOrgs.Panel2.SuspendLayout();
            this.splitOrgs.SuspendLayout();
            this.groupOrgsList.SuspendLayout();
            this.panelOrgListButtons.SuspendLayout();
            this.groupOrgDetails.SuspendLayout();
            this.groupOrgKeys.SuspendLayout();
            this.panelOrgKeyInput.SuspendLayout();
            this.panelBottom.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabFolders);
            this.tabControl.Controls.Add(this.tabOrgs);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.tabControl.ItemSize = new System.Drawing.Size(150, 30);
            this.tabControl.Location = new System.Drawing.Point(8, 8);
            this.tabControl.Margin = new System.Windows.Forms.Padding(2);
            this.tabControl.Name = "tabControl";
            this.tabControl.Padding = new System.Drawing.Point(20, 5);
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(853, 458);
            this.tabControl.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.tabControl.TabIndex = 0;
            // 
            // tabFolders
            // 
            this.tabFolders.Controls.Add(this.splitFolders);
            this.tabFolders.Location = new System.Drawing.Point(4, 34);
            this.tabFolders.Margin = new System.Windows.Forms.Padding(2);
            this.tabFolders.Name = "tabFolders";
            this.tabFolders.Padding = new System.Windows.Forms.Padding(2);
            this.tabFolders.Size = new System.Drawing.Size(845, 420);
            this.tabFolders.TabIndex = 0;
            this.tabFolders.Text = "📂 Папки";
            this.tabFolders.UseVisualStyleBackColor = true;
            // 
            // splitFolders
            // 
            this.splitFolders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitFolders.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitFolders.Location = new System.Drawing.Point(2, 2);
            this.splitFolders.Margin = new System.Windows.Forms.Padding(2);
            this.splitFolders.Name = "splitFolders";
            // 
            // splitFolders.Panel1
            // 
            this.splitFolders.Panel1.Controls.Add(this.groupFoldersList);
            this.splitFolders.Panel1.Padding = new System.Windows.Forms.Padding(4);
            // 
            // splitFolders.Panel2
            // 
            this.splitFolders.Panel2.Controls.Add(this.groupFolderDetails);
            this.splitFolders.Panel2.Padding = new System.Windows.Forms.Padding(4);
            this.splitFolders.Size = new System.Drawing.Size(841, 416);
            this.splitFolders.SplitterDistance = 280;
            this.splitFolders.SplitterWidth = 3;
            this.splitFolders.TabIndex = 0;
            // 
            // groupFoldersList
            // 
            this.groupFoldersList.Controls.Add(this.lbFolders);
            this.groupFoldersList.Controls.Add(this.panelFolderListButtons);
            this.groupFoldersList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupFoldersList.Location = new System.Drawing.Point(4, 4);
            this.groupFoldersList.Margin = new System.Windows.Forms.Padding(2);
            this.groupFoldersList.Name = "groupFoldersList";
            this.groupFoldersList.Padding = new System.Windows.Forms.Padding(2);
            this.groupFoldersList.Size = new System.Drawing.Size(272, 408);
            this.groupFoldersList.TabIndex = 0;
            this.groupFoldersList.TabStop = false;
            this.groupFoldersList.Text = "Список папок";
            // 
            // lbFolders
            // 
            this.lbFolders.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lbFolders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbFolders.FormattingEnabled = true;
            this.lbFolders.ItemHeight = 17;
            this.lbFolders.Location = new System.Drawing.Point(2, 20);
            this.lbFolders.Margin = new System.Windows.Forms.Padding(2);
            this.lbFolders.Name = "lbFolders";
            this.lbFolders.Size = new System.Drawing.Size(268, 318);
            this.lbFolders.TabIndex = 1;
            // 
            // panelFolderListButtons
            // 
            this.panelFolderListButtons.Controls.Add(this.btnFolderDown);
            this.panelFolderListButtons.Controls.Add(this.btnFolderUp);
            this.panelFolderListButtons.Controls.Add(this.btnFolderDelete);
            this.panelFolderListButtons.Controls.Add(this.btnFolderAdd);
            this.panelFolderListButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFolderListButtons.Location = new System.Drawing.Point(2, 338);
            this.panelFolderListButtons.Margin = new System.Windows.Forms.Padding(2);
            this.panelFolderListButtons.Name = "panelFolderListButtons";
            this.panelFolderListButtons.Size = new System.Drawing.Size(268, 68);
            this.panelFolderListButtons.TabIndex = 0;
            // 
            // btnFolderDown
            // 
            this.btnFolderDown.Location = new System.Drawing.Point(172, 2);
            this.btnFolderDown.Margin = new System.Windows.Forms.Padding(2);
            this.btnFolderDown.Name = "btnFolderDown";
            this.btnFolderDown.Size = new System.Drawing.Size(94, 26);
            this.btnFolderDown.TabIndex = 3;
            this.btnFolderDown.Text = "⬇️ Вниз";
            this.btnFolderDown.UseVisualStyleBackColor = true;
            // 
            // btnFolderUp
            // 
            this.btnFolderUp.Location = new System.Drawing.Point(2, 2);
            this.btnFolderUp.Margin = new System.Windows.Forms.Padding(2);
            this.btnFolderUp.Name = "btnFolderUp";
            this.btnFolderUp.Size = new System.Drawing.Size(94, 26);
            this.btnFolderUp.TabIndex = 2;
            this.btnFolderUp.Text = "⬆️ Вгору";
            this.btnFolderUp.UseVisualStyleBackColor = true;
            // 
            // btnFolderDelete
            // 
            this.btnFolderDelete.BackColor = System.Drawing.Color.MistyRose;
            this.btnFolderDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFolderDelete.Location = new System.Drawing.Point(172, 33);
            this.btnFolderDelete.Margin = new System.Windows.Forms.Padding(2);
            this.btnFolderDelete.Name = "btnFolderDelete";
            this.btnFolderDelete.Size = new System.Drawing.Size(94, 28);
            this.btnFolderDelete.TabIndex = 1;
            this.btnFolderDelete.Text = "🗑 Видалити";
            this.btnFolderDelete.UseVisualStyleBackColor = false;
            // 
            // btnFolderAdd
            // 
            this.btnFolderAdd.BackColor = System.Drawing.Color.AliceBlue;
            this.btnFolderAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFolderAdd.Location = new System.Drawing.Point(2, 33);
            this.btnFolderAdd.Margin = new System.Windows.Forms.Padding(2);
            this.btnFolderAdd.Name = "btnFolderAdd";
            this.btnFolderAdd.Size = new System.Drawing.Size(94, 28);
            this.btnFolderAdd.TabIndex = 0;
            this.btnFolderAdd.Text = "➕ Нова";
            this.btnFolderAdd.UseVisualStyleBackColor = false;
            // 
            // groupFolderDetails
            // 
            this.groupFolderDetails.Controls.Add(this.groupFolderKeys);
            this.groupFolderDetails.Controls.Add(this.txtFolderName);
            this.groupFolderDetails.Controls.Add(this.lblFolderName);
            this.groupFolderDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupFolderDetails.Location = new System.Drawing.Point(4, 4);
            this.groupFolderDetails.Margin = new System.Windows.Forms.Padding(2);
            this.groupFolderDetails.Name = "groupFolderDetails";
            this.groupFolderDetails.Padding = new System.Windows.Forms.Padding(8);
            this.groupFolderDetails.Size = new System.Drawing.Size(550, 408);
            this.groupFolderDetails.TabIndex = 0;
            this.groupFolderDetails.TabStop = false;
            this.groupFolderDetails.Text = "Налаштування";
            // 
            // groupFolderKeys
            // 
            this.groupFolderKeys.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupFolderKeys.Controls.Add(this.lbFolderKeywords);
            this.groupFolderKeys.Controls.Add(this.panelFolderKeyInput);
            this.groupFolderKeys.Location = new System.Drawing.Point(10, 65);
            this.groupFolderKeys.Margin = new System.Windows.Forms.Padding(2);
            this.groupFolderKeys.Name = "groupFolderKeys";
            this.groupFolderKeys.Padding = new System.Windows.Forms.Padding(2);
            this.groupFolderKeys.Size = new System.Drawing.Size(530, 335);
            this.groupFolderKeys.TabIndex = 2;
            this.groupFolderKeys.TabStop = false;
            this.groupFolderKeys.Text = "Ключові слова";
            // 
            // lbFolderKeywords
            // 
            this.lbFolderKeywords.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbFolderKeywords.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbFolderKeywords.FormattingEnabled = true;
            this.lbFolderKeywords.ItemHeight = 17;
            this.lbFolderKeywords.Location = new System.Drawing.Point(2, 20);
            this.lbFolderKeywords.Margin = new System.Windows.Forms.Padding(2);
            this.lbFolderKeywords.Name = "lbFolderKeywords";
            this.lbFolderKeywords.Size = new System.Drawing.Size(526, 211);
            this.lbFolderKeywords.TabIndex = 1;
            // 
            // panelFolderKeyInput
            // 
            this.panelFolderKeyInput.Controls.Add(this.btnFolderKeyEdit);
            this.panelFolderKeyInput.Controls.Add(this.btnFolderKeyDown);
            this.panelFolderKeyInput.Controls.Add(this.btnFolderKeyUp);
            this.panelFolderKeyInput.Controls.Add(this.btnFolderKeyDelete);
            this.panelFolderKeyInput.Controls.Add(this.btnFolderKeyAdd);
            this.panelFolderKeyInput.Controls.Add(this.txtFolderKeyInput);
            this.panelFolderKeyInput.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFolderKeyInput.Location = new System.Drawing.Point(2, 231);
            this.panelFolderKeyInput.Margin = new System.Windows.Forms.Padding(2);
            this.panelFolderKeyInput.Name = "panelFolderKeyInput";
            this.panelFolderKeyInput.Size = new System.Drawing.Size(526, 102);
            this.panelFolderKeyInput.TabIndex = 0;
            // 
            // btnFolderKeyEdit
            // 
            this.btnFolderKeyEdit.BackColor = System.Drawing.Color.LightYellow;
            this.btnFolderKeyEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFolderKeyEdit.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnFolderKeyEdit.Location = new System.Drawing.Point(314, 4);
            this.btnFolderKeyEdit.Margin = new System.Windows.Forms.Padding(2);
            this.btnFolderKeyEdit.Name = "btnFolderKeyEdit";
            this.btnFolderKeyEdit.Size = new System.Drawing.Size(38, 24);
            this.btnFolderKeyEdit.TabIndex = 5;
            this.btnFolderKeyEdit.Text = "💾";
            this.btnFolderKeyEdit.UseVisualStyleBackColor = false;
            // 
            // btnFolderKeyDown
            // 
            this.btnFolderKeyDown.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFolderKeyDown.Location = new System.Drawing.Point(389, 36);
            this.btnFolderKeyDown.Margin = new System.Windows.Forms.Padding(2);
            this.btnFolderKeyDown.Name = "btnFolderKeyDown";
            this.btnFolderKeyDown.Size = new System.Drawing.Size(134, 25);
            this.btnFolderKeyDown.TabIndex = 4;
            this.btnFolderKeyDown.Text = "⬇️ Вниз";
            this.btnFolderKeyDown.UseVisualStyleBackColor = true;
            // 
            // btnFolderKeyUp
            // 
            this.btnFolderKeyUp.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFolderKeyUp.Location = new System.Drawing.Point(390, 7);
            this.btnFolderKeyUp.Margin = new System.Windows.Forms.Padding(2);
            this.btnFolderKeyUp.Name = "btnFolderKeyUp";
            this.btnFolderKeyUp.Size = new System.Drawing.Size(134, 25);
            this.btnFolderKeyUp.TabIndex = 3;
            this.btnFolderKeyUp.Text = "⬆️ Вгору";
            this.btnFolderKeyUp.UseVisualStyleBackColor = true;
            // 
            // btnFolderKeyDelete
            // 
            this.btnFolderKeyDelete.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFolderKeyDelete.ForeColor = System.Drawing.Color.DarkRed;
            this.btnFolderKeyDelete.Location = new System.Drawing.Point(2, 65);
            this.btnFolderKeyDelete.Margin = new System.Windows.Forms.Padding(2);
            this.btnFolderKeyDelete.Name = "btnFolderKeyDelete";
            this.btnFolderKeyDelete.Size = new System.Drawing.Size(521, 28);
            this.btnFolderKeyDelete.TabIndex = 2;
            this.btnFolderKeyDelete.Text = "Прибрати вибране слово";
            this.btnFolderKeyDelete.UseVisualStyleBackColor = true;
            // 
            // btnFolderKeyAdd
            // 
            this.btnFolderKeyAdd.Location = new System.Drawing.Point(2, 31);
            this.btnFolderKeyAdd.Margin = new System.Windows.Forms.Padding(2);
            this.btnFolderKeyAdd.Name = "btnFolderKeyAdd";
            this.btnFolderKeyAdd.Size = new System.Drawing.Size(121, 30);
            this.btnFolderKeyAdd.TabIndex = 1;
            this.btnFolderKeyAdd.Text = "Додати слово";
            this.btnFolderKeyAdd.UseVisualStyleBackColor = true;
            // 
            // txtFolderKeyInput
            // 
            this.txtFolderKeyInput.Location = new System.Drawing.Point(2, 2);
            this.txtFolderKeyInput.Margin = new System.Windows.Forms.Padding(2);
            this.txtFolderKeyInput.Name = "txtFolderKeyInput";
            this.txtFolderKeyInput.Size = new System.Drawing.Size(308, 25);
            this.txtFolderKeyInput.TabIndex = 0;
            // 
            // txtFolderName
            // 
            this.txtFolderName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtFolderName.Location = new System.Drawing.Point(108, 28);
            this.txtFolderName.Margin = new System.Windows.Forms.Padding(2);
            this.txtFolderName.Name = "txtFolderName";
            this.txtFolderName.Size = new System.Drawing.Size(433, 25);
            this.txtFolderName.TabIndex = 1;
            // 
            // lblFolderName
            // 
            this.lblFolderName.AutoSize = true;
            this.lblFolderName.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblFolderName.Location = new System.Drawing.Point(10, 31);
            this.lblFolderName.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblFolderName.Name = "lblFolderName";
            this.lblFolderName.Size = new System.Drawing.Size(102, 19);
            this.lblFolderName.TabIndex = 0;
            this.lblFolderName.Text = "Назва папки:";
            // 
            // tabOrgs
            // 
            this.tabOrgs.Controls.Add(this.splitOrgs);
            this.tabOrgs.Location = new System.Drawing.Point(4, 34);
            this.tabOrgs.Margin = new System.Windows.Forms.Padding(2);
            this.tabOrgs.Name = "tabOrgs";
            this.tabOrgs.Padding = new System.Windows.Forms.Padding(2);
            this.tabOrgs.Size = new System.Drawing.Size(845, 420);
            this.tabOrgs.TabIndex = 1;
            this.tabOrgs.Text = "🏢 Організації";
            this.tabOrgs.UseVisualStyleBackColor = true;
            // 
            // splitOrgs
            // 
            this.splitOrgs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitOrgs.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitOrgs.Location = new System.Drawing.Point(2, 2);
            this.splitOrgs.Margin = new System.Windows.Forms.Padding(2);
            this.splitOrgs.Name = "splitOrgs";
            // 
            // splitOrgs.Panel1
            // 
            this.splitOrgs.Panel1.Controls.Add(this.groupOrgsList);
            this.splitOrgs.Panel1.Padding = new System.Windows.Forms.Padding(4);
            // 
            // splitOrgs.Panel2
            // 
            this.splitOrgs.Panel2.Controls.Add(this.groupOrgDetails);
            this.splitOrgs.Panel2.Padding = new System.Windows.Forms.Padding(4);
            this.splitOrgs.Size = new System.Drawing.Size(841, 416);
            this.splitOrgs.SplitterDistance = 280;
            this.splitOrgs.SplitterWidth = 3;
            this.splitOrgs.TabIndex = 1;
            // 
            // groupOrgsList
            // 
            this.groupOrgsList.Controls.Add(this.lbOrgs);
            this.groupOrgsList.Controls.Add(this.panelOrgListButtons);
            this.groupOrgsList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupOrgsList.Location = new System.Drawing.Point(4, 4);
            this.groupOrgsList.Margin = new System.Windows.Forms.Padding(2);
            this.groupOrgsList.Name = "groupOrgsList";
            this.groupOrgsList.Padding = new System.Windows.Forms.Padding(2);
            this.groupOrgsList.Size = new System.Drawing.Size(272, 408);
            this.groupOrgsList.TabIndex = 0;
            this.groupOrgsList.TabStop = false;
            this.groupOrgsList.Text = "Список організацій";
            // 
            // lbOrgs
            // 
            this.lbOrgs.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lbOrgs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbOrgs.FormattingEnabled = true;
            this.lbOrgs.ItemHeight = 17;
            this.lbOrgs.Location = new System.Drawing.Point(2, 20);
            this.lbOrgs.Margin = new System.Windows.Forms.Padding(2);
            this.lbOrgs.Name = "lbOrgs";
            this.lbOrgs.Size = new System.Drawing.Size(268, 318);
            this.lbOrgs.TabIndex = 1;
            // 
            // panelOrgListButtons
            // 
            this.panelOrgListButtons.Controls.Add(this.btnOrgDown);
            this.panelOrgListButtons.Controls.Add(this.btnOrgUp);
            this.panelOrgListButtons.Controls.Add(this.btnOrgDelete);
            this.panelOrgListButtons.Controls.Add(this.btnOrgAdd);
            this.panelOrgListButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelOrgListButtons.Location = new System.Drawing.Point(2, 338);
            this.panelOrgListButtons.Margin = new System.Windows.Forms.Padding(2);
            this.panelOrgListButtons.Name = "panelOrgListButtons";
            this.panelOrgListButtons.Size = new System.Drawing.Size(268, 68);
            this.panelOrgListButtons.TabIndex = 0;
            // 
            // btnOrgDown
            // 
            this.btnOrgDown.Location = new System.Drawing.Point(172, 2);
            this.btnOrgDown.Margin = new System.Windows.Forms.Padding(2);
            this.btnOrgDown.Name = "btnOrgDown";
            this.btnOrgDown.Size = new System.Drawing.Size(94, 26);
            this.btnOrgDown.TabIndex = 3;
            this.btnOrgDown.Text = "⬇️ Вниз";
            this.btnOrgDown.UseVisualStyleBackColor = true;
            // 
            // btnOrgUp
            // 
            this.btnOrgUp.Location = new System.Drawing.Point(2, 2);
            this.btnOrgUp.Margin = new System.Windows.Forms.Padding(2);
            this.btnOrgUp.Name = "btnOrgUp";
            this.btnOrgUp.Size = new System.Drawing.Size(94, 26);
            this.btnOrgUp.TabIndex = 2;
            this.btnOrgUp.Text = "⬆️ Вгору";
            this.btnOrgUp.UseVisualStyleBackColor = true;
            // 
            // btnOrgDelete
            // 
            this.btnOrgDelete.BackColor = System.Drawing.Color.MistyRose;
            this.btnOrgDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOrgDelete.Location = new System.Drawing.Point(172, 33);
            this.btnOrgDelete.Margin = new System.Windows.Forms.Padding(2);
            this.btnOrgDelete.Name = "btnOrgDelete";
            this.btnOrgDelete.Size = new System.Drawing.Size(94, 28);
            this.btnOrgDelete.TabIndex = 1;
            this.btnOrgDelete.Text = "🗑 Видалити";
            this.btnOrgDelete.UseVisualStyleBackColor = false;
            // 
            // btnOrgAdd
            // 
            this.btnOrgAdd.BackColor = System.Drawing.Color.AliceBlue;
            this.btnOrgAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOrgAdd.Location = new System.Drawing.Point(2, 33);
            this.btnOrgAdd.Margin = new System.Windows.Forms.Padding(2);
            this.btnOrgAdd.Name = "btnOrgAdd";
            this.btnOrgAdd.Size = new System.Drawing.Size(94, 28);
            this.btnOrgAdd.TabIndex = 0;
            this.btnOrgAdd.Text = "➕ Нова";
            this.btnOrgAdd.UseVisualStyleBackColor = false;
            // 
            // groupOrgDetails
            // 
            this.groupOrgDetails.Controls.Add(this.groupOrgKeys);
            this.groupOrgDetails.Controls.Add(this.txtOrgName);
            this.groupOrgDetails.Controls.Add(this.lblOrgName);
            this.groupOrgDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupOrgDetails.Location = new System.Drawing.Point(4, 4);
            this.groupOrgDetails.Margin = new System.Windows.Forms.Padding(2);
            this.groupOrgDetails.Name = "groupOrgDetails";
            this.groupOrgDetails.Padding = new System.Windows.Forms.Padding(8);
            this.groupOrgDetails.Size = new System.Drawing.Size(550, 408);
            this.groupOrgDetails.TabIndex = 0;
            this.groupOrgDetails.TabStop = false;
            this.groupOrgDetails.Text = "Налаштування";
            // 
            // groupOrgKeys
            // 
            this.groupOrgKeys.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupOrgKeys.Controls.Add(this.lbOrgKeywords);
            this.groupOrgKeys.Controls.Add(this.panelOrgKeyInput);
            this.groupOrgKeys.Location = new System.Drawing.Point(10, 65);
            this.groupOrgKeys.Margin = new System.Windows.Forms.Padding(2);
            this.groupOrgKeys.Name = "groupOrgKeys";
            this.groupOrgKeys.Padding = new System.Windows.Forms.Padding(2);
            this.groupOrgKeys.Size = new System.Drawing.Size(530, 335);
            this.groupOrgKeys.TabIndex = 2;
            this.groupOrgKeys.TabStop = false;
            this.groupOrgKeys.Text = "Ключові слова";
            // 
            // lbOrgKeywords
            // 
            this.lbOrgKeywords.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbOrgKeywords.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbOrgKeywords.FormattingEnabled = true;
            this.lbOrgKeywords.ItemHeight = 17;
            this.lbOrgKeywords.Location = new System.Drawing.Point(2, 20);
            this.lbOrgKeywords.Margin = new System.Windows.Forms.Padding(2);
            this.lbOrgKeywords.Name = "lbOrgKeywords";
            this.lbOrgKeywords.Size = new System.Drawing.Size(526, 211);
            this.lbOrgKeywords.TabIndex = 1;
            // 
            // panelOrgKeyInput
            // 
            this.panelOrgKeyInput.Controls.Add(this.btnOrgKeyEdit);
            this.panelOrgKeyInput.Controls.Add(this.btnOrgKeyDown);
            this.panelOrgKeyInput.Controls.Add(this.btnOrgKeyUp);
            this.panelOrgKeyInput.Controls.Add(this.btnOrgKeyDelete);
            this.panelOrgKeyInput.Controls.Add(this.btnOrgKeyAdd);
            this.panelOrgKeyInput.Controls.Add(this.txtOrgKeyInput);
            this.panelOrgKeyInput.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelOrgKeyInput.Location = new System.Drawing.Point(2, 231);
            this.panelOrgKeyInput.Margin = new System.Windows.Forms.Padding(2);
            this.panelOrgKeyInput.Name = "panelOrgKeyInput";
            this.panelOrgKeyInput.Size = new System.Drawing.Size(526, 102);
            this.panelOrgKeyInput.TabIndex = 0;
            // 
            // btnOrgKeyEdit
            // 
            this.btnOrgKeyEdit.BackColor = System.Drawing.Color.LightYellow;
            this.btnOrgKeyEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOrgKeyEdit.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnOrgKeyEdit.Location = new System.Drawing.Point(314, 4);
            this.btnOrgKeyEdit.Margin = new System.Windows.Forms.Padding(2);
            this.btnOrgKeyEdit.Name = "btnOrgKeyEdit";
            this.btnOrgKeyEdit.Size = new System.Drawing.Size(38, 24);
            this.btnOrgKeyEdit.TabIndex = 5;
            this.btnOrgKeyEdit.Text = "💾";
            this.btnOrgKeyEdit.UseVisualStyleBackColor = false;
            // 
            // btnOrgKeyDown
            // 
            this.btnOrgKeyDown.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOrgKeyDown.Location = new System.Drawing.Point(389, 36);
            this.btnOrgKeyDown.Margin = new System.Windows.Forms.Padding(2);
            this.btnOrgKeyDown.Name = "btnOrgKeyDown";
            this.btnOrgKeyDown.Size = new System.Drawing.Size(134, 25);
            this.btnOrgKeyDown.TabIndex = 4;
            this.btnOrgKeyDown.Text = "⬇️ Вниз";
            this.btnOrgKeyDown.UseVisualStyleBackColor = true;
            // 
            // btnOrgKeyUp
            // 
            this.btnOrgKeyUp.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOrgKeyUp.Location = new System.Drawing.Point(390, 7);
            this.btnOrgKeyUp.Margin = new System.Windows.Forms.Padding(2);
            this.btnOrgKeyUp.Name = "btnOrgKeyUp";
            this.btnOrgKeyUp.Size = new System.Drawing.Size(134, 25);
            this.btnOrgKeyUp.TabIndex = 3;
            this.btnOrgKeyUp.Text = "⬆️ Вгору";
            this.btnOrgKeyUp.UseVisualStyleBackColor = true;
            // 
            // btnOrgKeyDelete
            // 
            this.btnOrgKeyDelete.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOrgKeyDelete.ForeColor = System.Drawing.Color.DarkRed;
            this.btnOrgKeyDelete.Location = new System.Drawing.Point(2, 65);
            this.btnOrgKeyDelete.Margin = new System.Windows.Forms.Padding(2);
            this.btnOrgKeyDelete.Name = "btnOrgKeyDelete";
            this.btnOrgKeyDelete.Size = new System.Drawing.Size(521, 28);
            this.btnOrgKeyDelete.TabIndex = 2;
            this.btnOrgKeyDelete.Text = "Прибрати вибране слово";
            this.btnOrgKeyDelete.UseVisualStyleBackColor = true;
            // 
            // btnOrgKeyAdd
            // 
            this.btnOrgKeyAdd.Location = new System.Drawing.Point(2, 31);
            this.btnOrgKeyAdd.Margin = new System.Windows.Forms.Padding(2);
            this.btnOrgKeyAdd.Name = "btnOrgKeyAdd";
            this.btnOrgKeyAdd.Size = new System.Drawing.Size(121, 30);
            this.btnOrgKeyAdd.TabIndex = 1;
            this.btnOrgKeyAdd.Text = "Додати слово";
            this.btnOrgKeyAdd.UseVisualStyleBackColor = true;
            // 
            // txtOrgKeyInput
            // 
            this.txtOrgKeyInput.Location = new System.Drawing.Point(2, 2);
            this.txtOrgKeyInput.Margin = new System.Windows.Forms.Padding(2);
            this.txtOrgKeyInput.Name = "txtOrgKeyInput";
            this.txtOrgKeyInput.Size = new System.Drawing.Size(308, 25);
            this.txtOrgKeyInput.TabIndex = 0;
            // 
            // txtOrgName
            // 
            this.txtOrgName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtOrgName.Location = new System.Drawing.Point(150, 28);
            this.txtOrgName.Margin = new System.Windows.Forms.Padding(2);
            this.txtOrgName.Name = "txtOrgName";
            this.txtOrgName.Size = new System.Drawing.Size(391, 25);
            this.txtOrgName.TabIndex = 1;
            // 
            // lblOrgName
            // 
            this.lblOrgName.AutoSize = true;
            this.lblOrgName.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblOrgName.Location = new System.Drawing.Point(10, 31);
            this.lblOrgName.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblOrgName.Name = "lblOrgName";
            this.lblOrgName.Size = new System.Drawing.Size(136, 19);
            this.lblOrgName.TabIndex = 0;
            this.lblOrgName.Text = "Назва організації:";
            // 
            // panelBottom
            // 
            this.panelBottom.Controls.Add(this.btnClose);
            this.panelBottom.Controls.Add(this.btnSave);
            this.panelBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBottom.Location = new System.Drawing.Point(8, 466);
            this.panelBottom.Margin = new System.Windows.Forms.Padding(2);
            this.panelBottom.Name = "panelBottom";
            this.panelBottom.Size = new System.Drawing.Size(853, 47);
            this.panelBottom.TabIndex = 1;
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.Location = new System.Drawing.Point(600, 6);
            this.btnClose.Margin = new System.Windows.Forms.Padding(2);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(90, 32);
            this.btnClose.TabIndex = 2;
            this.btnClose.Text = "Закрити";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnSave
            // 
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.BackColor = System.Drawing.Color.LightGreen;
            this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnSave.Location = new System.Drawing.Point(695, 6);
            this.btnSave.Margin = new System.Windows.Forms.Padding(2);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(150, 32);
            this.btnSave.TabIndex = 1;
            this.btnSave.Text = "Зберегти все";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // RulesEditorForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(869, 521);
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.panelBottom);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MinimumSize = new System.Drawing.Size(454, 414);
            this.Name = "RulesEditorForm";
            this.Padding = new System.Windows.Forms.Padding(8);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Редактор правил";
            this.tabControl.ResumeLayout(false);
            this.tabFolders.ResumeLayout(false);
            this.splitFolders.Panel1.ResumeLayout(false);
            this.splitFolders.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitFolders)).EndInit();
            this.splitFolders.ResumeLayout(false);
            this.groupFoldersList.ResumeLayout(false);
            this.panelFolderListButtons.ResumeLayout(false);
            this.groupFolderDetails.ResumeLayout(false);
            this.groupFolderDetails.PerformLayout();
            this.groupFolderKeys.ResumeLayout(false);
            this.panelFolderKeyInput.ResumeLayout(false);
            this.panelFolderKeyInput.PerformLayout();
            this.tabOrgs.ResumeLayout(false);
            this.splitOrgs.Panel1.ResumeLayout(false);
            this.splitOrgs.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitOrgs)).EndInit();
            this.splitOrgs.ResumeLayout(false);
            this.groupOrgsList.ResumeLayout(false);
            this.panelOrgListButtons.ResumeLayout(false);
            this.groupOrgDetails.ResumeLayout(false);
            this.groupOrgDetails.PerformLayout();
            this.groupOrgKeys.ResumeLayout(false);
            this.panelOrgKeyInput.ResumeLayout(false);
            this.panelOrgKeyInput.PerformLayout();
            this.panelBottom.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabFolders;
        private System.Windows.Forms.TabPage tabOrgs;
        private System.Windows.Forms.SplitContainer splitFolders;
        private System.Windows.Forms.GroupBox groupFoldersList;
        private System.Windows.Forms.ListBox lbFolders;
        private System.Windows.Forms.Panel panelFolderListButtons;
        private System.Windows.Forms.Button btnFolderDelete;
        private System.Windows.Forms.Button btnFolderAdd;
        private System.Windows.Forms.Button btnFolderDown;
        private System.Windows.Forms.Button btnFolderUp;
        private System.Windows.Forms.GroupBox groupFolderDetails;
        private System.Windows.Forms.GroupBox groupFolderKeys;
        private System.Windows.Forms.ListBox lbFolderKeywords;
        private System.Windows.Forms.Panel panelFolderKeyInput;
        private System.Windows.Forms.Button btnFolderKeyAdd;
        private System.Windows.Forms.TextBox txtFolderKeyInput;
        private System.Windows.Forms.Button btnFolderKeyDelete;
        private System.Windows.Forms.Button btnFolderKeyDown;
        private System.Windows.Forms.Button btnFolderKeyUp;
        private System.Windows.Forms.Button btnFolderKeyEdit;
        private System.Windows.Forms.TextBox txtFolderName;
        private System.Windows.Forms.Label lblFolderName;

        private System.Windows.Forms.SplitContainer splitOrgs;
        private System.Windows.Forms.GroupBox groupOrgsList;
        private System.Windows.Forms.ListBox lbOrgs;
        private System.Windows.Forms.Panel panelOrgListButtons;
        private System.Windows.Forms.Button btnOrgDown;
        private System.Windows.Forms.Button btnOrgUp;
        private System.Windows.Forms.Button btnOrgDelete;
        private System.Windows.Forms.Button btnOrgAdd;
        private System.Windows.Forms.GroupBox groupOrgDetails;
        private System.Windows.Forms.GroupBox groupOrgKeys;
        private System.Windows.Forms.ListBox lbOrgKeywords;
        private System.Windows.Forms.Panel panelOrgKeyInput;
        private System.Windows.Forms.Button btnOrgKeyEdit;
        private System.Windows.Forms.Button btnOrgKeyDown;
        private System.Windows.Forms.Button btnOrgKeyUp;
        private System.Windows.Forms.Button btnOrgKeyDelete;
        private System.Windows.Forms.Button btnOrgKeyAdd;
        private System.Windows.Forms.TextBox txtOrgKeyInput;
        private System.Windows.Forms.TextBox txtOrgName;
        private System.Windows.Forms.Label lblOrgName;

        private System.Windows.Forms.Panel panelBottom;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClose;
    }
}