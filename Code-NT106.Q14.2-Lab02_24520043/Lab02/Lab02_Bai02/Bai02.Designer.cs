namespace Lab02_Bai02
{
    partial class Bai02
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            button_ReadFile = new Button();
            richTextBox_NoiDung = new RichTextBox();
            label_FileName = new Label();
            label_Size = new Label();
            label_URL = new Label();
            label_LineCount = new Label();
            label_WordsCount = new Label();
            label_CharacterCount = new Label();
            button_Exit = new Button();
            richTextBox_FileName = new RichTextBox();
            richTextBox_Size = new RichTextBox();
            richTextBox_CharacterCount = new RichTextBox();
            richTextBox_WordsCount = new RichTextBox();
            richTextBox_LineCount = new RichTextBox();
            richTextBox_URL = new RichTextBox();
            SuspendLayout();
            // 
            // button_ReadFile
            // 
            button_ReadFile.Location = new Point(89, 12);
            button_ReadFile.Name = "button_ReadFile";
            button_ReadFile.Size = new Size(155, 49);
            button_ReadFile.TabIndex = 0;
            button_ReadFile.Text = "Read from File";
            button_ReadFile.UseVisualStyleBackColor = true;
            button_ReadFile.Click += button_ReadFile_Click;
            // 
            // richTextBox_NoiDung
            // 
            richTextBox_NoiDung.Dock = DockStyle.Right;
            richTextBox_NoiDung.Location = new Point(328, 0);
            richTextBox_NoiDung.Name = "richTextBox_NoiDung";
            richTextBox_NoiDung.Size = new Size(472, 450);
            richTextBox_NoiDung.TabIndex = 1;
            richTextBox_NoiDung.Text = "";
            // 
            // label_FileName
            // 
            label_FileName.AutoSize = true;
            label_FileName.Location = new Point(12, 111);
            label_FileName.Name = "label_FileName";
            label_FileName.Size = new Size(58, 15);
            label_FileName.TabIndex = 2;
            label_FileName.Text = "File name";
            // 
            // label_Size
            // 
            label_Size.AutoSize = true;
            label_Size.Location = new Point(12, 147);
            label_Size.Name = "label_Size";
            label_Size.Size = new Size(27, 15);
            label_Size.TabIndex = 3;
            label_Size.Text = "Size";
            // 
            // label_URL
            // 
            label_URL.AutoSize = true;
            label_URL.Location = new Point(12, 188);
            label_URL.Name = "label_URL";
            label_URL.Size = new Size(28, 15);
            label_URL.TabIndex = 4;
            label_URL.Text = "URL";
            // 
            // label_LineCount
            // 
            label_LineCount.AutoSize = true;
            label_LineCount.Location = new Point(12, 229);
            label_LineCount.Name = "label_LineCount";
            label_LineCount.Size = new Size(63, 15);
            label_LineCount.TabIndex = 5;
            label_LineCount.Text = "Line count";
            // 
            // label_WordsCount
            // 
            label_WordsCount.AutoSize = true;
            label_WordsCount.Location = new Point(12, 271);
            label_WordsCount.Name = "label_WordsCount";
            label_WordsCount.Size = new Size(75, 15);
            label_WordsCount.TabIndex = 6;
            label_WordsCount.Text = "Words count";
            label_WordsCount.Click += label_WordsCount_Click;
            // 
            // label_CharacterCount
            // 
            label_CharacterCount.AutoSize = true;
            label_CharacterCount.Location = new Point(12, 311);
            label_CharacterCount.Name = "label_CharacterCount";
            label_CharacterCount.Size = new Size(92, 15);
            label_CharacterCount.TabIndex = 7;
            label_CharacterCount.Text = "Character count";
            // 
            // button_Exit
            // 
            button_Exit.Location = new Point(89, 389);
            button_Exit.Name = "button_Exit";
            button_Exit.Size = new Size(155, 49);
            button_Exit.TabIndex = 8;
            button_Exit.Text = "Exit";
            button_Exit.UseVisualStyleBackColor = true;
            button_Exit.Click += button_Exit_Click;
            // 
            // richTextBox_FileName
            // 
            richTextBox_FileName.Location = new Point(120, 99);
            richTextBox_FileName.Name = "richTextBox_FileName";
            richTextBox_FileName.Size = new Size(202, 27);
            richTextBox_FileName.TabIndex = 9;
            richTextBox_FileName.Text = "";
            // 
            // richTextBox_Size
            // 
            richTextBox_Size.Location = new Point(120, 135);
            richTextBox_Size.Name = "richTextBox_Size";
            richTextBox_Size.Size = new Size(202, 27);
            richTextBox_Size.TabIndex = 10;
            richTextBox_Size.Text = "";
            // 
            // richTextBox_CharacterCount
            // 
            richTextBox_CharacterCount.Location = new Point(120, 299);
            richTextBox_CharacterCount.Name = "richTextBox_CharacterCount";
            richTextBox_CharacterCount.Size = new Size(202, 27);
            richTextBox_CharacterCount.TabIndex = 11;
            richTextBox_CharacterCount.Text = "";
            // 
            // richTextBox_WordsCount
            // 
            richTextBox_WordsCount.Location = new Point(120, 259);
            richTextBox_WordsCount.Name = "richTextBox_WordsCount";
            richTextBox_WordsCount.Size = new Size(202, 27);
            richTextBox_WordsCount.TabIndex = 12;
            richTextBox_WordsCount.Text = "";
            // 
            // richTextBox_LineCount
            // 
            richTextBox_LineCount.Location = new Point(120, 217);
            richTextBox_LineCount.Name = "richTextBox_LineCount";
            richTextBox_LineCount.Size = new Size(202, 27);
            richTextBox_LineCount.TabIndex = 13;
            richTextBox_LineCount.Text = "";
            // 
            // richTextBox_URL
            // 
            richTextBox_URL.Location = new Point(120, 176);
            richTextBox_URL.Name = "richTextBox_URL";
            richTextBox_URL.Size = new Size(202, 27);
            richTextBox_URL.TabIndex = 14;
            richTextBox_URL.Text = "";
            // 
            // Bai02
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(richTextBox_URL);
            Controls.Add(richTextBox_LineCount);
            Controls.Add(richTextBox_WordsCount);
            Controls.Add(richTextBox_CharacterCount);
            Controls.Add(richTextBox_Size);
            Controls.Add(richTextBox_FileName);
            Controls.Add(button_Exit);
            Controls.Add(label_CharacterCount);
            Controls.Add(label_WordsCount);
            Controls.Add(label_LineCount);
            Controls.Add(label_URL);
            Controls.Add(label_Size);
            Controls.Add(label_FileName);
            Controls.Add(richTextBox_NoiDung);
            Controls.Add(button_ReadFile);
            Name = "Bai02";
            Text = "Bai02";
            Load += Bai02_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button_ReadFile;
        private RichTextBox richTextBox_NoiDung;
        private Label label_FileName;
        private Label label_Size;
        private Label label_URL;
        private Label label_LineCount;
        private Label label_WordsCount;
        private Label label_CharacterCount;
        private Button button_Exit;
        private RichTextBox richTextBox_FileName;
        private RichTextBox richTextBox_Size;
        private RichTextBox richTextBox_CharacterCount;
        private RichTextBox richTextBox_WordsCount;
        private RichTextBox richTextBox_LineCount;
        private RichTextBox richTextBox_URL;
    }
}
