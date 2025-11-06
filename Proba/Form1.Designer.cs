namespace Proba
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.btnSelectFolder = new System.Windows.Forms.Button();
            this.lvFiles = new System.Windows.Forms.ListView();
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
            this.panel1.SuspendLayout();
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
            // lvFiles
            // 
            this.lvFiles.HideSelection = false;
            this.lvFiles.Location = new System.Drawing.Point(25, 136);
            this.lvFiles.Name = "lvFiles";
            this.lvFiles.Size = new System.Drawing.Size(464, 499);
            this.lvFiles.TabIndex = 3;
            this.lvFiles.UseCompatibleStateImageBehavior = false;
            // 
            // lvLog
            // 
            this.lvLog.HideSelection = false;
            this.lvLog.Location = new System.Drawing.Point(693, 136);
            this.lvLog.Name = "lvLog";
            this.lvLog.Size = new System.Drawing.Size(522, 499);
            this.lvLog.TabIndex = 4;
            this.lvLog.UseCompatibleStateImageBehavior = false;
            // 
            // cbArchiveSource
            // 
            this.cbArchiveSource.AutoSize = true;
            this.cbArchiveSource.Checked = true;
            this.cbArchiveSource.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbArchiveSource.Location = new System.Drawing.Point(1086, 12);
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
            this.lvSourceFiles.Location = new System.Drawing.Point(495, 156);
            this.lvSourceFiles.Name = "lvSourceFiles";
            this.lvSourceFiles.Size = new System.Drawing.Size(192, 335);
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
            this.txtTargetFolder.Size = new System.Drawing.Size(452, 20);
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
            this.panel1.Location = new System.Drawing.Point(25, 45);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(290, 28);
            this.panel1.TabIndex = 11;
            // 
            // flowLayoutPanelFolders
            // 
            this.flowLayoutPanelFolders.Location = new System.Drawing.Point(25, 79);
            this.flowLayoutPanelFolders.Name = "flowLayoutPanelFolders";
            this.flowLayoutPanelFolders.Size = new System.Drawing.Size(1190, 51);
            this.flowLayoutPanelFolders.TabIndex = 18;
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(590, 13);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(75, 23);
            this.btnRefresh.TabIndex = 19;
            this.btnRefresh.Text = "Оновити";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnOpenTarget
            // 
            this.btnOpenTarget.Location = new System.Drawing.Point(671, 13);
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
            this.chkSelectAllFiles.Location = new System.Drawing.Point(495, 136);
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
            // Form1
            // 
            this.AllowDrop = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1227, 657);
            this.Controls.Add(this.btnPrintAndSort);
            this.Controls.Add(this.chkSelectAllFiles);
            this.Controls.Add(this.btnDeleteSelectedFiles);
            this.Controls.Add(this.btnMoveToSubfolder);
            this.Controls.Add(this.btnOpenTarget);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.flowLayoutPanelFolders);
            this.Controls.Add(this.btnApplyChanges);
            this.Controls.Add(this.lvSourceFiles);
            this.Controls.Add(this.cbArchiveSource);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.lvLog);
            this.Controls.Add(this.lvFiles);
            this.Controls.Add(this.btnSelectFolder);
            this.Controls.Add(this.txtTargetFolder);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "HELPER";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnSelectFolder;
        private System.Windows.Forms.ListView lvFiles;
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
    }
}

