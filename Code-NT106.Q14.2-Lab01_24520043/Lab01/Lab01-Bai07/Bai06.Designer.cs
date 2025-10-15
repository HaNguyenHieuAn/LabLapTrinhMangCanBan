namespace Lab01_Bai07
{
    partial class Bai06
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
            buttonXoa = new Button();
            buttonThoat = new Button();
            buttonOK = new Button();
            labelKetQua = new Label();
            textBoxNhapSoNguyen = new TextBox();
            labelNhapNamSinh = new Label();
            labelHeading = new Label();
            labelKQ = new Label();
            SuspendLayout();
            // 
            // buttonXoa
            // 
            buttonXoa.BackColor = Color.NavajoWhite;
            buttonXoa.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 163);
            buttonXoa.Location = new Point(221, 232);
            buttonXoa.Name = "buttonXoa";
            buttonXoa.Size = new Size(146, 50);
            buttonXoa.TabIndex = 18;
            buttonXoa.Text = "Xóa";
            buttonXoa.UseVisualStyleBackColor = false;
            buttonXoa.Click += buttonXoa_Click;
            // 
            // buttonThoat
            // 
            buttonThoat.BackColor = Color.NavajoWhite;
            buttonThoat.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 163);
            buttonThoat.Location = new Point(412, 232);
            buttonThoat.Name = "buttonThoat";
            buttonThoat.Size = new Size(146, 50);
            buttonThoat.TabIndex = 17;
            buttonThoat.Text = "Thoát";
            buttonThoat.UseVisualStyleBackColor = false;
            buttonThoat.Click += buttonThoat_Click;
            // 
            // buttonOK
            // 
            buttonOK.BackColor = Color.NavajoWhite;
            buttonOK.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 163);
            buttonOK.Location = new Point(30, 232);
            buttonOK.Name = "buttonOK";
            buttonOK.Size = new Size(146, 50);
            buttonOK.TabIndex = 16;
            buttonOK.Text = "OK";
            buttonOK.UseVisualStyleBackColor = false;
            buttonOK.Click += buttonOK_Click;
            // 
            // labelKetQua
            // 
            labelKetQua.AutoSize = true;
            labelKetQua.BackColor = Color.OldLace;
            labelKetQua.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 163);
            labelKetQua.Location = new Point(221, 125);
            labelKetQua.Name = "labelKetQua";
            labelKetQua.Size = new Size(91, 30);
            labelKetQua.TabIndex = 15;
            labelKetQua.Text = "Kết quả:";
            labelKetQua.Click += labelKetQua_Click;
            // 
            // textBoxNhapSoNguyen
            // 
            textBoxNhapSoNguyen.Location = new Point(322, 87);
            textBoxNhapSoNguyen.Name = "textBoxNhapSoNguyen";
            textBoxNhapSoNguyen.Size = new Size(222, 23);
            textBoxNhapSoNguyen.TabIndex = 14;
            textBoxNhapSoNguyen.TextChanged += textBoxNhapSoNguyen_TextChanged;
            // 
            // labelNhapNamSinh
            // 
            labelNhapNamSinh.AutoSize = true;
            labelNhapNamSinh.BackColor = Color.OldLace;
            labelNhapNamSinh.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 163);
            labelNhapNamSinh.Location = new Point(8, 78);
            labelNhapNamSinh.Name = "labelNhapNamSinh";
            labelNhapNamSinh.Size = new Size(308, 30);
            labelNhapNamSinh.TabIndex = 13;
            labelNhapNamSinh.Text = "Nhập năm sinh (dd/mm/yyyy):";
            labelNhapNamSinh.Click += labelNhapNamSinh_Click;
            // 
            // labelHeading
            // 
            labelHeading.AutoSize = true;
            labelHeading.BackColor = Color.FromArgb(255, 192, 128);
            labelHeading.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 163);
            labelHeading.Location = new Point(187, 0);
            labelHeading.Name = "labelHeading";
            labelHeading.Size = new Size(216, 30);
            labelHeading.TabIndex = 12;
            labelHeading.Text = " CUNG HOÀNG ĐẠO";
            labelHeading.Click += labelHeading_Click;
            // 
            // labelKQ
            // 
            labelKQ.BackColor = Color.BurlyWood;
            labelKQ.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 163);
            labelKQ.Location = new Point(12, 155);
            labelKQ.Name = "labelKQ";
            labelKQ.Size = new Size(532, 36);
            labelKQ.TabIndex = 19;
            labelKQ.TextAlign = ContentAlignment.MiddleCenter;
            labelKQ.Click += labelKQ_Click;
            // 
            // Bai06
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.OldLace;
            ClientSize = new Size(584, 311);
            Controls.Add(labelKQ);
            Controls.Add(buttonXoa);
            Controls.Add(buttonThoat);
            Controls.Add(buttonOK);
            Controls.Add(labelKetQua);
            Controls.Add(textBoxNhapSoNguyen);
            Controls.Add(labelNhapNamSinh);
            Controls.Add(labelHeading);
            Name = "Bai06";
            Text = "Bai06";
            Load += Bai06_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonXoa;
        private Button buttonThoat;
        private Button buttonOK;
        private Label labelKetQua;
        private TextBox textBoxNhapSoNguyen;
        private Label labelNhapNamSinh;
        private Label labelHeading;
        private Label labelKQ;
    }
}
