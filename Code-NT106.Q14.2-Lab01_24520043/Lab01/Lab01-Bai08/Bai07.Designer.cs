namespace Lab01_Bai08
{
    partial class Bai07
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
            labelNhapHoten = new Label();
            textBoxNhapHoTen = new TextBox();
            labelHoTen = new Label();
            labelDiemThanhPhan = new Label();
            labelDiemCaoNhat = new Label();
            labelDiemThapNhat = new Label();
            labelSoMonDau = new Label();
            labelDiemTrungBinh = new Label();
            labelSoMonKhongDau = new Label();
            labelXepLoai = new Label();
            textBoxHoten = new TextBox();
            textBoxDiemThanhPhan = new TextBox();
            textBoxDiemCaoNhat = new TextBox();
            textBoxDiemThapNhat = new TextBox();
            textBoxDiemTrungBinh = new TextBox();
            textBoxSoMonDau = new TextBox();
            textBoxSoMonKhongDau = new TextBox();
            textBoxXepLoai = new TextBox();
            buttonThoat = new Button();
            buttonXoa = new Button();
            buttonXuatThongTin = new Button();
            SuspendLayout();
            // 
            // labelHeading
            // 
            labelHeading.AutoSize = true;
            labelHeading.BackColor = Color.FromArgb(255, 192, 128);
            labelHeading.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 163);
            labelHeading.Location = new Point(326, 0);
            labelHeading.Name = "labelHeading";
            labelHeading.Size = new Size(340, 30);
            labelHeading.TabIndex = 13;
            labelHeading.Text = "THÔNG TIN/ĐIỂM SỐ SINH VIÊN";
            labelHeading.Click += labelHeading_Click;
            // 
            // labelNhapHoten
            // 
            labelNhapHoten.AutoSize = true;
            labelNhapHoten.BackColor = Color.OldLace;
            labelNhapHoten.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 163);
            labelNhapHoten.Location = new Point(12, 62);
            labelNhapHoten.Name = "labelNhapHoten";
            labelNhapHoten.Size = new Size(199, 30);
            labelNhapHoten.TabIndex = 15;
            labelNhapHoten.Text = "Nhập Họ tên/Điểm:";
            // 
            // textBoxNhapHoTen
            // 
            textBoxNhapHoTen.Location = new Point(207, 69);
            textBoxNhapHoTen.Name = "textBoxNhapHoTen";
            textBoxNhapHoTen.Size = new Size(560, 23);
            textBoxNhapHoTen.TabIndex = 16;
            textBoxNhapHoTen.TextChanged += textBoxNhapHoTen_TextChanged;
            // 
            // labelHoTen
            // 
            labelHoTen.AutoSize = true;
            labelHoTen.BackColor = Color.OldLace;
            labelHoTen.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 163);
            labelHoTen.Location = new Point(12, 104);
            labelHoTen.Name = "labelHoTen";
            labelHoTen.Size = new Size(110, 30);
            labelHoTen.TabIndex = 17;
            labelHoTen.Text = "Họ và tên:";
            // 
            // labelDiemThanhPhan
            // 
            labelDiemThanhPhan.AutoSize = true;
            labelDiemThanhPhan.BackColor = Color.OldLace;
            labelDiemThanhPhan.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 163);
            labelDiemThanhPhan.Location = new Point(12, 146);
            labelDiemThanhPhan.Name = "labelDiemThanhPhan";
            labelDiemThanhPhan.Size = new Size(184, 30);
            labelDiemThanhPhan.TabIndex = 18;
            labelDiemThanhPhan.Text = "Điểm thành phần:";
            // 
            // labelDiemCaoNhat
            // 
            labelDiemCaoNhat.AutoSize = true;
            labelDiemCaoNhat.BackColor = Color.OldLace;
            labelDiemCaoNhat.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 163);
            labelDiemCaoNhat.Location = new Point(12, 187);
            labelDiemCaoNhat.Name = "labelDiemCaoNhat";
            labelDiemCaoNhat.Size = new Size(157, 30);
            labelDiemCaoNhat.TabIndex = 19;
            labelDiemCaoNhat.Text = "Điểm cao nhất:";
            // 
            // labelDiemThapNhat
            // 
            labelDiemThapNhat.AutoSize = true;
            labelDiemThapNhat.BackColor = Color.OldLace;
            labelDiemThapNhat.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 163);
            labelDiemThapNhat.Location = new Point(271, 187);
            labelDiemThapNhat.Name = "labelDiemThapNhat";
            labelDiemThapNhat.Size = new Size(167, 30);
            labelDiemThapNhat.TabIndex = 20;
            labelDiemThapNhat.Text = "Điểm thấp nhất:";
            // 
            // labelSoMonDau
            // 
            labelSoMonDau.AutoSize = true;
            labelSoMonDau.BackColor = Color.OldLace;
            labelSoMonDau.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 163);
            labelSoMonDau.Location = new Point(12, 232);
            labelSoMonDau.Name = "labelSoMonDau";
            labelSoMonDau.Size = new Size(132, 30);
            labelSoMonDau.TabIndex = 21;
            labelSoMonDau.Text = "Số môn đậu:";
            // 
            // labelDiemTrungBinh
            // 
            labelDiemTrungBinh.AutoSize = true;
            labelDiemTrungBinh.BackColor = Color.OldLace;
            labelDiemTrungBinh.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 163);
            labelDiemTrungBinh.Location = new Point(537, 187);
            labelDiemTrungBinh.Name = "labelDiemTrungBinh";
            labelDiemTrungBinh.Size = new Size(174, 30);
            labelDiemTrungBinh.TabIndex = 22;
            labelDiemTrungBinh.Text = "Điểm trung bình:";
            // 
            // labelSoMonKhongDau
            // 
            labelSoMonKhongDau.AutoSize = true;
            labelSoMonKhongDau.BackColor = Color.OldLace;
            labelSoMonKhongDau.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 163);
            labelSoMonKhongDau.Location = new Point(261, 232);
            labelSoMonKhongDau.Name = "labelSoMonKhongDau";
            labelSoMonKhongDau.Size = new Size(197, 30);
            labelSoMonKhongDau.TabIndex = 23;
            labelSoMonKhongDau.Text = "Số môn không đậu:";
            // 
            // labelXepLoai
            // 
            labelXepLoai.AutoSize = true;
            labelXepLoai.BackColor = Color.OldLace;
            labelXepLoai.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 163);
            labelXepLoai.Location = new Point(12, 282);
            labelXepLoai.Name = "labelXepLoai";
            labelXepLoai.Size = new Size(96, 30);
            labelXepLoai.TabIndex = 24;
            labelXepLoai.Text = "Xếp loại:";
            // 
            // textBoxHoten
            // 
            textBoxHoten.Location = new Point(207, 111);
            textBoxHoten.Name = "textBoxHoten";
            textBoxHoten.Size = new Size(343, 23);
            textBoxHoten.TabIndex = 25;
            textBoxHoten.TextChanged += textBoxHoten_TextChanged;
            // 
            // textBoxDiemThanhPhan
            // 
            textBoxDiemThanhPhan.Location = new Point(207, 153);
            textBoxDiemThanhPhan.Name = "textBoxDiemThanhPhan";
            textBoxDiemThanhPhan.Size = new Size(749, 23);
            textBoxDiemThanhPhan.TabIndex = 26;
            textBoxDiemThanhPhan.TextChanged += textBoxDiemThanhPhan_TextChanged;
            // 
            // textBoxDiemCaoNhat
            // 
            textBoxDiemCaoNhat.Location = new Point(175, 194);
            textBoxDiemCaoNhat.Name = "textBoxDiemCaoNhat";
            textBoxDiemCaoNhat.Size = new Size(77, 23);
            textBoxDiemCaoNhat.TabIndex = 27;
            textBoxDiemCaoNhat.TextChanged += textBoxDiemCaoNhat_TextChanged;
            // 
            // textBoxDiemThapNhat
            // 
            textBoxDiemThapNhat.Location = new Point(454, 194);
            textBoxDiemThapNhat.Name = "textBoxDiemThapNhat";
            textBoxDiemThapNhat.Size = new Size(77, 23);
            textBoxDiemThapNhat.TabIndex = 28;
            textBoxDiemThapNhat.TextChanged += textBoxDiemThapNhat_TextChanged;
            // 
            // textBoxDiemTrungBinh
            // 
            textBoxDiemTrungBinh.Location = new Point(711, 194);
            textBoxDiemTrungBinh.Name = "textBoxDiemTrungBinh";
            textBoxDiemTrungBinh.Size = new Size(77, 23);
            textBoxDiemTrungBinh.TabIndex = 29;
            textBoxDiemTrungBinh.TextChanged += textBoxDiemTrungBinh_TextChanged;
            // 
            // textBoxSoMonDau
            // 
            textBoxSoMonDau.Location = new Point(175, 239);
            textBoxSoMonDau.Name = "textBoxSoMonDau";
            textBoxSoMonDau.Size = new Size(77, 23);
            textBoxSoMonDau.TabIndex = 30;
            textBoxSoMonDau.TextChanged += textBoxSoMonDau_TextChanged;
            // 
            // textBoxSoMonKhongDau
            // 
            textBoxSoMonKhongDau.Location = new Point(454, 239);
            textBoxSoMonKhongDau.Name = "textBoxSoMonKhongDau";
            textBoxSoMonKhongDau.Size = new Size(77, 23);
            textBoxSoMonKhongDau.TabIndex = 31;
            textBoxSoMonKhongDau.TextChanged += textBoxSoMonKhongDau_TextChanged;
            // 
            // textBoxXepLoai
            // 
            textBoxXepLoai.Location = new Point(175, 289);
            textBoxXepLoai.Name = "textBoxXepLoai";
            textBoxXepLoai.Size = new Size(77, 23);
            textBoxXepLoai.TabIndex = 32;
            textBoxXepLoai.TextChanged += textBoxXepLoai_TextChanged;
            // 
            // buttonThoat
            // 
            buttonThoat.BackColor = Color.NavajoWhite;
            buttonThoat.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 163);
            buttonThoat.Location = new Point(621, 336);
            buttonThoat.Name = "buttonThoat";
            buttonThoat.Size = new Size(146, 50);
            buttonThoat.TabIndex = 35;
            buttonThoat.Text = "Thoát";
            buttonThoat.UseVisualStyleBackColor = false;
            buttonThoat.Click += buttonThoat_Click;
            // 
            // buttonXoa
            // 
            buttonXoa.BackColor = Color.NavajoWhite;
            buttonXoa.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 163);
            buttonXoa.Location = new Point(50, 336);
            buttonXoa.Name = "buttonXoa";
            buttonXoa.Size = new Size(146, 50);
            buttonXoa.TabIndex = 34;
            buttonXoa.Text = "Xóa";
            buttonXoa.UseVisualStyleBackColor = false;
            buttonXoa.Click += buttonXoa_Click;
            // 
            // buttonXuatThongTin
            // 
            buttonXuatThongTin.BackColor = Color.NavajoWhite;
            buttonXuatThongTin.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 163);
            buttonXuatThongTin.Location = new Point(306, 336);
            buttonXuatThongTin.Name = "buttonXuatThongTin";
            buttonXuatThongTin.Size = new Size(200, 50);
            buttonXuatThongTin.TabIndex = 33;
            buttonXuatThongTin.Text = "Xuất thông tin";
            buttonXuatThongTin.UseVisualStyleBackColor = false;
            buttonXuatThongTin.Click += buttonXuatThongTin_Click;
            // 
            // Bai07
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.OldLace;
            ClientSize = new Size(984, 411);
            Controls.Add(buttonThoat);
            Controls.Add(buttonXoa);
            Controls.Add(buttonXuatThongTin);
            Controls.Add(textBoxXepLoai);
            Controls.Add(textBoxSoMonKhongDau);
            Controls.Add(textBoxSoMonDau);
            Controls.Add(textBoxDiemTrungBinh);
            Controls.Add(textBoxDiemThapNhat);
            Controls.Add(textBoxDiemCaoNhat);
            Controls.Add(textBoxDiemThanhPhan);
            Controls.Add(textBoxHoten);
            Controls.Add(labelXepLoai);
            Controls.Add(labelSoMonKhongDau);
            Controls.Add(labelDiemTrungBinh);
            Controls.Add(labelSoMonDau);
            Controls.Add(labelDiemThapNhat);
            Controls.Add(labelDiemCaoNhat);
            Controls.Add(labelDiemThanhPhan);
            Controls.Add(labelHoTen);
            Controls.Add(textBoxNhapHoTen);
            Controls.Add(labelNhapHoten);
            Controls.Add(labelHeading);
            Name = "Bai07";
            Text = "Bai07";
            Load += Bai07_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelHeading;
        private Label labelNhapHoten;
        private TextBox textBoxNhapHoTen;
        private Label labelHoTen;
        private Label labelDiemThanhPhan;
        private Label labelDiemCaoNhat;
        private Label labelDiemThapNhat;
        private Label labelSoMonDau;
        private Label labelDiemTrungBinh;
        private Label labelSoMonKhongDau;
        private Label labelXepLoai;
        private TextBox textBoxHoten;
        private TextBox textBoxDiemThanhPhan;
        private TextBox textBoxDiemCaoNhat;
        private TextBox textBoxDiemThapNhat;
        private TextBox textBoxDiemTrungBinh;
        private TextBox textBoxSoMonDau;
        private TextBox textBoxSoMonKhongDau;
        private TextBox textBoxXepLoai;
        private Button buttonThoat;
        private Button buttonXoa;
        private Button buttonXuatThongTin;
    }
}
