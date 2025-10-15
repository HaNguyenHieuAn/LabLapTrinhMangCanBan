namespace Lab01_Bai04
{
    partial class Bai03_1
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
            buttonDoc = new Button();
            labelKetQua = new Label();
            textBoxNhapSoNguyen = new TextBox();
            labelNhapSoNguyen = new Label();
            labelHeading = new Label();
            labelKq = new Label();
            SuspendLayout();
            // 
            // buttonXoa
            // 
            buttonXoa.BackColor = Color.NavajoWhite;
            buttonXoa.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 163);
            buttonXoa.Location = new Point(39, 245);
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
            buttonThoat.Location = new Point(704, 245);
            buttonThoat.Name = "buttonThoat";
            buttonThoat.Size = new Size(146, 50);
            buttonThoat.TabIndex = 5;
            buttonThoat.Text = "Thoát";
            buttonThoat.UseVisualStyleBackColor = false;
            buttonThoat.Click += buttonThoat_Click;
            // 
            // buttonDoc
            // 
            buttonDoc.BackColor = Color.NavajoWhite;
            buttonDoc.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 163);
            buttonDoc.Location = new Point(383, 245);
            buttonDoc.Name = "buttonDoc";
            buttonDoc.Size = new Size(146, 50);
            buttonDoc.TabIndex = 3;
            buttonDoc.Text = "Đọc";
            buttonDoc.UseVisualStyleBackColor = false;
            buttonDoc.Click += buttonDoc_Click;
            // 
            // labelKetQua
            // 
            labelKetQua.AutoSize = true;
            labelKetQua.BackColor = Color.OldLace;
            labelKetQua.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 163);
            labelKetQua.Location = new Point(407, 134);
            labelKetQua.Name = "labelKetQua";
            labelKetQua.Size = new Size(86, 30);
            labelKetQua.TabIndex = 1;
            labelKetQua.Text = "Kết quả";
            // 
            // textBoxNhapSoNguyen
            // 
            textBoxNhapSoNguyen.Location = new Point(343, 89);
            textBoxNhapSoNguyen.Name = "textBoxNhapSoNguyen";
            textBoxNhapSoNguyen.Size = new Size(289, 23);
            textBoxNhapSoNguyen.TabIndex = 0;
            textBoxNhapSoNguyen.TextChanged += textBoxNhapSoNguyen_TextChanged;
            // 
            // labelNhapSoNguyen
            // 
            labelNhapSoNguyen.AutoSize = true;
            labelNhapSoNguyen.BackColor = Color.OldLace;
            labelNhapSoNguyen.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 163);
            labelNhapSoNguyen.Location = new Point(21, 82);
            labelNhapSoNguyen.Name = "labelNhapSoNguyen";
            labelNhapSoNguyen.Size = new Size(310, 30);
            labelNhapSoNguyen.TabIndex = 6;
            labelNhapSoNguyen.Text = "Nhập số nguyên (<=12 chữ số):";
            labelNhapSoNguyen.Click += labelNhapSoNguyen_Click;
            // 
            // labelHeading
            // 
            labelHeading.AllowDrop = true;
            labelHeading.AutoSize = true;
            labelHeading.BackColor = Color.FromArgb(255, 192, 128);
            labelHeading.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 163);
            labelHeading.Location = new Point(323, 0);
            labelHeading.Name = "labelHeading";
            labelHeading.Size = new Size(321, 30);
            labelHeading.TabIndex = 7;
            labelHeading.Text = "ĐỌC SỐ NGUYÊN (NÂNG CAO)";
            labelHeading.Click += labelHeading_Click;
            // 
            // labelKq
            // 
            labelKq.BackColor = Color.BurlyWood;
            labelKq.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 163);
            labelKq.Location = new Point(12, 164);
            labelKq.Name = "labelKq";
            labelKq.Size = new Size(910, 30);
            labelKq.TabIndex = 2;
            labelKq.TextAlign = ContentAlignment.BottomCenter;
            labelKq.Click += labelKq_Click;
            // 
            // Bai03_1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.OldLace;
            CancelButton = buttonThoat;
            ClientSize = new Size(934, 311);
            Controls.Add(labelKq);
            Controls.Add(buttonXoa);
            Controls.Add(buttonThoat);
            Controls.Add(buttonDoc);
            Controls.Add(labelKetQua);
            Controls.Add(textBoxNhapSoNguyen);
            Controls.Add(labelNhapSoNguyen);
            Controls.Add(labelHeading);
            Name = "Bai03_1";
            Text = "Bai03.1";
            Load += Bai03_1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonXoa;
        private Button buttonThoat;
        private Button buttonDoc;
        private Label labelKetQua;
        private TextBox textBoxNhapSoNguyen;
        private Label labelNhapSoNguyen;
        private Label labelHeading;
        private Label labelKq;
    }
}
