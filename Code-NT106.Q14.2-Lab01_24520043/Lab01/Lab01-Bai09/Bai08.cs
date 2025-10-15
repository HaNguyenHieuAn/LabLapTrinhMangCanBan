using System.Collections.Generic;

namespace Lab01_Bai09
{
 
    public partial class Bai08 : Form
    {
        List<string> danhSachMonAn;

        public Bai08()
        {
            InitializeComponent();
        }

        private void Bai08_Load(object sender, EventArgs e)
        {
            danhSachMonAn = new List<string>()
            {
                "Cơm tấm", "Xôi mặn", "Cơm gà xối mỡ",
                "Phở", "Bún thịt nướng", "Bún chả Hà Nội"
            };

            danhSachMonAn.Add("Ăn gì cũng được");
            danhSachMonAn.Add("Thêm món");

            comboBoxList.DataSource = danhSachMonAn;

            labelThemMon.Visible = false;
            textBoxThemMon.Visible = false;
            buttonThem.Visible = false;
        }

        public class MonAn
        {
            public string Name { get; set; }
        }

        private void buttonOK_Click(object sender, EventArgs e)
        {
            if (comboBoxList.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn một món ăn!", "Thông báo");
                return;
            }

            string luaChon = comboBoxList.SelectedItem.ToString();

            switch (luaChon)
            {

                case "Thêm món":
                    labelThemMon.Visible = true;
                    textBoxThemMon.Visible = true;
                    buttonThem.Visible = true;
                    textBoxThemMon.Focus(); // Di chuyển con trỏ vào ô nhập liệu
                    labelKq.Text = ""; // Xóa kết quả cũ nếu có
                    break;

                // Trường hợp 2: Chọn ngẫu nhiên một món
                case "Ăn gì cũng được":
                    // Tạo một danh sách tạm thời không chứa "Ăn gì cũng được" và "Thêm món"
                    List<string> monAnDeChon = new List<string>();
                    foreach (string mon in danhSachMonAn)
                    {
                        if (mon != "Ăn gì cũng được" && mon != "Thêm món")
                        {
                            monAnDeChon.Add(mon);
                        }
                    }

                    // Kiểm tra xem có món nào để chọn không
                    if (monAnDeChon.Count > 0)
                    {
                        Random rand = new Random();
                        int indexNgauNhien = rand.Next(monAnDeChon.Count);
                        labelKq.Text = monAnDeChon[indexNgauNhien];
                    }
                    else
                    {
                        labelKq.Text = "Menu trống!";
                    }
                    AnPhanThemMon(); // Ẩn các control thêm món đi
                    break;

                // Trường hợp 1: Chọn một món ăn cụ thể
                default:
                    labelKq.Text = luaChon;
                    AnPhanThemMon(); // Ẩn các control thêm món đi
                    break;
            }
        }

        private void buttonThem_Click(object sender, EventArgs e)
        {
            string monAnMoi = textBoxThemMon.Text.Trim(); // Lấy tên món và xóa khoảng trắng thừa

            if (danhSachMonAn.Contains(monAnMoi))
            {
                MessageBox.Show("Món này đã có trong menu!", "Thông báo");
                return;
            }

            // Thêm món ăn mới vào trước vị trí của "Ăn gì cũng được"
            int viTriChen = danhSachMonAn.IndexOf("Ăn gì cũng được");
            danhSachMonAn.Insert(viTriChen, monAnMoi);

            // Cập nhật lại DataSource cho ComboBox
            // Cần gán DataSource = null trước khi gán lại danh sách mới
            comboBoxList.DataSource = null;
            comboBoxList.DataSource = danhSachMonAn;

            MessageBox.Show("Đã thêm món \"" + monAnMoi + "\" vào menu!", "Thành công");

            // Xóa nội dung trong textbox và ẩn các control
            textBoxThemMon.Text = "";
            AnPhanThemMon();

            // Quay lại bước 1: Chọn món ăn vừa thêm
            comboBoxList.SelectedItem = monAnMoi;
        }

        private void AnPhanThemMon()
        {
            labelThemMon.Visible = false;
            textBoxThemMon.Visible = false;
            buttonThem.Visible = false;
        }

        private void buttonXoa_Click(object sender, EventArgs e)
        {
            comboBoxList.SelectedIndex = 0;
            textBoxThemMon.Text = "";
            labelKq.Text = "";
            AnPhanThemMon();
        }
        private void buttonThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        #region
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxNhapMonAn_TextChanged(object sender, EventArgs e)
        {

        }

        private void labelHeading_Click(object sender, EventArgs e)
        {

        }

        private void labelNhapMonAn_Click(object sender, EventArgs e)
        {

        }


        private void comboBoxList_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void labelThemMon_Click(object sender, EventArgs e)
        {

        }

        private void textBoxThemMon_TextChanged(object sender, EventArgs e)
        {

        }

        private void labelThucDonHomNay_Click(object sender, EventArgs e)
        {

        }

        private void labelKq_Click(object sender, EventArgs e)
        {

        }

        private void panelThucDon_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        #endregion

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
