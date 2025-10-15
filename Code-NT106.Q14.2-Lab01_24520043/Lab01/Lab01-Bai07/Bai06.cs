using System.Globalization;

namespace Lab01_Bai07
{
    public partial class Bai06 : Form
    {
        public Bai06()
        {
            InitializeComponent();
        }

        private void textBoxNhapSoNguyen_TextChanged(object sender, EventArgs e)
        {

        }

        private void Bai06_Load(object sender, EventArgs e)
        {

        }

        private void labelHeading_Click(object sender, EventArgs e)
        {

        }

        private void labelNhapNamSinh_Click(object sender, EventArgs e)
        {

        }

        private void labelKetQua_Click(object sender, EventArgs e)
        {

        }

        private void labelKQ_Click(object sender, EventArgs e)
        {

        }

        private void buttonOK_Click(object sender, EventArgs e)
        {
            string inputDate = textBoxNhapSoNguyen.Text.Trim();

            if (!DateTime.TryParseExact(inputDate, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime birthDate))
            {
                MessageBox.Show("Định dạng ngày sinh không hợp lệ. Vui lòng nhập theo dạng dd/MM/yyyy (ví dụ: 25/12/2000).", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int day = birthDate.Day;
            int month = birthDate.Month;

            string zodiacSign = "";

            if ((month == 3 && day >= 21) || (month == 4 && day <= 20))
            {
                zodiacSign = "Bạch Dương";
            }
            else if ((month == 4 && day >= 21) || (month == 5 && day <= 21))
            {
                zodiacSign = "Kim Ngưu";
            }
            else if ((month == 5 && day >= 22) || (month == 6 && day <= 21))
            {
                zodiacSign = "Song Tử";
            }
            else if ((month == 6 && day >= 22) || (month == 7 && day <= 22))
            {
                zodiacSign = "Cự Giải";
            }
            else if ((month == 7 && day >= 23) || (month == 8 && day <= 22))
            {
                zodiacSign = "Sư Tử";
            }
            else if ((month == 8 && day >= 23) || (month == 9 && day <= 23))
            {
                zodiacSign = "Xử Nữ";
            }
            else if ((month == 9 && day >= 24) || (month == 10 && day <= 23))
            {
                zodiacSign = "Thiên Bình";
            }
            else if ((month == 10 && day >= 24) || (month == 11 && day <= 22))
            {
                zodiacSign = "Thần Nông (Bọ Cạp)";
            }
            else if ((month == 11 && day >= 23) || (month == 12 && day <= 21))
            {
                zodiacSign = "Nhân Mã";
            }
            else if ((month == 12 && day >= 22) || (month == 1 && day <= 20))
            {
                zodiacSign = "Ma Kết";
            }
            else if ((month == 1 && day >= 21) || (month == 2 && day <= 19))
            {
                zodiacSign = "Bảo Bình";
            }
            else if ((month == 2 && day >= 20) || (month == 3 && day <= 20))
            {
                zodiacSign = "Song Ngư";
            }

            if (!string.IsNullOrEmpty(zodiacSign))
            {
                labelKQ.Text = "Cung hoàng đạo của bạn là: " + zodiacSign;
            }
            else
            {
                labelKQ.Text = "Không thể xác định cung hoàng đạo.";
            }
        }

        private void buttonXoa_Click(object sender, EventArgs e)
        {
            textBoxNhapSoNguyen.Text = "";
            labelKQ.Text = "";
        }

        private void buttonThoat_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
