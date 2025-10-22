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
            this.lstArchives = new System.Windows.Forms.ListBox();
            ((System.ComponentModel.ISupportInitialize)(this.archiveWatcher)).BeginInit();
            this.SuspendLayout();
            // 
            // archiveWatcher
            // 
            this.archiveWatcher.EnableRaisingEvents = true;
            this.archiveWatcher.Filter = "*.zip";
            this.archiveWatcher.Path = "D:\\Users\\Ivan\\Desktop\\дроч";
            this.archiveWatcher.SynchronizingObject = this;
            this.archiveWatcher.Created += new System.IO.FileSystemEventHandler(this.archiveWatcher_Created);
            // 
            // lstArchives
            // 
            this.lstArchives.FormattingEnabled = true;
            this.lstArchives.Location = new System.Drawing.Point(257, 155);
            this.lstArchives.Name = "lstArchives";
            this.lstArchives.Size = new System.Drawing.Size(516, 173);
            this.lstArchives.TabIndex = 0;
            // 
            // Form1
            // 
            this.AllowDrop = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lstArchives);
            this.Name = "Form1";
            this.Text = "Form1";
            this.DragDrop += new System.Windows.Forms.DragEventHandler(this.Form1_DragDrop);
            this.DragEnter += new System.Windows.Forms.DragEventHandler(this.Form1_DragEnter);
            ((System.ComponentModel.ISupportInitialize)(this.archiveWatcher)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.IO.FileSystemWatcher archiveWatcher;
        private System.Windows.Forms.ListBox lstArchives;
    }
}

