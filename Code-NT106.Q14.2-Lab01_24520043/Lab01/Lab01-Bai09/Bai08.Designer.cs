namespace Lab01_Bai09
{
    partial class Bai08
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
            labelNhapMonAn = new Label();
            panelThucDon = new Panel();
            panel2 = new Panel();
            panel1 = new Panel();
            labelBunThitNuong = new Label();
            labelPho = new Label();
            labelBunCha = new Label();
            labelMonNuoc = new Label();
            labelMonKho = new Label();
            panel3 = new Panel();
            labelComTam = new Label();
            labelXoiMan = new Label();
            labelComGa = new Label();
            panelMenu = new Panel();
            labelThucDon = new Label();
            labelThucDonHomNay = new Label();
            buttonXoa = new Button();
            buttonThoat = new Button();
            buttonOK = new Button();
            buttonThem = new Button();
            labelKq = new Label();
            comboBoxList = new ComboBox();
            labelThemMon = new Label();
            textBoxThemMon = new TextBox();
            panelThucDon.SuspendLayout();
            panel2.SuspendLayout();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // labelHeading
            // 
            labelHeading.AutoSize = true;
            labelHeading.BackColor = Color.FromArgb(255, 192, 128);
            labelHeading.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 163);
            labelHeading.Location = new Point(336, 0);
            labelHeading.Name = "labelHeading";
            labelHeading.Size = new Size(124, 30);
            labelHeading.TabIndex = 13;
            labelHeading.Text = "THỰC ĐƠN";
            labelHeading.Click += labelHeading_Click;
            // 
            // labelNhapMonAn
            // 
            labelNhapMonAn.AutoSize = true;
            labelNhapMonAn.BackColor = Color.OldLace;
            labelNhapMonAn.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 163);
            labelNhapMonAn.Location = new Point(12, 66);
            labelNhapMonAn.Name = "labelNhapMonAn";
            labelNhapMonAn.Size = new Size(301, 30);
            labelNhapMonAn.TabIndex = 14;
            labelNhapMonAn.Text = "Nhập món muốn thưởng thức:";
            labelNhapMonAn.Click += labelNhapMonAn_Click;
            // 
            // panelThucDon
            // 
            panelThucDon.BackColor = Color.Wheat;
            panelThucDon.Controls.Add(panel2);
            panelThucDon.Controls.Add(panelMenu);
            panelThucDon.Controls.Add(labelThucDon);
            panelThucDon.Location = new Point(363, 66);
            panelThucDon.Name = "panelThucDon";
            panelThucDon.Size = new Size(397, 279);
            panelThucDon.TabIndex = 16;
            panelThucDon.Paint += panelThucDon_Paint;
            // 
            // panel2
            // 
            panel2.BackColor = Color.PeachPuff;
            panel2.Controls.Add(panel1);
            panel2.Controls.Add(labelMonNuoc);
            panel2.Controls.Add(labelMonKho);
            panel2.Controls.Add(panel3);
            panel2.Location = new Point(3, 60);
            panel2.Name = "panel2";
            panel2.Size = new Size(391, 213);
            panel2.TabIndex = 21;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(labelBunThitNuong);
            panel1.Controls.Add(labelPho);
            panel1.Controls.Add(labelBunCha);
            panel1.Location = new Point(197, 41);
            panel1.Name = "panel1";
            panel1.Size = new Size(192, 167);
            panel1.TabIndex = 7;
            panel1.Paint += panel1_Paint;
            // 
            // labelBunThitNuong
            // 
            labelBunThitNuong.AutoSize = true;
            labelBunThitNuong.Font = new Font("Segoe UI", 14.25F);
            labelBunThitNuong.Location = new Point(3, 28);
            labelBunThitNuong.Name = "labelBunThitNuong";
            labelBunThitNuong.Size = new Size(138, 25);
            labelBunThitNuong.TabIndex = 5;
            labelBunThitNuong.Text = "Bún thịt nướng";
            // 
            // labelPho
            // 
            labelPho.AutoSize = true;
            labelPho.Font = new Font("Segoe UI", 14.25F);
            labelPho.Location = new Point(3, 3);
            labelPho.Name = "labelPho";
            labelPho.Size = new Size(45, 25);
            labelPho.TabIndex = 4;
            labelPho.Text = "Phở";
            // 
            // labelBunCha
            // 
            labelBunCha.AutoSize = true;
            labelBunCha.Font = new Font("Segoe UI", 14.25F);
            labelBunCha.Location = new Point(3, 53);
            labelBunCha.Name = "labelBunCha";
            labelBunCha.Size = new Size(143, 25);
            labelBunCha.TabIndex = 3;
            labelBunCha.Text = "Bún chả Hà Nội";
            // 
            // labelMonNuoc
            // 
            labelMonNuoc.AutoSize = true;
            labelMonNuoc.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 163);
            labelMonNuoc.ForeColor = Color.RoyalBlue;
            labelMonNuoc.Location = new Point(247, 13);
            labelMonNuoc.Name = "labelMonNuoc";
            labelMonNuoc.Size = new Size(98, 25);
            labelMonNuoc.TabIndex = 6;
            labelMonNuoc.Text = "Món nước";
            // 
            // labelMonKho
            // 
            labelMonKho.AutoSize = true;
            labelMonKho.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 163);
            labelMonKho.ForeColor = Color.RoyalBlue;
            labelMonKho.Location = new Point(58, 13);
            labelMonKho.Name = "labelMonKho";
            labelMonKho.Size = new Size(87, 25);
            labelMonKho.TabIndex = 5;
            labelMonKho.Text = "Món khô";
            // 
            // panel3
            // 
            panel3.BackColor = Color.White;
            panel3.Controls.Add(labelComTam);
            panel3.Controls.Add(labelXoiMan);
            panel3.Controls.Add(labelComGa);
            panel3.Location = new Point(2, 41);
            panel3.Name = "panel3";
            panel3.Size = new Size(192, 167);
            panel3.TabIndex = 4;
            panel3.Paint += panel3_Paint;
            // 
            // labelComTam
            // 
            labelComTam.AutoSize = true;
            labelComTam.Font = new Font("Segoe UI", 14.25F);
            labelComTam.Location = new Point(3, 3);
            labelComTam.Name = "labelComTam";
            labelComTam.Size = new Size(88, 25);
            labelComTam.TabIndex = 0;
            labelComTam.Text = "Cơm tấm";
            // 
            // labelXoiMan
            // 
            labelXoiMan.AutoSize = true;
            labelXoiMan.Font = new Font("Segoe UI", 14.25F);
            labelXoiMan.Location = new Point(3, 27);
            labelXoiMan.Name = "labelXoiMan";
            labelXoiMan.Size = new Size(81, 25);
            labelXoiMan.TabIndex = 1;
            labelXoiMan.Text = "Xôi mặn";
            // 
            // labelComGa
            // 
            labelComGa.AutoSize = true;
            labelComGa.Font = new Font("Segoe UI", 14.25F);
            labelComGa.Location = new Point(3, 51);
            labelComGa.Name = "labelComGa";
            labelComGa.Size = new Size(139, 25);
            labelComGa.TabIndex = 2;
            labelComGa.Text = "Cơm gà xối mỡ";
            // 
            // panelMenu
            // 
            panelMenu.BackColor = Color.White;
            panelMenu.Location = new Point(115, 31);
            panelMenu.Name = "panelMenu";
            panelMenu.Size = new Size(174, 23);
            panelMenu.TabIndex = 20;
            // 
            // labelThucDon
            // 
            labelThucDon.AutoSize = true;
            labelThucDon.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 163);
            labelThucDon.Location = new Point(159, 3);
            labelThucDon.Name = "labelThucDon";
            labelThucDon.Size = new Size(86, 32);
            labelThucDon.TabIndex = 0;
            labelThucDon.Text = "MENU";
            // 
            // labelThucDonHomNay
            // 
            labelThucDonHomNay.AutoSize = true;
            labelThucDonHomNay.BackColor = Color.OldLace;
            labelThucDonHomNay.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 163);
            labelThucDonHomNay.Location = new Point(51, 362);
            labelThucDonHomNay.Name = "labelThucDonHomNay";
            labelThucDonHomNay.Size = new Size(220, 30);
            labelThucDonHomNay.TabIndex = 17;
            labelThucDonHomNay.Text = "Thực đơn hôm nay là:";
            labelThucDonHomNay.Click += labelThucDonHomNay_Click;
            // 
            // buttonXoa
            // 
            buttonXoa.BackColor = Color.NavajoWhite;
            buttonXoa.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 163);
            buttonXoa.Location = new Point(366, 385);
            buttonXoa.Name = "buttonXoa";
            buttonXoa.Size = new Size(146, 50);
            buttonXoa.TabIndex = 4;
            buttonXoa.Text = "Xóa";
            buttonXoa.UseVisualStyleBackColor = false;
            buttonXoa.Click += buttonXoa_Click;
            // 
            // buttonThoat
            // 
            buttonThoat.BackColor = Color.NavajoWhite;
            buttonThoat.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 163);
            buttonThoat.Location = new Point(609, 385);
            buttonThoat.Name = "buttonThoat";
            buttonThoat.Size = new Size(146, 50);
            buttonThoat.TabIndex = 5;
            buttonThoat.Text = "Thoát";
            buttonThoat.UseVisualStyleBackColor = false;
            buttonThoat.Click += buttonThoat_Click;
            // 
            // buttonOK
            // 
            buttonOK.BackColor = Color.NavajoWhite;
            buttonOK.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 163);
            buttonOK.Location = new Point(126, 126);
            buttonOK.Name = "buttonOK";
            buttonOK.Size = new Size(89, 33);
            buttonOK.TabIndex = 1;
            buttonOK.Text = "OK";
            buttonOK.UseVisualStyleBackColor = false;
            buttonOK.Click += buttonOK_Click;
            // 
            // buttonThem
            // 
            buttonThem.BackColor = Color.NavajoWhite;
            buttonThem.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 163);
            buttonThem.Location = new Point(126, 251);
            buttonThem.Name = "buttonThem";
            buttonThem.Size = new Size(89, 33);
            buttonThem.TabIndex = 3;
            buttonThem.Text = "Thêm";
            buttonThem.TextAlign = ContentAlignment.TopCenter;
            buttonThem.UseVisualStyleBackColor = false;
            buttonThem.Click += buttonThem_Click;
            // 
            // labelKq
            // 
            labelKq.BackColor = Color.BurlyWood;
            labelKq.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 163);
            labelKq.Location = new Point(12, 394);
            labelKq.Name = "labelKq";
            labelKq.Size = new Size(312, 31);
            labelKq.TabIndex = 2;
            labelKq.TextAlign = ContentAlignment.MiddleCenter;
            labelKq.Click += labelKq_Click;
            // 
            // comboBoxList
            // 
            comboBoxList.AutoCompleteCustomSource.AddRange(new string[] { "Cơm tấm", "Xôi mặn", "Cơm gà xối mỡ", "Phở", "Bún thịt nướng", "Bún chả Hà Nội" });
            comboBoxList.FormattingEnabled = true;
            comboBoxList.Location = new Point(12, 98);
            comboBoxList.Name = "comboBoxList";
            comboBoxList.Size = new Size(312, 23);
            comboBoxList.TabIndex = 0;
            comboBoxList.SelectedIndexChanged += comboBoxList_SelectedIndexChanged;
            // 
            // labelThemMon
            // 
            labelThemMon.AutoSize = true;
            labelThemMon.BackColor = Color.OldLace;
            labelThemMon.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 163);
            labelThemMon.Location = new Point(42, 189);
            labelThemMon.Name = "labelThemMon";
            labelThemMon.Size = new Size(259, 30);
            labelThemMon.TabIndex = 19;
            labelThemMon.Text = "Thêm món mới vào Menu";
            labelThemMon.Click += labelThemMon_Click;
            // 
            // textBoxThemMon
            // 
            textBoxThemMon.Location = new Point(12, 222);
            textBoxThemMon.Name = "textBoxThemMon";
            textBoxThemMon.Size = new Size(312, 23);
            textBoxThemMon.TabIndex = 2;
            textBoxThemMon.TextChanged += textBoxThemMon_TextChanged;
            // 
            // Bai08
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.OldLace;
            ClientSize = new Size(784, 461);
            Controls.Add(textBoxThemMon);
            Controls.Add(labelThemMon);
            Controls.Add(comboBoxList);
            Controls.Add(labelKq);
            Controls.Add(buttonThem);
            Controls.Add(buttonXoa);
            Controls.Add(buttonThoat);
            Controls.Add(buttonOK);
            Controls.Add(labelThucDonHomNay);
            Controls.Add(panelThucDon);
            Controls.Add(labelNhapMonAn);
            Controls.Add(labelHeading);
            Name = "Bai08";
            Text = "Bai08";
            Load += Bai08_Load;
            panelThucDon.ResumeLayout(false);
            panelThucDon.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelHeading;
        private Label labelNhapMonAn;
        private Panel panelThucDon;
        private Label labelThucDon;
        private Label labelThucDonHomNay;
        private Button buttonXoa;
        private Button buttonThoat;
        private Button buttonOK;
        private Button buttonThem;
        private Panel panelMenu;
        private Panel panel2;
        private Label labelComGa;
        private Label labelXoiMan;
        private Label labelComTam;
        private Panel panel3;
        private Label labelMonNuoc;
        private Label labelMonKho;
        private Panel panel1;
        private Label labelBunThitNuong;
        private Label labelPho;
        private Label labelBunCha;
        private Label labelKq;
        private ComboBox comboBoxList;
        private Label labelThemMon;
        private TextBox textBoxThemMon;
    }
}
