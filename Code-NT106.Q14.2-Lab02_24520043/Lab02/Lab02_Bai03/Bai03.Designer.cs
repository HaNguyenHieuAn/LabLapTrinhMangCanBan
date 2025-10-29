namespace Lab02_Bai03
{
    partial class Bai03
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
            button_DocFileInput = new Button();
            button_GhiFileOutput = new Button();
            richTextBox_Input = new RichTextBox();
            richTextBox_Output = new RichTextBox();
            SuspendLayout();
            // 
            // button_DocFileInput
            // 
            button_DocFileInput.Location = new Point(126, 35);
            button_DocFileInput.Name = "button_DocFileInput";
            button_DocFileInput.Size = new Size(169, 69);
            button_DocFileInput.TabIndex = 0;
            button_DocFileInput.Text = "Đọc File input";
            button_DocFileInput.UseVisualStyleBackColor = true;
            button_DocFileInput.Click += button_DocFileInput_Click;
            // 
            // button_GhiFileOutput
            // 
            button_GhiFileOutput.Location = new Point(507, 35);
            button_GhiFileOutput.Name = "button_GhiFileOutput";
            button_GhiFileOutput.Size = new Size(169, 69);
            button_GhiFileOutput.TabIndex = 1;
            button_GhiFileOutput.Text = "GhiFileOutput";
            button_GhiFileOutput.UseVisualStyleBackColor = true;
            button_GhiFileOutput.Click += button_GhiFileOutput_Click;
            // 
            // richTextBox_Input
            // 
            richTextBox_Input.Location = new Point(30, 144);
            richTextBox_Input.Name = "richTextBox_Input";
            richTextBox_Input.Size = new Size(360, 281);
            richTextBox_Input.TabIndex = 2;
            richTextBox_Input.Text = "";
            richTextBox_Input.TextChanged += richTextBox_Input_TextChanged;
            // 
            // richTextBox_Output
            // 
            richTextBox_Output.Location = new Point(411, 144);
            richTextBox_Output.Name = "richTextBox_Output";
            richTextBox_Output.Size = new Size(360, 281);
            richTextBox_Output.TabIndex = 3;
            richTextBox_Output.Text = "";
            richTextBox_Output.TextChanged += richTextBox_Output_TextChanged;
            // 
            // Bai03
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(richTextBox_Output);
            Controls.Add(richTextBox_Input);
            Controls.Add(button_GhiFileOutput);
            Controls.Add(button_DocFileInput);
            Name = "Bai03";
            Text = "Bai03";
            Load += Bai03_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button button_DocFileInput;
        private Button button_GhiFileOutput;
        private RichTextBox richTextBox_Input;
        private RichTextBox richTextBox_Output;
    }
}
