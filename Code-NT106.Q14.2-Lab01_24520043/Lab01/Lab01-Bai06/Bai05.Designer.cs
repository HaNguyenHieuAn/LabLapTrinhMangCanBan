namespace Lab01_Bai06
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
            labelHeading = new Label();
            labelSoNguyenA = new Label();
            labelSoNguyenB = new Label();
            textBoxSoNguyenA = new TextBox();
            textBoxSoNguyenB = new TextBox();
            comboBoxCachTinh = new ComboBox();
            buttonThoat = new Button();
            buttonXoa = new Button();
            buttonTinhGT = new Button();
            labelKq = new Label();
            labelKetQua = new Label();
            SuspendLayout();
            // 
            // labelHeading
            // 
            labelHeading.AllowDrop = true;
            labelHeading.AutoSize = true;
            labelHeading.BackColor = Color.FromArgb(255, 192, 128);
            labelHeading.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 163);
            labelHeading.Location = new Point(282, 0);
            labelHeading.Name = "labelHeading";
            labelHeading.Size = new Size(204, 30);
            labelHeading.TabIndex = 8;
            labelHeading.Text = "TÍNH TOÁN A VÀ B";
            labelHeading.Click += labelHeading_Click;
            // 
            // labelSoNguyenA
            // 
            labelSoNguyenA.AutoSize = true;
            labelSoNguyenA.BackColor = Color.OldLace;
            labelSoNguyenA.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 163);
            labelSoNguyenA.Location = new Point(23, 50);
            labelSoNguyenA.Name = "labelSoNguyenA";
            labelSoNguyenA.Size = new Size(137, 30);
            labelSoNguyenA.TabIndex = 9;
            labelSoNguyenA.Text = "Số nguyên A:";
            labelSoNguyenA.Click += labelSoNguyenA_Click;
            // 
            // labelSoNguyenB
            // 
            labelSoNguyenB.AutoSize = true;
            labelSoNguyenB.BackColor = Color.OldLace;
            labelSoNguyenB.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 163);
            labelSoNguyenB.Location = new Point(24, 96);
            labelSoNguyenB.Name = "labelSoNguyenB";
            labelSoNguyenB.Size = new Size(136, 30);
            labelSoNguyenB.TabIndex = 10;
            labelSoNguyenB.Text = "Số nguyên B:";
            labelSoNguyenB.Click += labelSoNguyenB_Click;
            // 
            // textBoxSoNguyenA
            // 
            textBoxSoNguyenA.AcceptsTab = true;
            textBoxSoNguyenA.BorderStyle = BorderStyle.None;
            textBoxSoNguyenA.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 163);
            textBoxSoNguyenA.Location = new Point(163, 54);
            textBoxSoNguyenA.Name = "textBoxSoNguyenA";
            textBoxSoNguyenA.Size = new Size(177, 26);
            textBoxSoNguyenA.TabIndex = 11;
            textBoxSoNguyenA.TextChanged += textBoxSoNguyenA_TextChanged;
            // 
            // textBoxSoNguyenB
            // 
            textBoxSoNguyenB.AcceptsTab = true;
            textBoxSoNguyenB.BorderStyle = BorderStyle.None;
            textBoxSoNguyenB.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 163);
            textBoxSoNguyenB.Location = new Point(166, 100);
            textBoxSoNguyenB.Name = "textBoxSoNguyenB";
            textBoxSoNguyenB.Size = new Size(177, 26);
            textBoxSoNguyenB.TabIndex = 12;
            textBoxSoNguyenB.TextChanged += textBoxSoNguyenB_TextChanged;
            // 
            // comboBoxCachTinh
            // 
            comboBoxCachTinh.FormattingEnabled = true;
            comboBoxCachTinh.Location = new Point(166, 144);
            comboBoxCachTinh.Name = "comboBoxCachTinh";
            comboBoxCachTinh.Size = new Size(140, 23);
            comboBoxCachTinh.TabIndex = 13;
            comboBoxCachTinh.SelectedIndexChanged += comboBoxCachTinh_SelectedIndexChanged;
            // 
            // buttonThoat
            // 
            buttonThoat.BackColor = Color.NavajoWhite;
            buttonThoat.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 163);
            buttonThoat.Location = new Point(205, 340);
            buttonThoat.Name = "buttonThoat";
            buttonThoat.Size = new Size(146, 50);
            buttonThoat.TabIndex = 16;
            buttonThoat.Text = "Thoát";
            buttonThoat.UseVisualStyleBackColor = false;
            buttonThoat.Click += buttonThoat_Click;
            // 
            // buttonXoa
            // 
            buttonXoa.BackColor = Color.NavajoWhite;
            buttonXoa.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 163);
            buttonXoa.Location = new Point(24, 340);
            buttonXoa.Name = "buttonXoa";
            buttonXoa.Size = new Size(146, 50);
            buttonXoa.TabIndex = 15;
            buttonXoa.Text = "Xóa";
            buttonXoa.UseVisualStyleBackColor = false;
            buttonXoa.Click += buttonXoa_Click;
            // 
            // buttonTinhGT
            // 
            buttonTinhGT.BackColor = Color.NavajoWhite;
            buttonTinhGT.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 163);
            buttonTinhGT.Location = new Point(166, 195);
            buttonTinhGT.Name = "buttonTinhGT";
            buttonTinhGT.Size = new Size(185, 50);
            buttonTinhGT.TabIndex = 14;
            buttonTinhGT.Text = "Tính các giá trị";
            buttonTinhGT.UseVisualStyleBackColor = false;
            buttonTinhGT.Click += buttonTinhGT_Click;
            // 
            // labelKq
            // 
            labelKq.BackColor = Color.Tan;
            labelKq.Location = new Point(493, 83);
            labelKq.Name = "labelKq";
            labelKq.Size = new Size(256, 296);
            labelKq.TabIndex = 17;
            labelKq.Click += labelKq_Click;
            // 
            // labelKetQua
            // 
            labelKetQua.AutoSize = true;
            labelKetQua.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelKetQua.Location = new Point(493, 50);
            labelKetQua.Name = "labelKetQua";
            labelKetQua.Size = new Size(95, 30);
            labelKetQua.TabIndex = 18;
            labelKetQua.Text = "Kết quả:";
            labelKetQua.Click += labelKetQua_Click;
            // 
            // Bai05
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.OldLace;
            ClientSize = new Size(784, 411);
            Controls.Add(labelKetQua);
            Controls.Add(labelKq);
            Controls.Add(buttonThoat);
            Controls.Add(buttonXoa);
            Controls.Add(buttonTinhGT);
            Controls.Add(comboBoxCachTinh);
            Controls.Add(textBoxSoNguyenB);
            Controls.Add(textBoxSoNguyenA);
            Controls.Add(labelSoNguyenB);
            Controls.Add(labelSoNguyenA);
            Controls.Add(labelHeading);
            Name = "Bai05";
            Text = "Bai05";
            Load += Bai05_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelHeading;
        private Label labelSoNguyenA;
        private Label labelSoNguyenB;
        private TextBox textBoxSoNguyenA;
        private TextBox textBoxSoNguyenB;
        private ComboBox comboBoxCachTinh;
        private Button buttonThoat;
        private Button buttonXoa;
        private Button buttonTinhGT;
        private Label labelKq;
        private Label labelKetQua;
    }
}
