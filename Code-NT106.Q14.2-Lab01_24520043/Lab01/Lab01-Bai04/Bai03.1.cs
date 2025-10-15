namespace Lab01_Bai04
{
    public partial class Bai03_1 : Form
    {
        public Bai03_1()
        {
            InitializeComponent();
        }

        private void labelNhapSoNguyen_Click(object sender, EventArgs e)
        {

        }

        private void Bai03_1_Load(object sender, EventArgs e)
        {

        }

        private void labelHeading_Click(object sender, EventArgs e)
        {

        }

        private void textBoxNhapSoNguyen_TextChanged(object sender, EventArgs e)
        {

        }

        private void labelKq_Click(object sender, EventArgs e)
        {
            
        }

        private void buttonDoc_Click(object sender, EventArgs e)
        {
            string input = textBoxNhapSoNguyen.Text.Trim();

            if (string.IsNullOrWhiteSpace(input))
            {
                MessageBox.Show("Vui lòng nhập một số nguyên.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!long.TryParse(input, out long number))
            {
                MessageBox.Show("Đầu vào không phải là một số nguyên hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (number < 0)
            {
                MessageBox.Show("Vui lòng nhập một số nguyên không âm.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (input.Length > 12)
            {
                MessageBox.Show("Vui lòng chỉ nhập số có tối đa 12 chữ số.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            string resultText = NumberToText(number);

            labelKq.Text = char.ToUpper(resultText[0]) + resultText.Substring(1);
        }

        private string NumberToText(long number)
        {
            if (number == 0) return "không";

            string[] chuSo = { "không", "một", "hai", "ba", "bốn", "năm", "sáu", "bảy", "tám", "chín" };
            string[] hang = { "", "nghìn", "triệu", "tỷ" };

            List<string> resultParts = new List<string>();

            int groupIndex = 0;
            while (number > 0)
            {
                long groupOfThree = number % 1000;
                number /= 1000;

                if (groupOfThree > 0)
                {
                    string groupText = ReadGroupOfThree(groupOfThree, chuSo);
                    string part = groupIndex > 0 ? $"{groupText} {hang[groupIndex]}" : groupText;
                    resultParts.Insert(0, part);
                }
             
                else if (number > 0 && resultParts.Count > 0)
                {
                   
                }

                groupIndex++;
            }

            return string.Join(" ", resultParts).Trim();
        }

        private string ReadGroupOfThree(long n, string[] chuSo)
        {
            List<string> parts = new List<string>();

            long tram = n / 100;
            long chuc = (n % 100) / 10;
            long donvi = n % 10;

            // Đọc hàng trăm
            if (tram > 0)
            {
                parts.Add(chuSo[tram]);
                parts.Add("trăm");
            }

            // Đọc hàng chục
            if (chuc > 1) 
            {
                parts.Add(chuSo[chuc]);
                parts.Add("mươi");
            }
            else if (chuc == 1) 
            {
                parts.Add("mười");
            }
            else if (chuc == 0 && donvi > 0 && tram > 0)
            {
                parts.Add("linh");
            }

            // Đọc hàng đơn vị
            if (donvi > 0)
            {
                if (donvi == 1 && chuc > 1)
                {
                    parts.Add("mốt");
                }
                else if (donvi == 5 && chuc > 0) 
                {
                    parts.Add("lăm");
                }
                else 
                {
                    parts.Add(chuSo[donvi]);
                }
            }

            return string.Join(" ", parts);
        }

        private void buttonXoa_Click(object sender, EventArgs e)
        {
            textBoxNhapSoNguyen.Text = "";
            labelKq.Text = "";
        }

        private void buttonThoat_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
