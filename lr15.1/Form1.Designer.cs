namespace lr15._1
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
            this.btnChooseColor = new System.Windows.Forms.Button();
            this.panelChooseColor = new System.Windows.Forms.Panel();
            this.btnChooseFont = new System.Windows.Forms.Button();
            this.txtChooseFont = new System.Windows.Forms.TextBox();
            this.btnChooseFile = new System.Windows.Forms.Button();
            this.txtChoseFile = new System.Windows.Forms.TextBox();
            this.btnChooseFolder = new System.Windows.Forms.Button();
            this.txtChooseFolder = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // btnChooseColor
            // 
            this.btnChooseColor.Location = new System.Drawing.Point(12, 12);
            this.btnChooseColor.Name = "btnChooseColor";
            this.btnChooseColor.Size = new System.Drawing.Size(136, 31);
            this.btnChooseColor.TabIndex = 0;
            this.btnChooseColor.Text = "Выбор цвета";
            this.btnChooseColor.UseVisualStyleBackColor = true;
            this.btnChooseColor.Click += new System.EventHandler(this.btnChooseColor_Click);
            // 
            // panelChooseColor
            // 
            this.panelChooseColor.Location = new System.Drawing.Point(179, 12);
            this.panelChooseColor.Name = "panelChooseColor";
            this.panelChooseColor.Size = new System.Drawing.Size(142, 31);
            this.panelChooseColor.TabIndex = 1;
            // 
            // btnChooseFont
            // 
            this.btnChooseFont.Location = new System.Drawing.Point(12, 65);
            this.btnChooseFont.Name = "btnChooseFont";
            this.btnChooseFont.Size = new System.Drawing.Size(136, 31);
            this.btnChooseFont.TabIndex = 2;
            this.btnChooseFont.Text = "Выбор шрифта";
            this.btnChooseFont.UseVisualStyleBackColor = true;
            this.btnChooseFont.Click += new System.EventHandler(this.btnChooseFont_Click);
            // 
            // txtChooseFont
            // 
            this.txtChooseFont.Location = new System.Drawing.Point(179, 76);
            this.txtChooseFont.Name = "txtChooseFont";
            this.txtChooseFont.Size = new System.Drawing.Size(234, 20);
            this.txtChooseFont.TabIndex = 3;
            this.txtChooseFont.Text = "Образец текста";
            // 
            // btnChooseFile
            // 
            this.btnChooseFile.Location = new System.Drawing.Point(12, 117);
            this.btnChooseFile.Name = "btnChooseFile";
            this.btnChooseFile.Size = new System.Drawing.Size(136, 31);
            this.btnChooseFile.TabIndex = 4;
            this.btnChooseFile.Text = "Выбор файла";
            this.btnChooseFile.UseVisualStyleBackColor = true;
            this.btnChooseFile.Click += new System.EventHandler(this.btnChooseFile_Click);
            // 
            // txtChoseFile
            // 
            this.txtChoseFile.Location = new System.Drawing.Point(179, 128);
            this.txtChoseFile.Name = "txtChoseFile";
            this.txtChoseFile.Size = new System.Drawing.Size(234, 20);
            this.txtChoseFile.TabIndex = 5;
            // 
            // btnChooseFolder
            // 
            this.btnChooseFolder.Location = new System.Drawing.Point(12, 173);
            this.btnChooseFolder.Name = "btnChooseFolder";
            this.btnChooseFolder.Size = new System.Drawing.Size(136, 31);
            this.btnChooseFolder.TabIndex = 6;
            this.btnChooseFolder.Text = "Выбор каталога";
            this.btnChooseFolder.UseVisualStyleBackColor = true;
            this.btnChooseFolder.Click += new System.EventHandler(this.btnChooseFolder_Click);
            // 
            // txtChooseFolder
            // 
            this.txtChooseFolder.Location = new System.Drawing.Point(179, 184);
            this.txtChooseFolder.Name = "txtChooseFolder";
            this.txtChooseFolder.Size = new System.Drawing.Size(234, 20);
            this.txtChooseFolder.TabIndex = 7;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txtChooseFolder);
            this.Controls.Add(this.btnChooseFolder);
            this.Controls.Add(this.txtChoseFile);
            this.Controls.Add(this.btnChooseFile);
            this.Controls.Add(this.txtChooseFont);
            this.Controls.Add(this.btnChooseFont);
            this.Controls.Add(this.panelChooseColor);
            this.Controls.Add(this.btnChooseColor);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnChooseColor;
        private System.Windows.Forms.Panel panelChooseColor;
        private System.Windows.Forms.Button btnChooseFont;
        private System.Windows.Forms.TextBox txtChooseFont;
        private System.Windows.Forms.Button btnChooseFile;
        private System.Windows.Forms.TextBox txtChoseFile;
        private System.Windows.Forms.Button btnChooseFolder;
        private System.Windows.Forms.TextBox txtChooseFolder;
    }
}


