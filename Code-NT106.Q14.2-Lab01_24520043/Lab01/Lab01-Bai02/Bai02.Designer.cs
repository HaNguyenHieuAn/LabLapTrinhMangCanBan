
namespace Lab01_Bai02
{
    partial class Bai02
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
            labelSoThuNhat = new Label();
            labelSoThuHai = new Label();
            labelSoThuBa = new Label();
            textBoxSo1 = new TextBox();
            textBoxSo2 = new TextBox();
            textBoxSo3 = new TextBox();
            labelKetQua = new Label();
            labelSoLonNhat = new Label();
            labelSoNhoNhat = new Label();
            labelKqSln = new Label();
            labelKqSnn = new Label();
            buttonXoa = new Button();
            buttonExit = new Button();
            buttonTim = new Button();
            SuspendLayout();
            // 
            // labelHeading
            // 
            labelHeading.AutoSize = true;
            labelHeading.BackColor = Color.FromArgb(255, 192, 128);
            labelHeading.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 163);
            labelHeading.Location = new Point(189, 0);
            labelHeading.Name = "labelHeading";
            labelHeading.Size = new Size(529, 30);
            labelHeading.TabIndex = 0;
            labelHeading.Text = " TÌM SỐ LỚN NHẤT VÀ SỐ NHỎ NHẤT TRONG 3 SỐ";
            labelHeading.Click += labelHeading_Click;
            // 
            // labelSoThuNhat
            // 
            labelSoThuNhat.AutoSize = true;
            labelSoThuNhat.BackColor = Color.OldLace;
            labelSoThuNhat.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 163);
            labelSoThuNhat.Location = new Point(32, 75);
            labelSoThuNhat.Name = "labelSoThuNhat";
            labelSoThuNhat.Size = new Size(128, 30);
            labelSoThuNhat.TabIndex = 4;
            labelSoThuNhat.Text = "Số thứ nhất:";
            // 
            // labelSoThuHai
            // 
            labelSoThuHai.AutoSize = true;
            labelSoThuHai.BackColor = Color.OldLace;
            labelSoThuHai.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 163);
            labelSoThuHai.Location = new Point(32, 115);
            labelSoThuHai.Name = "labelSoThuHai";
            labelSoThuHai.Size = new Size(115, 30);
            labelSoThuHai.TabIndex = 5;
            labelSoThuHai.Text = "Số thứ hai:";
            // 
            // labelSoThuBa
            // 
            labelSoThuBa.AutoSize = true;
            labelSoThuBa.BackColor = Color.OldLace;
            labelSoThuBa.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 163);
            labelSoThuBa.Location = new Point(32, 160);
            labelSoThuBa.Name = "labelSoThuBa";
            labelSoThuBa.Size = new Size(109, 30);
            labelSoThuBa.TabIndex = 6;
            labelSoThuBa.Text = "Số thứ ba:";
            // 
            // textBoxSo1
            // 
            textBoxSo1.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 163);
            textBoxSo1.Location = new Point(189, 75);
            textBoxSo1.Name = "textBoxSo1";
            textBoxSo1.Size = new Size(182, 33);
            textBoxSo1.TabIndex = 7;
            textBoxSo1.TextChanged += textSo1_TextChanged;
            // 
            // textBoxSo2
            // 
            textBoxSo2.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 163);
            textBoxSo2.Location = new Point(189, 122);
            textBoxSo2.Name = "textBoxSo2";
            textBoxSo2.Size = new Size(182, 33);
            textBoxSo2.TabIndex = 8;
            textBoxSo2.TextChanged += textBoxSo2_TextChanged;
            // 
            // textBoxSo3
            // 
            textBoxSo3.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 163);
            textBoxSo3.Location = new Point(189, 167);
            textBoxSo3.Name = "textBoxSo3";
            textBoxSo3.Size = new Size(182, 33);
            textBoxSo3.TabIndex = 9;
            textBoxSo3.TextChanged += textBoxSo3_TextChanged;
            // 
            // labelKetQua
            // 
            labelKetQua.AutoSize = true;
            labelKetQua.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 163);
            labelKetQua.Location = new Point(651, 66);
            labelKetQua.Name = "labelKetQua";
            labelKetQua.Size = new Size(92, 30);
            labelKetQua.TabIndex = 1;
            labelKetQua.Text = "Kết quả:";
            // 
            // labelSoLonNhat
            // 
            labelSoLonNhat.AutoSize = true;
            labelSoLonNhat.BackColor = Color.OldLace;
            labelSoLonNhat.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 163);
            labelSoLonNhat.Location = new Point(538, 113);
            labelSoLonNhat.Name = "labelSoLonNhat";
            labelSoLonNhat.Size = new Size(126, 30);
            labelSoLonNhat.TabIndex = 2;
            labelSoLonNhat.Text = "Số lớn nhất:";
            // 
            // labelSoNhoNhat
            // 
            labelSoNhoNhat.AutoSize = true;
            labelSoNhoNhat.BackColor = Color.OldLace;
            labelSoNhoNhat.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 163);
            labelSoNhoNhat.Location = new Point(538, 158);
            labelSoNhoNhat.Name = "labelSoNhoNhat";
            labelSoNhoNhat.Size = new Size(132, 30);
            labelSoNhoNhat.TabIndex = 3;
            labelSoNhoNhat.Text = "Số nhỏ nhất:";
            // 
            // labelKqSln
            // 
            labelKqSln.BackColor = Color.BurlyWood;
            labelKqSln.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 163);
            labelKqSln.Location = new Point(670, 112);
            labelKqSln.Name = "labelKqSln";
            labelKqSln.Size = new Size(195, 31);
            labelKqSln.TabIndex = 13;
            labelKqSln.TextAlign = ContentAlignment.MiddleCenter;
            labelKqSln.Click += labelKqSln_Click;
            // 
            // labelKqSnn
            // 
            labelKqSnn.BackColor = Color.BurlyWood;
            labelKqSnn.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 163);
            labelKqSnn.Location = new Point(670, 157);
            labelKqSnn.Name = "labelKqSnn";
            labelKqSnn.Size = new Size(195, 31);
            labelKqSnn.TabIndex = 14;
            labelKqSnn.TextAlign = ContentAlignment.MiddleCenter;
            labelKqSnn.Click += labelKqSnn_Click;
            // 
            // buttonXoa
            // 
            buttonXoa.BackColor = Color.NavajoWhite;
            buttonXoa.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 163);
            buttonXoa.Location = new Point(102, 235);
            buttonXoa.Name = "buttonXoa";
            buttonXoa.Size = new Size(146, 50);
            buttonXoa.TabIndex = 11;
            buttonXoa.Text = "Xóa";
            buttonXoa.UseVisualStyleBackColor = false;
            buttonXoa.Click += buttonXoa_Click_1;
            // 
            // buttonExit
            // 
            buttonExit.BackColor = Color.NavajoWhite;
            buttonExit.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 163);
            buttonExit.Location = new Point(661, 235);
            buttonExit.Name = "buttonExit";
            buttonExit.Size = new Size(146, 50);
            buttonExit.TabIndex = 12;
            buttonExit.Text = "Thoát";
            buttonExit.UseVisualStyleBackColor = false;
            buttonExit.Click += buttonExit_Click;
            // 
            // buttonTim
            // 
            buttonTim.BackColor = Color.NavajoWhite;
            buttonTim.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 163);
            buttonTim.Location = new Point(381, 235);
            buttonTim.Name = "buttonTim";
            buttonTim.Size = new Size(146, 50);
            buttonTim.TabIndex = 10;
            buttonTim.Text = "Tìm";
            buttonTim.UseVisualStyleBackColor = false;
            buttonTim.Click += buttonTim_Click_1;
            // 
            // Bai02
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.OldLace;
            CancelButton = buttonExit;
            ClientSize = new Size(884, 311);
            Controls.Add(buttonTim);
            Controls.Add(buttonExit);
            Controls.Add(buttonXoa);
            Controls.Add(labelKqSnn);
            Controls.Add(labelKqSln);
            Controls.Add(labelSoNhoNhat);
            Controls.Add(labelSoLonNhat);
            Controls.Add(labelKetQua);
            Controls.Add(textBoxSo3);
            Controls.Add(textBoxSo2);
            Controls.Add(textBoxSo1);
            Controls.Add(labelSoThuBa);
            Controls.Add(labelSoThuHai);
            Controls.Add(labelSoThuNhat);
            Controls.Add(labelHeading);
            Name = "Bai02";
            Text = "Bai02";
            Load += Bai02_Load;
            ResumeLayout(false);
            PerformLayout();
        }



        #endregion

        private Label labelHeading;
        private Label labelSoThuNhat;
        private Label labelSoThuHai;
        private Label labelSoThuBa;
        private TextBox textBoxSo1;
        private TextBox textBoxSo2;
        private TextBox textBoxSo3;
        private Label labelKetQua;
        private Label labelSoLonNhat;
        private Label labelSoNhoNhat;
        private Label labelKqSln;
        private Label labelKqSnn;
        private Button buttonXoa;
        private Button buttonExit;
        private Button buttonTim;
    }
}
