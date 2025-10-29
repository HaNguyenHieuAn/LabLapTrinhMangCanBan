namespace Lab02_Bai05
{
    partial class Bai05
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
            button_Write = new Button();
            button2 = new Button();
            label_TenPhim = new Label();
            label_Gia = new Label();
            label_Phong = new Label();
            label_Ghe = new Label();
            label_Daban = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            textBox5 = new TextBox();
            richTextBox1 = new RichTextBox();
            button_Add = new Button();
            button_Clear = new Button();
            button_WriteInput = new Button();
            button_ReadInput = new Button();
            label_TongPhim = new Label();
            label_TongDaBan = new Label();
            label_TongCon = new Label();
            label_TongDoanhThu = new Label();
            progressBar_TienTrinh = new ProgressBar();
            button_Compute = new Button();
            button_Export = new Button();
            textBox_TongPhim = new TextBox();
            textBox_TongDaBan = new TextBox();
            textBox_TongCon = new TextBox();
            textBox_TongDoanhThu = new TextBox();
            SuspendLayout();
            // 
            // button_Write
            // 
            button_Write.Location = new Point(12, 12);
            button_Write.Name = "button_Write";
            button_Write.Size = new Size(192, 72);
            button_Write.TabIndex = 0;
            button_Write.Text = "Nhập";
            button_Write.UseVisualStyleBackColor = true;
            button_Write.Click += button_Write_Click;
            // 
            // button2
            // 
            button2.Location = new Point(679, 12);
            button2.Name = "button2";
            button2.Size = new Size(190, 72);
            button2.TabIndex = 1;
            button2.Text = "Thống kê/Xuất";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // label_TenPhim
            // 
            label_TenPhim.AutoSize = true;
            label_TenPhim.Location = new Point(26, 125);
            label_TenPhim.Name = "label_TenPhim";
            label_TenPhim.Size = new Size(39, 15);
            label_TenPhim.TabIndex = 2;
            label_TenPhim.Text = "Name";
            // 
            // label_Gia
            // 
            label_Gia.AutoSize = true;
            label_Gia.Location = new Point(26, 173);
            label_Gia.Name = "label_Gia";
            label_Gia.Size = new Size(33, 15);
            label_Gia.TabIndex = 3;
            label_Gia.Text = "Price";
            // 
            // label_Phong
            // 
            label_Phong.AutoSize = true;
            label_Phong.Location = new Point(26, 218);
            label_Phong.Name = "label_Phong";
            label_Phong.Size = new Size(39, 15);
            label_Phong.TabIndex = 4;
            label_Phong.Text = "Room";
            // 
            // label_Ghe
            // 
            label_Ghe.AutoSize = true;
            label_Ghe.Location = new Point(26, 257);
            label_Ghe.Name = "label_Ghe";
            label_Ghe.Size = new Size(29, 15);
            label_Ghe.TabIndex = 5;
            label_Ghe.Text = "Seat";
            // 
            // label_Daban
            // 
            label_Daban.AutoSize = true;
            label_Daban.Location = new Point(26, 302);
            label_Daban.Name = "label_Daban";
            label_Daban.Size = new Size(30, 15);
            label_Daban.TabIndex = 6;
            label_Daban.Text = "Sold";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(124, 124);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(168, 23);
            textBox1.TabIndex = 7;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(124, 167);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(168, 23);
            textBox2.TabIndex = 8;
            textBox2.TextChanged += textBox2_TextChanged;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(124, 210);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(168, 23);
            textBox3.TabIndex = 9;
            textBox3.TextChanged += textBox3_TextChanged;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(124, 254);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(168, 23);
            textBox4.TabIndex = 10;
            textBox4.TextChanged += textBox4_TextChanged;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(124, 299);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(168, 23);
            textBox5.TabIndex = 11;
            textBox5.TextChanged += textBox5_TextChanged;
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(318, 40);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(242, 282);
            richTextBox1.TabIndex = 12;
            richTextBox1.Text = "";
            richTextBox1.TextChanged += richTextBox1_TextChanged;
            // 
            // button_Add
            // 
            button_Add.Location = new Point(60, 362);
            button_Add.Name = "button_Add";
            button_Add.Size = new Size(89, 41);
            button_Add.TabIndex = 13;
            button_Add.Text = "Add";
            button_Add.UseVisualStyleBackColor = true;
            button_Add.Click += button_Add_Click;
            // 
            // button_Clear
            // 
            button_Clear.Location = new Point(187, 362);
            button_Clear.Name = "button_Clear";
            button_Clear.Size = new Size(89, 41);
            button_Clear.TabIndex = 14;
            button_Clear.Text = "Clear";
            button_Clear.UseVisualStyleBackColor = true;
            button_Clear.Click += button_Clear_Click;
            // 
            // button_WriteInput
            // 
            button_WriteInput.Location = new Point(318, 362);
            button_WriteInput.Name = "button_WriteInput";
            button_WriteInput.Size = new Size(89, 41);
            button_WriteInput.TabIndex = 15;
            button_WriteInput.Text = "Write input";
            button_WriteInput.UseVisualStyleBackColor = true;
            button_WriteInput.Click += button_WriteInput_Click;
            // 
            // button_ReadInput
            // 
            button_ReadInput.Location = new Point(455, 362);
            button_ReadInput.Name = "button_ReadInput";
            button_ReadInput.Size = new Size(89, 41);
            button_ReadInput.TabIndex = 16;
            button_ReadInput.Text = "Read input";
            button_ReadInput.UseVisualStyleBackColor = true;
            button_ReadInput.Click += button_ReadInput_Click;
            // 
            // label_TongPhim
            // 
            label_TongPhim.AutoSize = true;
            label_TongPhim.Location = new Point(588, 125);
            label_TongPhim.Name = "label_TongPhim";
            label_TongPhim.Size = new Size(59, 15);
            label_TongPhim.TabIndex = 17;
            label_TongPhim.Text = "Total Film";
            // 
            // label_TongDaBan
            // 
            label_TongDaBan.AutoSize = true;
            label_TongDaBan.Location = new Point(589, 170);
            label_TongDaBan.Name = "label_TongDaBan";
            label_TongDaBan.Size = new Size(59, 15);
            label_TongDaBan.TabIndex = 18;
            label_TongDaBan.Text = "Total Sold";
            // 
            // label_TongCon
            // 
            label_TongCon.AutoSize = true;
            label_TongCon.Location = new Point(589, 210);
            label_TongCon.Name = "label_TongCon";
            label_TongCon.Size = new Size(90, 15);
            label_TongCon.TabIndex = 19;
            label_TongCon.Text = "Total remaining";
            // 
            // label_TongDoanhThu
            // 
            label_TongDoanhThu.AutoSize = true;
            label_TongDoanhThu.Location = new Point(589, 254);
            label_TongDoanhThu.Name = "label_TongDoanhThu";
            label_TongDoanhThu.Size = new Size(78, 15);
            label_TongDoanhThu.TabIndex = 20;
            label_TongDoanhThu.Text = "Total revenue";
            // 
            // progressBar_TienTrinh
            // 
            progressBar_TienTrinh.Location = new Point(635, 375);
            progressBar_TienTrinh.Name = "progressBar_TienTrinh";
            progressBar_TienTrinh.Size = new Size(216, 28);
            progressBar_TienTrinh.TabIndex = 21;
            progressBar_TienTrinh.Click += progressBar_TienTrinh_Click;
            // 
            // button_Compute
            // 
            button_Compute.Location = new Point(653, 315);
            button_Compute.Name = "button_Compute";
            button_Compute.Size = new Size(95, 36);
            button_Compute.TabIndex = 22;
            button_Compute.Text = "Compute";
            button_Compute.UseVisualStyleBackColor = true;
            button_Compute.Click += button_Compute_Click;
            // 
            // button_Export
            // 
            button_Export.Location = new Point(759, 315);
            button_Export.Name = "button_Export";
            button_Export.Size = new Size(95, 36);
            button_Export.TabIndex = 23;
            button_Export.Text = "Export";
            button_Export.UseVisualStyleBackColor = true;
            button_Export.Click += button_Export_Click;
            // 
            // textBox_TongPhim
            // 
            textBox_TongPhim.Location = new Point(702, 117);
            textBox_TongPhim.Name = "textBox_TongPhim";
            textBox_TongPhim.Size = new Size(152, 23);
            textBox_TongPhim.TabIndex = 24;
            textBox_TongPhim.TextChanged += textBox_TongPhim_TextChanged;
            // 
            // textBox_TongDaBan
            // 
            textBox_TongDaBan.Location = new Point(702, 165);
            textBox_TongDaBan.Name = "textBox_TongDaBan";
            textBox_TongDaBan.Size = new Size(152, 23);
            textBox_TongDaBan.TabIndex = 25;
            textBox_TongDaBan.TextChanged += textBox_TongDaBan_TextChanged;
            // 
            // textBox_TongCon
            // 
            textBox_TongCon.Location = new Point(702, 207);
            textBox_TongCon.Name = "textBox_TongCon";
            textBox_TongCon.Size = new Size(152, 23);
            textBox_TongCon.TabIndex = 26;
            textBox_TongCon.TextChanged += textBox_TongCon_TextChanged;
            // 
            // textBox_TongDoanhThu
            // 
            textBox_TongDoanhThu.Location = new Point(702, 249);
            textBox_TongDoanhThu.Name = "textBox_TongDoanhThu";
            textBox_TongDoanhThu.Size = new Size(152, 23);
            textBox_TongDoanhThu.TabIndex = 27;
            textBox_TongDoanhThu.TextChanged += textBox_TongDoanhThu_TextChanged;
            // 
            // Bai05
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(881, 457);
            Controls.Add(textBox_TongDoanhThu);
            Controls.Add(textBox_TongCon);
            Controls.Add(textBox_TongDaBan);
            Controls.Add(textBox_TongPhim);
            Controls.Add(button_Export);
            Controls.Add(button_Compute);
            Controls.Add(progressBar_TienTrinh);
            Controls.Add(label_TongDoanhThu);
            Controls.Add(label_TongCon);
            Controls.Add(label_TongDaBan);
            Controls.Add(label_TongPhim);
            Controls.Add(button_ReadInput);
            Controls.Add(button_WriteInput);
            Controls.Add(button_Clear);
            Controls.Add(button_Add);
            Controls.Add(richTextBox1);
            Controls.Add(textBox5);
            Controls.Add(textBox4);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(label_Daban);
            Controls.Add(label_Ghe);
            Controls.Add(label_Phong);
            Controls.Add(label_Gia);
            Controls.Add(label_TenPhim);
            Controls.Add(button2);
            Controls.Add(button_Write);
            Name = "Bai05";
            Text = "Bai05";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button_Write;
        private Button button2;
        private Label label_TenPhim;
        private Label label_Gia;
        private Label label_Phong;
        private Label label_Ghe;
        private Label label_Daban;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox textBox4;
        private TextBox textBox5;
        private RichTextBox richTextBox1;
        private Button button_Add;
        private Button button_Clear;
        private Button button_WriteInput;
        private Button button_ReadInput;
        private Label label_TongPhim;
        private Label label_TongDaBan;
        private Label label_TongCon;
        private Label label_TongDoanhThu;
        private ProgressBar progressBar_TienTrinh;
        private Button button_Compute;
        private Button button_Export;
        private TextBox textBox_TongPhim;
        private TextBox textBox_TongDaBan;
        private TextBox textBox_TongCon;
        private TextBox textBox_TongDoanhThu;
    }
}
