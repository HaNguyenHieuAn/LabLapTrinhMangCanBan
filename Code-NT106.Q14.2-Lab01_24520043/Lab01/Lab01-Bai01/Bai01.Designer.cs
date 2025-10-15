namespace Lab01_Bai01
{
    partial class Bai01
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            labelHeading = new Label();
            labelSoNguyena = new Label();
            labelSoNguyenb = new Label();
            textBoxSoNguyena = new TextBox();
            textBoxSoNguyenb = new TextBox();
            labelKQ = new Label();
            labelketqua = new Label();
            buttonXoa = new Button();
            buttonThoat = new Button();
            buttonTinhTong = new Button();
            SuspendLayout();
            // 
            // labelHeading
            // 
            labelHeading.AutoSize = true;
            labelHeading.BackColor = Color.FromArgb(255, 192, 128);
            labelHeading.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 163);
            labelHeading.ForeColor = Color.Black;
            labelHeading.Location = new Point(265, 0);
            labelHeading.Name = "labelHeading";
            labelHeading.Size = new Size(277, 30);
            labelHeading.TabIndex = 15;
            labelHeading.Text = "TÍNH TỔNG 2 SỐ NGUYÊN";
            // 
            // labelSoNguyena
            // 
            labelSoNguyena.AutoSize = true;
            labelSoNguyena.BackColor = Color.OldLace;
            labelSoNguyena.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 163);
            labelSoNguyena.ForeColor = Color.Black;
            labelSoNguyena.Location = new Point(57, 96);
            labelSoNguyena.Name = "labelSoNguyena";
            labelSoNguyena.Size = new Size(191, 30);
            labelSoNguyena.TabIndex = 16;
            labelSoNguyena.Text = "Nhập số nguyên a:";
            labelSoNguyena.Click += labelSoNguyena_Click;
            // 
            // labelSoNguyenb
            // 
            labelSoNguyenb.AutoSize = true;
            labelSoNguyenb.BackColor = Color.OldLace;
            labelSoNguyenb.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 163);
            labelSoNguyenb.ForeColor = Color.Black;
            labelSoNguyenb.Location = new Point(57, 159);
            labelSoNguyenb.Name = "labelSoNguyenb";
            labelSoNguyenb.Size = new Size(191, 30);
            labelSoNguyenb.TabIndex = 17;
            labelSoNguyenb.Text = "Nhập số nguyên b:";
            // 
            // textBoxSoNguyena
            // 
            textBoxSoNguyena.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 163);
            textBoxSoNguyena.Location = new Point(276, 96);
            textBoxSoNguyena.Name = "textBoxSoNguyena";
            textBoxSoNguyena.Size = new Size(200, 33);
            textBoxSoNguyena.TabIndex = 18;
            textBoxSoNguyena.TextChanged += textBoxSoNguyena_TextChanged_1;
            // 
            // textBoxSoNguyenb
            // 
            textBoxSoNguyenb.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 163);
            textBoxSoNguyenb.Location = new Point(276, 160);
            textBoxSoNguyenb.Name = "textBoxSoNguyenb";
            textBoxSoNguyenb.Size = new Size(200, 33);
            textBoxSoNguyenb.TabIndex = 19;
            // 
            // labelKQ
            // 
            labelKQ.AutoSize = true;
            labelKQ.BackColor = Color.OldLace;
            labelKQ.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 163);
            labelKQ.ForeColor = Color.Black;
            labelKQ.Location = new Point(157, 222);
            labelKQ.Name = "labelKQ";
            labelKQ.Size = new Size(91, 30);
            labelKQ.TabIndex = 20;
            labelKQ.Text = "Kết quả:";
            labelKQ.Click += labelKQ_Click_1;
            // 
            // labelketqua
            // 
            labelketqua.BackColor = Color.BurlyWood;
            labelketqua.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 163);
            labelketqua.ForeColor = Color.Black;
            labelketqua.Location = new Point(276, 221);
            labelketqua.Name = "labelketqua";
            labelketqua.Size = new Size(200, 31);
            labelketqua.TabIndex = 21;
            labelketqua.TextAlign = ContentAlignment.MiddleCenter;
            labelketqua.Click += labelketqua_Click;
            // 
            // buttonXoa
            // 
            buttonXoa.BackColor = Color.NavajoWhite;
            buttonXoa.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 163);
            buttonXoa.ForeColor = Color.Black;
            buttonXoa.Location = new Point(57, 361);
            buttonXoa.Name = "buttonXoa";
            buttonXoa.Size = new Size(146, 50);
            buttonXoa.TabIndex = 23;
            buttonXoa.Text = "Xóa";
            buttonXoa.UseVisualStyleBackColor = false;
            buttonXoa.Click += buttonXoa_Click_1;
            // 
            // buttonThoat
            // 
            buttonThoat.BackColor = Color.NavajoWhite;
            buttonThoat.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 163);
            buttonThoat.ForeColor = Color.Black;
            buttonThoat.Location = new Point(602, 361);
            buttonThoat.Name = "buttonThoat";
            buttonThoat.Size = new Size(146, 50);
            buttonThoat.TabIndex = 24;
            buttonThoat.Text = "Thoát";
            buttonThoat.UseVisualStyleBackColor = false;
            buttonThoat.Click += buttonThoat_Click;
            // 
            // buttonTinhTong
            // 
            buttonTinhTong.BackColor = Color.NavajoWhite;
            buttonTinhTong.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 163);
            buttonTinhTong.ForeColor = Color.Black;
            buttonTinhTong.Location = new Point(321, 361);
            buttonTinhTong.Name = "buttonTinhTong";
            buttonTinhTong.Size = new Size(146, 50);
            buttonTinhTong.TabIndex = 22;
            buttonTinhTong.Text = "Tính tổng";
            buttonTinhTong.UseVisualStyleBackColor = false;
            buttonTinhTong.Click += buttonTinhTong_Click_1;
            // 
            // Bai01
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.OldLace;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonXoa);
            Controls.Add(buttonThoat);
            Controls.Add(buttonTinhTong);
            Controls.Add(labelketqua);
            Controls.Add(labelKQ);
            Controls.Add(textBoxSoNguyenb);
            Controls.Add(textBoxSoNguyena);
            Controls.Add(labelSoNguyenb);
            Controls.Add(labelSoNguyena);
            Controls.Add(labelHeading);
            ForeColor = Color.OldLace;
            Name = "Bai01";
            Text = "Bai01";
            Load += Bai01_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelHeading;
        private Label labelSoNguyena;
        private Label labelSoNguyenb;
        private TextBox textBoxSoNguyena;
        private TextBox textBoxSoNguyenb;
        private Label labelKQ;
        private Label labelketqua;
        private Button buttonXoa;
        private Button buttonThoat;
        private Button buttonTinhTong;
    }
}