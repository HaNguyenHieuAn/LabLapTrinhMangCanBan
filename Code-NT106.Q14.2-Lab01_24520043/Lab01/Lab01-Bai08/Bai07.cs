using System.Text;

namespace Lab01_Bai08
{
    public partial class Bai07 : Form
    {
        public Bai07()
        {
            InitializeComponent();
        }

        private void Bai07_Load(object sender, EventArgs e)
        {

        }

        private void labelHeading_Click(object sender, EventArgs e)
        {

        }

        private void textBoxNhapHoTen_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxHoten_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxDiemThanhPhan_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxDiemCaoNhat_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxDiemThapNhat_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxDiemTrungBinh_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxSoMonDau_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxSoMonKhongDau_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxXepLoai_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonXuatThongTin_Click(object sender, EventArgs e)
        {
            string input = textBoxNhapHoTen.Text.Trim();
            if (string.IsNullOrWhiteSpace(input))
            {
                MessageBox.Show("Vui lòng nhập thông tin.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Tách chuỗi thành các phần tử dựa trên dấu phẩy ','
            string[] parts = input.Split(',');

            // Kiểm tra format cơ bản: phải có ít nhất tên và 1 điểm
            if (parts.Length < 2)
            {
                MessageBox.Show("Đã nhập sai format. Yêu cầu: Họ và tên, điểm 1, điểm 2,...", "Lỗi Format", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Lấy tên sinh viên
            string studentName = parts[0].Trim();

            // Chuyển đổi các phần tử điểm từ chuỗi sang số (double)
            var scores = new List<double>();
            for (int i = 1; i < parts.Length; i++)
            {
                // Thử chuyển đổi, nếu thành công và điểm hợp lệ (0-10) thì thêm vào danh sách
                if (double.TryParse(parts[i].Trim(), out double score) && score >= 0 && score <= 10)
                {
                    scores.Add(score);
                }
                else
                {
                    // Nếu có bất kỳ phần tử nào không phải là số hợp lệ -> báo lỗi và dừng lại
                    MessageBox.Show($"Đã nhập sai format hoặc điểm '{parts[i].Trim()}' không hợp lệ.", "Lỗi Format", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            // Nếu không có điểm nào hợp lệ được tìm thấy
            if (scores.Count == 0)
            {
                MessageBox.Show("Không tìm thấy điểm số hợp lệ nào.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Nếu mọi thứ hợp lệ, thông báo cho người dùng
            MessageBox.Show("Đã nhập đúng format!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);


            // --- BƯỚC 2: TÍNH TOÁN CÁC GIÁ TRỊ ---

            // Điểm trung bình, cao nhất, thấp nhất
            double averageScore = scores.Average();
            double maxScore = scores.Max();
            double minScore = scores.Min();

            // Đếm số môn đậu/rớt (giả sử điểm đậu >= 5)
            int passCount = 0;
            int failCount = 0;
            foreach (double score in scores)
            {
                if (score >= 5.0)
                    passCount++;
                else
                    failCount++;
            }

            // Xếp loại sinh viên
            string classification = "";
            if (averageScore >= 8 && minScore >= 6.5)
            {
                classification = "Giỏi";
            }
            else if (averageScore >= 6.5 && minScore >= 5)
            {
                classification = "Khá";
            }
            else if (averageScore >= 5 && minScore >= 3.5)
            {
                classification = "Trung bình";
            }
            else if (averageScore >= 3.5 && minScore >= 2)
            {
                classification = "Yếu";
            }
            else
            {
                classification = "Kém";
            }

            // --- BƯỚC 3: HIỂN THỊ KẾT QUẢ RA GIAO DIỆN ---

            // Hiển thị tên
            textBoxHoten.Text = studentName;

            // Hiển thị danh sách điểm thành phần
            var scoreListBuilder = new StringBuilder();
            for (int i = 0; i < scores.Count; i++)
            {
                scoreListBuilder.Append($"Môn {i + 1}: {scores[i]}   ");
            }
            textBoxDiemThanhPhan.Text = scoreListBuilder.ToString().Trim();

            // Hiển thị các kết quả tính toán
            textBoxDiemCaoNhat.Text = maxScore.ToString();
            textBoxDiemThapNhat.Text = minScore.ToString();
            textBoxDiemTrungBinh.Text = averageScore.ToString("F2"); // F2: làm tròn 2 chữ số thập phân
            textBoxSoMonDau.Text = passCount.ToString();
            textBoxSoMonKhongDau.Text = failCount.ToString();
            textBoxXepLoai.Text = classification;
        }

        private void buttonXoa_Click(object sender, EventArgs e)
        {
            textBoxNhapHoTen.Text = "";
            textBoxHoten.Text = "";
            textBoxDiemThanhPhan.Text = "";
            textBoxDiemCaoNhat.Text = "";
            textBoxDiemThapNhat.Text = "";
            textBoxDiemTrungBinh.Text = "";
            textBoxSoMonDau.Text = "";
            textBoxSoMonKhongDau.Text = "";
            textBoxXepLoai.Text = "";
            textBoxNhapHoTen.Focus();
        }

        private void buttonThoat_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
