namespace Lab02_Bai01
{
    partial class Bai01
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
            richTextBox_NoiDung = new RichTextBox();
            button_Doc = new Button();
            button_Ghi = new Button();
            SuspendLayout();
            // 
            // richTextBox_NoiDung
            // 
            richTextBox_NoiDung.Dock = DockStyle.Right;
            richTextBox_NoiDung.Location = new Point(342, 0);
            richTextBox_NoiDung.Name = "richTextBox_NoiDung";
            richTextBox_NoiDung.Size = new Size(458, 450);
            richTextBox_NoiDung.TabIndex = 0;
            richTextBox_NoiDung.Text = "";
            // 
            // button_Doc
            // 
            button_Doc.Location = new Point(82, 35);
            button_Doc.Name = "button_Doc";
            button_Doc.Size = new Size(165, 75);
            button_Doc.TabIndex = 1;
            button_Doc.Text = "Đọc File";
            button_Doc.UseVisualStyleBackColor = true;
            button_Doc.Click += button_Doc_Click;
            // 
            // button_Ghi
            // 
            button_Ghi.Location = new Point(82, 149);
            button_Ghi.Name = "button_Ghi";
            button_Ghi.Size = new Size(165, 75);
            button_Ghi.TabIndex = 2;
            button_Ghi.Text = "Ghi File";
            button_Ghi.UseVisualStyleBackColor = true;
            button_Ghi.Click += button_Ghi_Click;
            // 
            // Bai01
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button_Ghi);
            Controls.Add(button_Doc);
            Controls.Add(richTextBox_NoiDung);
            Name = "Bai01";
            Text = "Bai01";
            ResumeLayout(false);
        }

        #endregion

        private RichTextBox richTextBox_NoiDung;
        private Button button_Doc;
        private Button button_Ghi;
    }
}
