namespace Lab01_Bai03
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
            labelHeading = new Label();
            labelNhapSoNguyen = new Label();
            textBoxNhapSoNguyen = new TextBox();
            labelKetQua = new Label();
            buttonDoc = new Button();
            buttonThoat = new Button();
            buttonXoa = new Button();
            labelKq = new Label();
            SuspendLayout();
            // 
            // labelHeading
            // 
            labelHeading.AutoSize = true;
            labelHeading.BackColor = Color.FromArgb(255, 192, 128);
            labelHeading.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 163);
            labelHeading.Location = new Point(230, 0);
            labelHeading.Name = "labelHeading";
            labelHeading.Size = new Size(191, 30);
            labelHeading.TabIndex = 0;
            labelHeading.Text = " ĐỌC SỐ NGUYÊN";
            // 
            // labelNhapSoNguyen
            // 
            labelNhapSoNguyen.AutoSize = true;
            labelNhapSoNguyen.BackColor = Color.OldLace;
            labelNhapSoNguyen.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 163);
            labelNhapSoNguyen.Location = new Point(41, 76);
            labelNhapSoNguyen.Name = "labelNhapSoNguyen";
            labelNhapSoNguyen.Size = new Size(252, 30);
            labelNhapSoNguyen.TabIndex = 1;
            labelNhapSoNguyen.Text = "Nhập số nguyên (0 -> 9):";
            labelNhapSoNguyen.Click += labelSoNguyena_Click;
            // 
            // textBoxNhapSoNguyen
            // 
            textBoxNhapSoNguyen.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 163);
            textBoxNhapSoNguyen.Location = new Point(299, 83);
            textBoxNhapSoNguyen.Name = "textBoxNhapSoNguyen";
            textBoxNhapSoNguyen.Size = new Size(200, 33);
            textBoxNhapSoNguyen.TabIndex = 2;
            textBoxNhapSoNguyen.TextChanged += textBoxNhapSoNguyen_TextChanged;
            // 
            // labelKetQua
            // 
            labelKetQua.AutoSize = true;
            labelKetQua.BackColor = Color.OldLace;
            labelKetQua.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 163);
            labelKetQua.Location = new Point(202, 133);
            labelKetQua.Name = "labelKetQua";
            labelKetQua.Size = new Size(91, 30);
            labelKetQua.TabIndex = 3;
            labelKetQua.Text = "Kết quả:";
            // 
            // buttonDoc
            // 
            buttonDoc.BackColor = Color.NavajoWhite;
            buttonDoc.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 163);
            buttonDoc.Location = new Point(246, 239);
            buttonDoc.Name = "buttonDoc";
            buttonDoc.Size = new Size(146, 50);
            buttonDoc.TabIndex = 5;
            buttonDoc.Text = "Đọc";
            buttonDoc.UseVisualStyleBackColor = false;
            buttonDoc.Click += buttonDoc_Click;
            // 
            // buttonThoat
            // 
            buttonThoat.BackColor = Color.NavajoWhite;
            buttonThoat.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 163);
            buttonThoat.Location = new Point(452, 239);
            buttonThoat.Name = "buttonThoat";
            buttonThoat.Size = new Size(146, 50);
            buttonThoat.TabIndex = 7;
            buttonThoat.Text = "Thoát";
            buttonThoat.UseVisualStyleBackColor = false;
            buttonThoat.Click += buttonThoat_Click;
            // 
            // buttonXoa
            // 
            buttonXoa.BackColor = Color.NavajoWhite;
            buttonXoa.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 163);
            buttonXoa.Location = new Point(41, 239);
            buttonXoa.Name = "buttonXoa";
            buttonXoa.Size = new Size(146, 50);
            buttonXoa.TabIndex = 6;
            buttonXoa.Text = "Xóa";
            buttonXoa.UseVisualStyleBackColor = false;
            buttonXoa.Click += buttonXoa_Click;
            // 
            // labelKq
            // 
            labelKq.BackColor = Color.BurlyWood;
            labelKq.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 163);
            labelKq.Location = new Point(299, 132);
            labelKq.Name = "labelKq";
            labelKq.Size = new Size(200, 31);
            labelKq.TabIndex = 4;
            labelKq.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Lab01_Bai03
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.OldLace;
            CancelButton = buttonThoat;
            ClientSize = new Size(633, 311);
            Controls.Add(labelKq);
            Controls.Add(buttonXoa);
            Controls.Add(buttonThoat);
            Controls.Add(buttonDoc);
            Controls.Add(labelKetQua);
            Controls.Add(textBoxNhapSoNguyen);
            Controls.Add(labelNhapSoNguyen);
            Controls.Add(labelHeading);
            Name = "Lab01_Bai03";
            Text = "Lab01_Bai03";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelHeading;
        private Label labelNhapSoNguyen;
        private TextBox textBoxNhapSoNguyen;
        private Label labelKetQua;
        private Button buttonDoc;
        private Button buttonThoat;
        private Button buttonXoa;
        private Label labelKq;
    }
}
