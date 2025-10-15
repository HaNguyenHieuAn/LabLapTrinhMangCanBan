namespace Lab01_Bai03
{
    public partial class Bai03 : Form


    {
        public Bai03()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void labelSoNguyena_Click(object sender, EventArgs e)
        {

        }

        private void buttonDoc_Click(object sender, EventArgs e)
        {
            string ketqua;
            Console.WriteLine(textBoxNhapSoNguyen.Text);
            switch (int.Parse(textBoxNhapSoNguyen.Text))
            {
                case 0:
                    ketqua = "Không";
                    labelKq.Text = ketqua;
                    break;
                case 1:
                    ketqua = "Một";
                    labelKq.Text = ketqua;
                    break;
                case 2:
                    ketqua = "Hai";
                    labelKq.Text = ketqua;
                    break;
                case 3:
                    ketqua = "Ba";
                    labelKq.Text = ketqua;
                    break;
                case 4:
                    ketqua = "Bốn";
                    labelKq.Text = ketqua;
                    break;
                case 5:
                    ketqua = "Năm";
                    labelKq.Text = ketqua;
                    break;
                case 6:
                    ketqua = "Sáu";
                    labelKq.Text = ketqua;
                    break;
                case 7:
                    ketqua = "Bảy";
                    labelKq.Text = ketqua;
                    break;
                case 8:
                    ketqua = "Tám";
                    labelKq.Text = ketqua;
                    break;
                case 9:
                    ketqua = "Chín";
                    labelKq.Text = ketqua;
                    break;
            }
        }

        private void buttonXoa_Click(object sender, EventArgs e)
        {
            textBoxNhapSoNguyen.Text = "";
            labelKetQua.Text = "";
        }

        private void buttonThoat_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void textBoxNhapSoNguyen_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
