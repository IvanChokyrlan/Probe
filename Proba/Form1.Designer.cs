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
            this.txtTargetFolder = new System.Windows.Forms.TextBox();
            this.btnSelectFolder = new System.Windows.Forms.Button();
            this.lvFiles = new System.Windows.Forms.ListView();
            this.lvLog = new System.Windows.Forms.ListView();
            this.rbFileOperationMove = new System.Windows.Forms.RadioButton();
            this.rbFileOperationCopy = new System.Windows.Forms.RadioButton();
            this.rbFileOperationNone = new System.Windows.Forms.RadioButton();
            this.panel1 = new System.Windows.Forms.Panel();
            this.cbArchiveSource = new System.Windows.Forms.CheckBox();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtTargetFolder
            // 
            this.txtTargetFolder.Location = new System.Drawing.Point(125, 15);
            this.txtTargetFolder.Name = "txtTargetFolder";
            this.txtTargetFolder.Size = new System.Drawing.Size(727, 20);
            this.txtTargetFolder.TabIndex = 1;
            // 
            // btnSelectFolder
            // 
            this.btnSelectFolder.Location = new System.Drawing.Point(25, 12);
            this.btnSelectFolder.Name = "btnSelectFolder";
            this.btnSelectFolder.Size = new System.Drawing.Size(75, 23);
            this.btnSelectFolder.TabIndex = 2;
            this.btnSelectFolder.Text = "Папка";
            this.btnSelectFolder.UseVisualStyleBackColor = true;
            this.btnSelectFolder.Click += new System.EventHandler(this.btnSelectFolder_Click);
            // 
            // lvFiles
            // 
            this.lvFiles.HideSelection = false;
            this.lvFiles.Location = new System.Drawing.Point(25, 79);
            this.lvFiles.Name = "lvFiles";
            this.lvFiles.Size = new System.Drawing.Size(485, 556);
            this.lvFiles.TabIndex = 3;
            this.lvFiles.UseCompatibleStateImageBehavior = false;
            // 
            // lvLog
            // 
            this.lvLog.HideSelection = false;
            this.lvLog.Location = new System.Drawing.Point(529, 79);
            this.lvLog.Name = "lvLog";
            this.lvLog.Size = new System.Drawing.Size(522, 556);
            this.lvLog.TabIndex = 4;
            this.lvLog.UseCompatibleStateImageBehavior = false;
            // 
            // rbFileOperationMove
            // 
            this.rbFileOperationMove.AutoSize = true;
            this.rbFileOperationMove.Checked = true;
            this.rbFileOperationMove.Location = new System.Drawing.Point(12, 4);
            this.rbFileOperationMove.Name = "rbFileOperationMove";
            this.rbFileOperationMove.Size = new System.Drawing.Size(114, 17);
            this.rbFileOperationMove.TabIndex = 5;
            this.rbFileOperationMove.TabStop = true;
            this.rbFileOperationMove.Text = "FileOperationMove";
            this.rbFileOperationMove.UseVisualStyleBackColor = true;
            // 
            // rbFileOperationCopy
            // 
            this.rbFileOperationCopy.AutoSize = true;
            this.rbFileOperationCopy.Location = new System.Drawing.Point(132, 4);
            this.rbFileOperationCopy.Name = "rbFileOperationCopy";
            this.rbFileOperationCopy.Size = new System.Drawing.Size(111, 17);
            this.rbFileOperationCopy.TabIndex = 6;
            this.rbFileOperationCopy.Text = "FileOperationCopy";
            this.rbFileOperationCopy.UseVisualStyleBackColor = true;
            // 
            // rbFileOperationNone
            // 
            this.rbFileOperationNone.AutoSize = true;
            this.rbFileOperationNone.Location = new System.Drawing.Point(249, 4);
            this.rbFileOperationNone.Name = "rbFileOperationNone";
            this.rbFileOperationNone.Size = new System.Drawing.Size(113, 17);
            this.rbFileOperationNone.TabIndex = 7;
            this.rbFileOperationNone.Text = "FileOperationNone";
            this.rbFileOperationNone.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.rbFileOperationMove);
            this.panel1.Controls.Add(this.rbFileOperationCopy);
            this.panel1.Controls.Add(this.rbFileOperationNone);
            this.panel1.Location = new System.Drawing.Point(25, 45);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(725, 28);
            this.panel1.TabIndex = 11;
            // 
            // cbArchiveSource
            // 
            this.cbArchiveSource.AutoSize = true;
            this.cbArchiveSource.Checked = true;
            this.cbArchiveSource.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbArchiveSource.Location = new System.Drawing.Point(756, 49);
            this.cbArchiveSource.Name = "cbArchiveSource";
            this.cbArchiveSource.Size = new System.Drawing.Size(96, 17);
            this.cbArchiveSource.TabIndex = 13;
            this.cbArchiveSource.Text = "ArchiveSource";
            this.cbArchiveSource.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AllowDrop = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1063, 657);
            this.Controls.Add(this.cbArchiveSource);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.lvLog);
            this.Controls.Add(this.lvFiles);
            this.Controls.Add(this.btnSelectFolder);
            this.Controls.Add(this.txtTargetFolder);
            this.Name = "Form1";
            this.Text = "Form1";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnSelectFolder;
        private System.Windows.Forms.TextBox txtTargetFolder;
        private System.Windows.Forms.ListView lvFiles;
        private System.Windows.Forms.ListView lvLog;
        private System.Windows.Forms.RadioButton rbFileOperationMove;
        private System.Windows.Forms.RadioButton rbFileOperationCopy;
        private System.Windows.Forms.RadioButton rbFileOperationNone;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.CheckBox cbArchiveSource;
    }
}

