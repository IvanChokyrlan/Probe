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
            this.archiveWatcher = new System.IO.FileSystemWatcher();
            this.txtTargetFolder = new System.Windows.Forms.TextBox();
            this.btnSelectFolder = new System.Windows.Forms.Button();
            this.lvFiles = new System.Windows.Forms.ListView();
            this.lvLog = new System.Windows.Forms.ListView();
            this.btnSelectInputFolder = new System.Windows.Forms.Button();
            this.txtInputFolder = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.archiveWatcher)).BeginInit();
            this.SuspendLayout();
            // 
            // archiveWatcher
            // 
            this.archiveWatcher.EnableRaisingEvents = true;
            this.archiveWatcher.Filter = "*.zip";
            this.archiveWatcher.SynchronizingObject = this;
            // 
            // txtTargetFolder
            // 
            this.txtTargetFolder.Location = new System.Drawing.Point(457, 29);
            this.txtTargetFolder.Name = "txtTargetFolder";
            this.txtTargetFolder.Size = new System.Drawing.Size(292, 20);
            this.txtTargetFolder.TabIndex = 1;
            // 
            // btnSelectFolder
            // 
            this.btnSelectFolder.Location = new System.Drawing.Point(541, 55);
            this.btnSelectFolder.Name = "btnSelectFolder";
            this.btnSelectFolder.Size = new System.Drawing.Size(75, 23);
            this.btnSelectFolder.TabIndex = 2;
            this.btnSelectFolder.Text = "button1";
            this.btnSelectFolder.UseVisualStyleBackColor = true;
            this.btnSelectFolder.Click += new System.EventHandler(this.btnSelectFolder_Click);
            // 
            // lvFiles
            // 
            this.lvFiles.HideSelection = false;
            this.lvFiles.Location = new System.Drawing.Point(38, 73);
            this.lvFiles.Name = "lvFiles";
            this.lvFiles.Size = new System.Drawing.Size(226, 220);
            this.lvFiles.TabIndex = 3;
            this.lvFiles.UseCompatibleStateImageBehavior = false;
            // 
            // lvLog
            // 
            this.lvLog.HideSelection = false;
            this.lvLog.Location = new System.Drawing.Point(270, 256);
            this.lvLog.Name = "lvLog";
            this.lvLog.Size = new System.Drawing.Size(502, 154);
            this.lvLog.TabIndex = 4;
            this.lvLog.UseCompatibleStateImageBehavior = false;
            // 
            // btnSelectInputFolder
            // 
            this.btnSelectInputFolder.Location = new System.Drawing.Point(541, 138);
            this.btnSelectInputFolder.Name = "btnSelectInputFolder";
            this.btnSelectInputFolder.Size = new System.Drawing.Size(75, 23);
            this.btnSelectInputFolder.TabIndex = 6;
            this.btnSelectInputFolder.Text = "button1";
            this.btnSelectInputFolder.UseVisualStyleBackColor = true;
            // 
            // txtInputFolder
            // 
            this.txtInputFolder.Location = new System.Drawing.Point(457, 112);
            this.txtInputFolder.Name = "txtInputFolder";
            this.txtInputFolder.Size = new System.Drawing.Size(292, 20);
            this.txtInputFolder.TabIndex = 5;
            // 
            // Form1
            // 
            this.AllowDrop = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnSelectInputFolder);
            this.Controls.Add(this.txtInputFolder);
            this.Controls.Add(this.lvLog);
            this.Controls.Add(this.lvFiles);
            this.Controls.Add(this.btnSelectFolder);
            this.Controls.Add(this.txtTargetFolder);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.archiveWatcher)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.IO.FileSystemWatcher archiveWatcher;
        private System.Windows.Forms.Button btnSelectFolder;
        private System.Windows.Forms.TextBox txtTargetFolder;
        private System.Windows.Forms.ListView lvFiles;
        private System.Windows.Forms.ListView lvLog;
        private System.Windows.Forms.Button btnSelectInputFolder;
        private System.Windows.Forms.TextBox txtInputFolder;
    }
}

