namespace Proba
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.btnSelectFolder = new System.Windows.Forms.Button();
            this.lvLog = new System.Windows.Forms.ListView();
            this.cbArchiveSource = new System.Windows.Forms.CheckBox();
            this.lvSourceFiles = new System.Windows.Forms.ListView();
            this.btnApplyChanges = new System.Windows.Forms.Button();
            this.txtTargetFolder = new System.Windows.Forms.TextBox();
            this.rbFileOperationNone = new System.Windows.Forms.RadioButton();
            this.rbFileOperationCopy = new System.Windows.Forms.RadioButton();
            this.rbFileOperationMove = new System.Windows.Forms.RadioButton();
            this.panel1 = new System.Windows.Forms.Panel();
            this.flowLayoutPanelFolders = new System.Windows.Forms.FlowLayoutPanel();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnOpenTarget = new System.Windows.Forms.Button();
            this.btnMoveToSubfolder = new System.Windows.Forms.Button();
            this.btnDeleteSelectedFiles = new System.Windows.Forms.Button();
            this.chkSelectAllFiles = new System.Windows.Forms.CheckBox();
            this.btnPrintAndSort = new System.Windows.Forms.Button();
            this.btnEditRules = new System.Windows.Forms.Button();
            this.panelNavigation = new System.Windows.Forms.Panel();
            this.btnNavOpenFile = new System.Windows.Forms.Button();
            this.btnNavOpenSource = new System.Windows.Forms.Button();
            this.btnNavForward = new System.Windows.Forms.Button();
            this.lblNavDate = new System.Windows.Forms.Label();
            this.btnNavBack = new System.Windows.Forms.Button();
            this.btnExtraOptions = new System.Windows.Forms.Button();
            this.tabControl2 = new System.Windows.Forms.TabControl();
            this.page711 = new System.Windows.Forms.TabPage();
            this.dgvTab1 = new System.Windows.Forms.DataGridView();
            this.colOrg1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCheck1 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.page75tfd = new System.Windows.Forms.TabPage();
            this.dgvTab2 = new System.Windows.Forms.DataGridView();
            this.colOrg2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCheck2 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colDate2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pageOther = new System.Windows.Forms.TabPage();
            this.dgvTab3 = new System.Windows.Forms.DataGridView();
            this.colOrg3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCheck3 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colDate3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.chkTaskSelectAll = new System.Windows.Forms.CheckBox();
            this.page = new System.Windows.Forms.TabPage();
            this.lvFiles = new System.Windows.Forms.ListView();
            this.panel1.SuspendLayout();
            this.panelNavigation.SuspendLayout();
            this.tabControl2.SuspendLayout();
            this.page711.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTab1)).BeginInit();
            this.page75tfd.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTab2)).BeginInit();
            this.pageOther.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTab3)).BeginInit();
            this.page.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnSelectFolder
            // 
            this.btnSelectFolder.Location = new System.Drawing.Point(25, 12);
            this.btnSelectFolder.Name = "btnSelectFolder";
            this.btnSelectFolder.Size = new System.Drawing.Size(101, 23);
            this.btnSelectFolder.TabIndex = 2;
            this.btnSelectFolder.Text = "Цільова папка";
            this.btnSelectFolder.UseVisualStyleBackColor = true;
            this.btnSelectFolder.Click += new System.EventHandler(this.btnSelectFolder_Click);
            // 
            // lvLog
            // 
            this.lvLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvLog.HideSelection = false;
            this.lvLog.Location = new System.Drawing.Point(3, 3);
            this.lvLog.Name = "lvLog";
            this.lvLog.Size = new System.Drawing.Size(513, 458);
            this.lvLog.TabIndex = 4;
            this.lvLog.UseCompatibleStateImageBehavior = false;
            // 
            // cbArchiveSource
            // 
            this.cbArchiveSource.AutoSize = true;
            this.cbArchiveSource.Checked = true;
            this.cbArchiveSource.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbArchiveSource.Location = new System.Drawing.Point(287, 5);
            this.cbArchiveSource.Name = "cbArchiveSource";
            this.cbArchiveSource.Size = new System.Drawing.Size(129, 17);
            this.cbArchiveSource.TabIndex = 13;
            this.cbArchiveSource.Text = "Вхідні файли у папку";
            this.cbArchiveSource.UseVisualStyleBackColor = true;
            // 
            // lvSourceFiles
            // 
            this.lvSourceFiles.CheckBoxes = true;
            this.lvSourceFiles.HideSelection = false;
            this.lvSourceFiles.Location = new System.Drawing.Point(495, 178);
            this.lvSourceFiles.Name = "lvSourceFiles";
            this.lvSourceFiles.Size = new System.Drawing.Size(192, 312);
            this.lvSourceFiles.TabIndex = 16;
            this.lvSourceFiles.UseCompatibleStateImageBehavior = false;
            this.lvSourceFiles.ItemChecked += new System.Windows.Forms.ItemCheckedEventHandler(this.lvSourceFiles_ItemChecked);
            // 
            // btnApplyChanges
            // 
            this.btnApplyChanges.Location = new System.Drawing.Point(495, 497);
            this.btnApplyChanges.Name = "btnApplyChanges";
            this.btnApplyChanges.Size = new System.Drawing.Size(192, 30);
            this.btnApplyChanges.TabIndex = 17;
            this.btnApplyChanges.Text = "Зберегти зміни";
            this.btnApplyChanges.UseVisualStyleBackColor = true;
            this.btnApplyChanges.Click += new System.EventHandler(this.btnApplyChanges_Click);
            // 
            // txtTargetFolder
            // 
            this.txtTargetFolder.Location = new System.Drawing.Point(132, 15);
            this.txtTargetFolder.Name = "txtTargetFolder";
            this.txtTargetFolder.Size = new System.Drawing.Size(312, 20);
            this.txtTargetFolder.TabIndex = 1;
            // 
            // rbFileOperationNone
            // 
            this.rbFileOperationNone.AutoSize = true;
            this.rbFileOperationNone.Location = new System.Drawing.Point(190, 4);
            this.rbFileOperationNone.Name = "rbFileOperationNone";
            this.rbFileOperationNone.Size = new System.Drawing.Size(93, 17);
            this.rbFileOperationNone.TabIndex = 7;
            this.rbFileOperationNone.Text = "Не копіювати";
            this.rbFileOperationNone.UseVisualStyleBackColor = true;
            // 
            // rbFileOperationCopy
            // 
            this.rbFileOperationCopy.AutoSize = true;
            this.rbFileOperationCopy.Location = new System.Drawing.Point(107, 4);
            this.rbFileOperationCopy.Name = "rbFileOperationCopy";
            this.rbFileOperationCopy.Size = new System.Drawing.Size(77, 17);
            this.rbFileOperationCopy.TabIndex = 6;
            this.rbFileOperationCopy.Text = "Копіювати";
            this.rbFileOperationCopy.UseVisualStyleBackColor = true;
            // 
            // rbFileOperationMove
            // 
            this.rbFileOperationMove.AutoSize = true;
            this.rbFileOperationMove.Checked = true;
            this.rbFileOperationMove.Location = new System.Drawing.Point(12, 4);
            this.rbFileOperationMove.Name = "rbFileOperationMove";
            this.rbFileOperationMove.Size = new System.Drawing.Size(89, 17);
            this.rbFileOperationMove.TabIndex = 5;
            this.rbFileOperationMove.TabStop = true;
            this.rbFileOperationMove.Text = "Перемістить";
            this.rbFileOperationMove.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.rbFileOperationMove);
            this.panel1.Controls.Add(this.rbFileOperationCopy);
            this.panel1.Controls.Add(this.rbFileOperationNone);
            this.panel1.Controls.Add(this.cbArchiveSource);
            this.panel1.Location = new System.Drawing.Point(25, 45);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(419, 28);
            this.panel1.TabIndex = 11;
            // 
            // flowLayoutPanelFolders
            // 
            this.flowLayoutPanelFolders.Location = new System.Drawing.Point(25, 95);
            this.flowLayoutPanelFolders.Name = "flowLayoutPanelFolders";
            this.flowLayoutPanelFolders.Size = new System.Drawing.Size(1190, 54);
            this.flowLayoutPanelFolders.TabIndex = 18;
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(582, 13);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(75, 23);
            this.btnRefresh.TabIndex = 19;
            this.btnRefresh.Text = "Оновити";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnOpenTarget
            // 
            this.btnOpenTarget.Location = new System.Drawing.Point(560, 41);
            this.btnOpenTarget.Name = "btnOpenTarget";
            this.btnOpenTarget.Size = new System.Drawing.Size(97, 23);
            this.btnOpenTarget.TabIndex = 20;
            this.btnOpenTarget.Text = "Відкрити папку";
            this.btnOpenTarget.UseVisualStyleBackColor = true;
            this.btnOpenTarget.Click += new System.EventHandler(this.btnOpenTarget_Click);
            // 
            // btnMoveToSubfolder
            // 
            this.btnMoveToSubfolder.Location = new System.Drawing.Point(495, 533);
            this.btnMoveToSubfolder.Name = "btnMoveToSubfolder";
            this.btnMoveToSubfolder.Size = new System.Drawing.Size(192, 30);
            this.btnMoveToSubfolder.TabIndex = 21;
            this.btnMoveToSubfolder.Text = "Перемістити";
            this.btnMoveToSubfolder.UseVisualStyleBackColor = true;
            this.btnMoveToSubfolder.Click += new System.EventHandler(this.btnMoveToSubfolder_Click);
            // 
            // btnDeleteSelectedFiles
            // 
            this.btnDeleteSelectedFiles.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.btnDeleteSelectedFiles.Location = new System.Drawing.Point(495, 569);
            this.btnDeleteSelectedFiles.Name = "btnDeleteSelectedFiles";
            this.btnDeleteSelectedFiles.Size = new System.Drawing.Size(192, 30);
            this.btnDeleteSelectedFiles.TabIndex = 22;
            this.btnDeleteSelectedFiles.Text = "Видалити";
            this.btnDeleteSelectedFiles.UseVisualStyleBackColor = true;
            this.btnDeleteSelectedFiles.Click += new System.EventHandler(this.btnDeleteSelectedFiles_Click);
            // 
            // chkSelectAllFiles
            // 
            this.chkSelectAllFiles.AutoSize = true;
            this.chkSelectAllFiles.Location = new System.Drawing.Point(495, 155);
            this.chkSelectAllFiles.Name = "chkSelectAllFiles";
            this.chkSelectAllFiles.Size = new System.Drawing.Size(89, 17);
            this.chkSelectAllFiles.TabIndex = 23;
            this.chkSelectAllFiles.Text = "Вибрати все";
            this.chkSelectAllFiles.UseVisualStyleBackColor = true;
            this.chkSelectAllFiles.CheckedChanged += new System.EventHandler(this.chkSelectAllFiles_CheckedChanged);
            // 
            // btnPrintAndSort
            // 
            this.btnPrintAndSort.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.btnPrintAndSort.Location = new System.Drawing.Point(495, 605);
            this.btnPrintAndSort.Name = "btnPrintAndSort";
            this.btnPrintAndSort.Size = new System.Drawing.Size(192, 30);
            this.btnPrintAndSort.TabIndex = 24;
            this.btnPrintAndSort.Text = "Друк";
            this.btnPrintAndSort.UseVisualStyleBackColor = true;
            this.btnPrintAndSort.Click += new System.EventHandler(this.btnPrintAndSort_Click);
            // 
            // btnEditRules
            // 
            this.btnEditRules.Location = new System.Drawing.Point(450, 13);
            this.btnEditRules.Name = "btnEditRules";
            this.btnEditRules.Size = new System.Drawing.Size(126, 23);
            this.btnEditRules.TabIndex = 25;
            this.btnEditRules.Text = "Редагувати правила";
            this.btnEditRules.UseVisualStyleBackColor = true;
            this.btnEditRules.Click += new System.EventHandler(this.btnEditRules_Click);
            // 
            // panelNavigation
            // 
            this.panelNavigation.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelNavigation.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelNavigation.Controls.Add(this.btnNavOpenFile);
            this.panelNavigation.Controls.Add(this.btnNavOpenSource);
            this.panelNavigation.Controls.Add(this.btnNavForward);
            this.panelNavigation.Controls.Add(this.lblNavDate);
            this.panelNavigation.Controls.Add(this.btnNavBack);
            this.panelNavigation.Location = new System.Drawing.Point(747, 15);
            this.panelNavigation.Name = "panelNavigation";
            this.panelNavigation.Size = new System.Drawing.Size(468, 44);
            this.panelNavigation.TabIndex = 26;
            this.panelNavigation.Visible = false;
            // 
            // btnNavOpenFile
            // 
            this.btnNavOpenFile.BackColor = System.Drawing.Color.LightYellow;
            this.btnNavOpenFile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavOpenFile.Location = new System.Drawing.Point(349, 5);
            this.btnNavOpenFile.Name = "btnNavOpenFile";
            this.btnNavOpenFile.Size = new System.Drawing.Size(100, 30);
            this.btnNavOpenFile.TabIndex = 4;
            this.btnNavOpenFile.Text = "📄 Донесення";
            this.btnNavOpenFile.UseVisualStyleBackColor = false;
            // 
            // btnNavOpenSource
            // 
            this.btnNavOpenSource.BackColor = System.Drawing.Color.AliceBlue;
            this.btnNavOpenSource.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavOpenSource.Location = new System.Drawing.Point(243, 5);
            this.btnNavOpenSource.Name = "btnNavOpenSource";
            this.btnNavOpenSource.Size = new System.Drawing.Size(100, 30);
            this.btnNavOpenSource.TabIndex = 3;
            this.btnNavOpenSource.Text = "📂 Вихідний";
            this.btnNavOpenSource.UseVisualStyleBackColor = false;
            // 
            // btnNavForward
            // 
            this.btnNavForward.Location = new System.Drawing.Point(197, 5);
            this.btnNavForward.Name = "btnNavForward";
            this.btnNavForward.Size = new System.Drawing.Size(40, 30);
            this.btnNavForward.TabIndex = 2;
            this.btnNavForward.Text = "🡆";
            this.btnNavForward.UseVisualStyleBackColor = true;
            // 
            // lblNavDate
            // 
            this.lblNavDate.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblNavDate.Location = new System.Drawing.Point(62, 5);
            this.lblNavDate.Name = "lblNavDate";
            this.lblNavDate.Size = new System.Drawing.Size(129, 30);
            this.lblNavDate.TabIndex = 1;
            this.lblNavDate.Text = "Date Info";
            this.lblNavDate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnNavBack
            // 
            this.btnNavBack.Location = new System.Drawing.Point(16, 6);
            this.btnNavBack.Name = "btnNavBack";
            this.btnNavBack.Size = new System.Drawing.Size(40, 30);
            this.btnNavBack.TabIndex = 0;
            this.btnNavBack.Text = "🡄";
            this.btnNavBack.UseVisualStyleBackColor = true;
            // 
            // btnExtraOptions
            // 
            this.btnExtraOptions.Location = new System.Drawing.Point(450, 42);
            this.btnExtraOptions.Name = "btnExtraOptions";
            this.btnExtraOptions.Size = new System.Drawing.Size(97, 23);
            this.btnExtraOptions.TabIndex = 27;
            this.btnExtraOptions.Text = "⚙️ Чек-лист";
            this.btnExtraOptions.UseVisualStyleBackColor = true;
            this.btnExtraOptions.Click += new System.EventHandler(this.btnExtraOptions_Click);
            // 
            // tabControl2
            // 
            this.tabControl2.Controls.Add(this.page);
            this.tabControl2.Controls.Add(this.page711);
            this.tabControl2.Controls.Add(this.page75tfd);
            this.tabControl2.Controls.Add(this.pageOther);
            this.tabControl2.Location = new System.Drawing.Point(688, 155);
            this.tabControl2.Name = "tabControl2";
            this.tabControl2.SelectedIndex = 0;
            this.tabControl2.Size = new System.Drawing.Size(527, 490);
            this.tabControl2.TabIndex = 29;
            // 
            // page711
            // 
            this.page711.Controls.Add(this.dgvTab1);
            this.page711.Location = new System.Drawing.Point(4, 22);
            this.page711.Name = "page711";
            this.page711.Padding = new System.Windows.Forms.Padding(3);
            this.page711.Size = new System.Drawing.Size(519, 464);
            this.page711.TabIndex = 0;
            this.page711.Text = "7.1.1";
            this.page711.UseVisualStyleBackColor = true;
            // 
            // dgvTab1
            // 
            this.dgvTab1.AllowUserToAddRows = false;
            this.dgvTab1.AllowUserToDeleteRows = false;
            this.dgvTab1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTab1.BackgroundColor = System.Drawing.Color.White;
            this.dgvTab1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTab1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colOrg1,
            this.colCheck1});
            this.dgvTab1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTab1.Location = new System.Drawing.Point(3, 3);
            this.dgvTab1.Name = "dgvTab1";
            this.dgvTab1.RowHeadersVisible = false;
            this.dgvTab1.Size = new System.Drawing.Size(513, 458);
            this.dgvTab1.TabIndex = 0;
            // 
            // colOrg1
            // 
            this.colOrg1.HeaderText = "Організація";
            this.colOrg1.Name = "colOrg1";
            this.colOrg1.ReadOnly = true;
            // 
            // colCheck1
            // 
            this.colCheck1.HeaderText = "Вик.";
            this.colCheck1.Name = "colCheck1";
            // 
            // page75tfd
            // 
            this.page75tfd.Controls.Add(this.dgvTab2);
            this.page75tfd.Location = new System.Drawing.Point(4, 22);
            this.page75tfd.Name = "page75tfd";
            this.page75tfd.Padding = new System.Windows.Forms.Padding(3);
            this.page75tfd.Size = new System.Drawing.Size(519, 464);
            this.page75tfd.TabIndex = 1;
            this.page75tfd.Text = "7.5.тФД";
            this.page75tfd.UseVisualStyleBackColor = true;
            // 
            // dgvTab2
            // 
            this.dgvTab2.AllowUserToAddRows = false;
            this.dgvTab2.AllowUserToDeleteRows = false;
            this.dgvTab2.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTab2.BackgroundColor = System.Drawing.Color.White;
            this.dgvTab2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTab2.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colOrg2,
            this.colCheck2,
            this.colDate2});
            this.dgvTab2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTab2.Location = new System.Drawing.Point(3, 3);
            this.dgvTab2.Name = "dgvTab2";
            this.dgvTab2.RowHeadersVisible = false;
            this.dgvTab2.Size = new System.Drawing.Size(513, 458);
            this.dgvTab2.TabIndex = 0;
            // 
            // colOrg2
            // 
            this.colOrg2.HeaderText = "Організація";
            this.colOrg2.Name = "colOrg2";
            this.colOrg2.ReadOnly = true;
            // 
            // colCheck2
            // 
            this.colCheck2.HeaderText = "Вик.";
            this.colCheck2.Name = "colCheck2";
            // 
            // colDate2
            // 
            this.colDate2.HeaderText = "Дата";
            this.colDate2.Name = "colDate2";
            this.colDate2.ReadOnly = true;
            // 
            // pageOther
            // 
            this.pageOther.Controls.Add(this.dgvTab3);
            this.pageOther.Location = new System.Drawing.Point(4, 22);
            this.pageOther.Name = "pageOther";
            this.pageOther.Padding = new System.Windows.Forms.Padding(3);
            this.pageOther.Size = new System.Drawing.Size(519, 464);
            this.pageOther.TabIndex = 2;
            this.pageOther.Text = "Інше";
            this.pageOther.UseVisualStyleBackColor = true;
            // 
            // dgvTab3
            // 
            this.dgvTab3.AllowUserToAddRows = false;
            this.dgvTab3.AllowUserToDeleteRows = false;
            this.dgvTab3.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTab3.BackgroundColor = System.Drawing.Color.White;
            this.dgvTab3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTab3.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colOrg3,
            this.colCheck3,
            this.colDate3});
            this.dgvTab3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTab3.Location = new System.Drawing.Point(3, 3);
            this.dgvTab3.Name = "dgvTab3";
            this.dgvTab3.RowHeadersVisible = false;
            this.dgvTab3.Size = new System.Drawing.Size(513, 458);
            this.dgvTab3.TabIndex = 0;
            // 
            // colOrg3
            // 
            this.colOrg3.HeaderText = "Організація";
            this.colOrg3.Name = "colOrg3";
            this.colOrg3.ReadOnly = true;
            // 
            // colCheck3
            // 
            this.colCheck3.HeaderText = "Вик.";
            this.colCheck3.Name = "colCheck3";
            // 
            // colDate3
            // 
            this.colDate3.HeaderText = "Дата";
            this.colDate3.Name = "colDate3";
            this.colDate3.ReadOnly = true;
            // 
            // chkTaskSelectAll
            // 
            this.chkTaskSelectAll.AutoSize = true;
            this.chkTaskSelectAll.Location = new System.Drawing.Point(900, 159);
            this.chkTaskSelectAll.Name = "chkTaskSelectAll";
            this.chkTaskSelectAll.Size = new System.Drawing.Size(89, 17);
            this.chkTaskSelectAll.TabIndex = 31;
            this.chkTaskSelectAll.Text = "Вибрати все";
            this.chkTaskSelectAll.UseVisualStyleBackColor = true;
            // 
            // page
            // 
            this.page.Controls.Add(this.lvLog);
            this.page.Location = new System.Drawing.Point(4, 22);
            this.page.Name = "page";
            this.page.Padding = new System.Windows.Forms.Padding(3);
            this.page.Size = new System.Drawing.Size(519, 464);
            this.page.TabIndex = 3;
            this.page.Text = "Інформація";
            this.page.UseVisualStyleBackColor = true;
            // 
            // lvFiles
            // 
            this.lvFiles.HideSelection = false;
            this.lvFiles.Location = new System.Drawing.Point(25, 155);
            this.lvFiles.Name = "lvFiles";
            this.lvFiles.Size = new System.Drawing.Size(464, 490);
            this.lvFiles.TabIndex = 3;
            this.lvFiles.UseCompatibleStateImageBehavior = false;
            // 
            // Form1
            // 
            this.AllowDrop = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1227, 657);
            this.Controls.Add(this.chkTaskSelectAll);
            this.Controls.Add(this.tabControl2);
            this.Controls.Add(this.lvFiles);
            this.Controls.Add(this.btnExtraOptions);
            this.Controls.Add(this.panelNavigation);
            this.Controls.Add(this.btnEditRules);
            this.Controls.Add(this.btnPrintAndSort);
            this.Controls.Add(this.chkSelectAllFiles);
            this.Controls.Add(this.btnDeleteSelectedFiles);
            this.Controls.Add(this.btnMoveToSubfolder);
            this.Controls.Add(this.btnOpenTarget);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.flowLayoutPanelFolders);
            this.Controls.Add(this.btnApplyChanges);
            this.Controls.Add(this.lvSourceFiles);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnSelectFolder);
            this.Controls.Add(this.txtTargetFolder);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "HELPER";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panelNavigation.ResumeLayout(false);
            this.tabControl2.ResumeLayout(false);
            this.page711.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTab1)).EndInit();
            this.page75tfd.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTab2)).EndInit();
            this.pageOther.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTab3)).EndInit();
            this.page.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnSelectFolder;
        private System.Windows.Forms.ListView lvLog;
        private System.Windows.Forms.CheckBox cbArchiveSource;
        private System.Windows.Forms.ListView lvSourceFiles;
        private System.Windows.Forms.Button btnApplyChanges;
        private System.Windows.Forms.TextBox txtTargetFolder;
        private System.Windows.Forms.RadioButton rbFileOperationNone;
        private System.Windows.Forms.RadioButton rbFileOperationCopy;
        private System.Windows.Forms.RadioButton rbFileOperationMove;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelFolders;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnOpenTarget;
        private System.Windows.Forms.Button btnMoveToSubfolder;
        private System.Windows.Forms.Button btnDeleteSelectedFiles;
        private System.Windows.Forms.CheckBox chkSelectAllFiles;
        private System.Windows.Forms.Button btnPrintAndSort;
        private System.Windows.Forms.Button btnEditRules;
        private System.Windows.Forms.Panel panelNavigation;
        private System.Windows.Forms.Button btnNavBack;
        private System.Windows.Forms.Label lblNavDate;
        private System.Windows.Forms.Button btnNavForward;
        private System.Windows.Forms.Button btnNavOpenSource;
        private System.Windows.Forms.Button btnNavOpenFile;
        private System.Windows.Forms.Button btnExtraOptions;

        private System.Windows.Forms.TabControl tabControl2;
        private System.Windows.Forms.TabPage page711;
        private System.Windows.Forms.DataGridView dgvTab1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOrg1;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colCheck1;

        private System.Windows.Forms.TabPage page75tfd;
        private System.Windows.Forms.DataGridView dgvTab2;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOrg2;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colCheck2;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDate2;

        private System.Windows.Forms.TabPage pageOther;
        private System.Windows.Forms.DataGridView dgvTab3;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOrg3;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colCheck3;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDate3; // 🚀 Оголошено колонку
        private System.Windows.Forms.CheckBox chkTaskSelectAll;
        private System.Windows.Forms.TabPage page;
        private System.Windows.Forms.ListView lvFiles;
    }
}