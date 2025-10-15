using System.Text;

namespace Lab01_Bai06
{
    public partial class Bai05 : Form
    {
        public Bai05()
        {
            InitializeComponent();
        }

        private void labelHeading_Click(object sender, EventArgs e)
        {

        }

        private void Bai05_Load(object sender, EventArgs e)
        {
            comboBoxCachTinh.Items.Add("Bảng cửu chương");
            comboBoxCachTinh.Items.Add("Tính toán Giá trị");
            comboBoxCachTinh.SelectedIndex = 0;
        }

        private void labelSoNguyenA_Click(object sender, EventArgs e)
        {

        }

        private void labelSoNguyenB_Click(object sender, EventArgs e)
        {

        }

        private void textBoxSoNguyenA_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxSoNguyenB_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonTinhGT_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBoxSoNguyenA.Text, out int A) || !int.TryParse(textBoxSoNguyenB.Text, out int B))
            {
                MessageBox.Show("Vui lòng nhập số nguyên hợp lệ cho A và B.", "Lỗi đầu vào", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (comboBoxCachTinh.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn một chức năng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string choice = comboBoxCachTinh.SelectedItem.ToString();
            var resultBuilder = new StringBuilder();

            if (choice == "Bảng cửu chương")
            {
                int number = B - A;
                resultBuilder.AppendLine($"--- Bảng cửu chương của {number} (B-A) ---");
                for (int i = 1; i <= 10; i++)
                {
                    resultBuilder.AppendLine($"{number} x {i} = {number * i}");
                }
            }
            else if (choice == "Tính toán Giá trị")
            {
                int diff = A - B;
                resultBuilder.AppendLine($"Giá trị (A - B) = {diff}");
                if (diff < 0)
                {
                    resultBuilder.AppendLine($"{diff}! = Không xác định (giai thừa của số âm).");
                }
                else if (diff > 20)
                {
                    resultBuilder.AppendLine($"{diff}! = Quá lớn để hiển thị (lớn hơn 20!).");
                }
                else
                {
                    long factorial = 1;
                    
                    for (int i = 1; i <= diff; i++)
                    {
                        factorial *= i;
                    }
                    resultBuilder.AppendLine($"{diff}! = {factorial:N0}"); 
                }

                resultBuilder.AppendLine("------------------------------------");

                if (B < 0)
                {
                    resultBuilder.AppendLine($"Tổng S = Không tính được do B = {B} < 0.");
                }
                else
                {
                    double sumS = 0;
                    for (int i = 1; i <= B; i++)
                    {
                        sumS += Math.Pow(A, i);
                    }
                    resultBuilder.AppendLine($"Tổng S = A^1 + ... + A^{B} = {sumS:N0}");
                }
            }

            labelKq.Text = resultBuilder.ToString();
        }

        private void buttonXoa_Click(object sender, EventArgs e)
        {
            textBoxSoNguyenA.Text = "";
            textBoxSoNguyenB.Text = "";
            labelKq.Text = "";
            textBoxSoNguyenA.Focus();
        }

        private void buttonThoat_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void labelKetQua_Click(object sender, EventArgs e)
        {

        }

        private void labelKq_Click(object sender, EventArgs e)
        {

        }

        private void comboBoxCachTinh_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
