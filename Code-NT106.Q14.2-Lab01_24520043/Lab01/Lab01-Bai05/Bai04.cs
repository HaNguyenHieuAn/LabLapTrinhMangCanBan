using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace Lab01_Bai05
{
    public partial class Bai04 : Form
    {
        // --- CẤU TRÚC DỮ LIỆU SỬ DỤNG DICTIONARY ---

        // Dữ liệu phim: Tên -> (Giá vé chuẩn, Danh sách phòng)
        private Dictionary<string, (decimal StandardPrice, List<int> Rooms)> movies;
        // Dữ liệu loại ghế: Tên ghế -> Hệ số nhân giá
        private Dictionary<string, decimal> seatPriceMultipliers;
        // Dữ liệu vé đã bán: Tên phim -> (Phòng -> Danh sách ghế đã bán)
        private Dictionary<string, Dictionary<int, List<string>>> soldTickets;

        // --- BIẾN TRẠNG THÁI ---
        private List<Button> allSeatButtons;
        private List<string> currentlySelectedSeats;
        private string currentMovie = "";
        private int currentRoom = 0;
        public Bai04()
        {
            InitializeComponent();
        }

        private void Bai04_Load(object sender, EventArgs e)
        {
            InitializeData();
            LoadMovies();
            GroupSeatButtons();
            ResetSeatDisplay();
        }

        private void InitializeData()
        {
            movies = new Dictionary<string, (decimal, List<int>)>
            {
                { "Đào, phở và piano", (45000m, new List<int> { 1, 2, 3 }) },
                { "Mai", (100000m, new List<int> { 2, 3 }) },
                { "Gặp lại chị bầu", (70000m, new List<int> { 1 }) },
                { "Tarot", (90000m, new List<int> { 3 }) }
            };

            seatPriceMultipliers = new Dictionary<string, decimal>
            {
                { "A1", 0.25m }, { "A5", 0.25m }, { "C1", 0.25m }, { "C5", 0.25m }, // Vé vớt
                { "A2", 1.0m }, { "A3", 1.0m }, { "A4", 1.0m },                 // Vé thường
                { "C2", 1.0m }, { "C3", 1.0m }, { "C4", 1.0m },
                { "B1", 1.0m }, { "B5", 1.0m },                                 // Giả định B1, B5 là vé thường
                { "B2", 2.0m }, { "B3", 2.0m }, { "B4", 2.0m }                  // Vé VIP
            };

            soldTickets = new Dictionary<string, Dictionary<int, List<string>>>();
            foreach (var movie in movies)
            {
                var roomsForMovie = new Dictionary<int, List<string>>();
                foreach (var room in movie.Value.Rooms)
                {
                    roomsForMovie.Add(room, new List<string>());
                }
                soldTickets.Add(movie.Key, roomsForMovie);
            }

            currentlySelectedSeats = new List<string>();
        }

        private void GroupSeatButtons()
        {
            allSeatButtons = new List<Button>
            {
                buttonA1, buttonA2, buttonA3, buttonA4, buttonA5,
                buttonB1, buttonB2, buttonB3, buttonB4, buttonB5,
                buttonC1, buttonC2, buttonC3, buttonC4, buttonC5
            };
            // Đặt Tag cho mỗi button là tên ghế, ví dụ buttonA1 có Tag là "A1"
            foreach (var btn in allSeatButtons)
            {
                btn.Tag = btn.Name.Replace("button", "");
            }
        }

        private void LoadMovies()
        {
            comboBoxChonPhim.Items.AddRange(movies.Keys.ToArray());
        }

        //private void comboBoxChonPhim_SelectedIndexChanged(object sender, EventArgs e)
        //{
            
        //}

        private void Seat_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentMovie)) return; // Chưa chọn phim thì không làm gì

            Button clickedButton = sender as Button;
            string seatName = clickedButton.Tag.ToString();

            // Nếu ghế đang được chọn -> Bỏ chọn
            if (currentlySelectedSeats.Contains(seatName))
            {
                currentlySelectedSeats.Remove(seatName);
                clickedButton.BackColor = Color.White; // Màu mặc định
            }
            // Nếu ghế chưa được chọn -> Thêm vào danh sách chọn
            else
            {
                currentlySelectedSeats.Add(seatName);
                clickedButton.BackColor = Color.LightSkyBlue; // Màu ghế đang chọn
            }

            // Cập nhật tổng tiền sau mỗi lần chọn/bỏ chọn
            UpdateTotalPrice();
        }

        private void UpdateTotalPrice()
        {
            if (string.IsNullOrEmpty(currentMovie) || currentlySelectedSeats.Count == 0)
            {
                labelThanhTien.Text = "Thành tiền: 0đ";
                return;
            }

            decimal standardPrice = movies[currentMovie].StandardPrice;
            decimal totalAmount = 0;

            foreach (string seatName in currentlySelectedSeats)
            {
                decimal multiplier = seatPriceMultipliers[seatName];
                totalAmount += standardPrice * multiplier;
            }

            // Định dạng tiền tệ VNĐ
            CultureInfo culture = new CultureInfo("vi-VN");
            labelThanhTien.Text = $"Thành tiền: {totalAmount.ToString("c0", culture)}";
        }

        private void UpdateSeatDisplay()
        {
            currentlySelectedSeats.Clear();
            UpdateTotalPrice();

            List<string> soldSeatsInRoom = soldTickets[currentMovie][currentRoom];

            foreach (var btn in allSeatButtons)
            {
                string seatName = btn.Tag.ToString();
                if (soldSeatsInRoom.Contains(seatName))
                {
                    btn.BackColor = Color.Red; // Màu ghế đã bán
                    btn.Enabled = false;
                }
                else
                {
                    btn.BackColor = Color.White; // Màu ghế trống
                    btn.Enabled = true;
                }
            }
        }

        private void ResetSeatDisplay()
        {
            currentlySelectedSeats.Clear();
            UpdateTotalPrice();
            foreach (var btn in allSeatButtons)
            {
                btn.BackColor = Color.WhiteSmoke;
                btn.Enabled = false;
            }
        }


        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panelHeading_Paint(object sender, PaintEventArgs e)
        {

        }

        private void labelChonPhim_Click(object sender, EventArgs e)
        {

        }

        private void comboBoxChonPhim_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxChonPhim.SelectedItem == null) return;

            currentMovie = comboBoxChonPhim.SelectedItem.ToString();
            var movieInfo = movies[currentMovie];

            // Yêu cầu người dùng chọn phòng
            string roomPrompt = $"Phim '{currentMovie}' có ở các phòng: {string.Join(", ", movieInfo.Rooms)}. Vui lòng chọn 1 phòng:";
            string roomInput = Interaction.InputBox(roomPrompt, "Chọn phòng chiếu", movieInfo.Rooms.First().ToString());

            if (int.TryParse(roomInput, out int selectedRoom) && movieInfo.Rooms.Contains(selectedRoom))
            {
                currentRoom = selectedRoom;
                // Cập nhật lại giao diện ghế cho phim và phòng đã chọn
                UpdateSeatDisplay();
            }
            else
            {
                MessageBox.Show("Phòng chiếu không hợp lệ. Vui lòng chọn lại phim.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                comboBoxChonPhim.SelectedIndex = -1; // Reset lựa chọn
                ResetSeatDisplay();
            }
        }

        private void labelChonGhe_Click(object sender, EventArgs e)
        {

        }

        private void labelScreen_Click(object sender, EventArgs e)
        {

        }

        private void labelThanhTien_Click(object sender, EventArgs e)
        {

        }

        private void buttonThanhToan_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra điều kiện cơ bản
            if (string.IsNullOrEmpty(currentMovie) || currentlySelectedSeats.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn phim và ít nhất một ghế để thanh toán.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // 2. YÊU CẦU NHẬP HỌ TÊN (Bổ sung)
            string customerName = Interaction.InputBox("Vui lòng nhập họ và tên khách hàng:", "Thông tin khách hàng");

            // 3. KIỂM TRA HỌ TÊN (Bổ sung)
            if (string.IsNullOrWhiteSpace(customerName))
            {
                MessageBox.Show("Họ và tên không được để trống. Vui lòng thử lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Dừng quá trình thanh toán nếu không nhập tên
            }

            // 4. HIỂN THỊ HÓA ĐƠN CHI TIẾT ĐỂ XÁC NHẬN (Cập nhật)
            string seats = string.Join(", ", currentlySelectedSeats);
            string confirmationMessage = "--- VUI LÒNG XÁC NHẬN THÔNG TIN ---\n\n" +
                                       $"Họ và tên: {customerName}\n" +
                                       $"Phim: {currentMovie}\n" +
                                       $"Phòng: {currentRoom}\n" +
                                       $"Ghế: {seats}\n\n" +
                                       $"{labelThanhTien.Text}\n";

            DialogResult result = MessageBox.Show(confirmationMessage, "Xác nhận thanh toán", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

            // 5. XỬ LÝ KẾT QUẢ
            if (result == DialogResult.OK)
            {
                // Thêm các vé đã chọn vào danh sách đã bán
                soldTickets[currentMovie][currentRoom].AddRange(currentlySelectedSeats);

                // Xuất thông báo thanh toán thành công với đầy đủ thông tin
                MessageBox.Show("Thanh toán thành công! Vé đã được ghi nhận.", "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Reset lại giao diện cho lần chọn tiếp theo
                comboBoxChonPhim.SelectedIndex = -1;
                currentMovie = "";
                currentRoom = 0;
                ResetSeatDisplay();
            }
        }
    }
}
