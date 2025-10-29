using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab02_Bai05
{
    public partial class Bai05 : Form
    {
        private class Movie
        {
            public string Title { get; set; } = "";
            public decimal BasePrice { get; set; }      // Giá vé chuẩn
            public string Room { get; set; } = "";
            public int Seat { get; set; }               // Sức chứa
            public int Sold { get; set; }               // Đã bán

            // Derived
            public int Remain => Math.Max(0, Seat - Sold);
            public decimal Revenue => Sold * BasePrice;
            public double SellThrough => Seat == 0 ? 0 : (double)Sold / Seat; // 0..1
            public int Rank { get; set; }              // set sau khi xếp hạng
        }

        private readonly List<Movie> _bufferToWrite = new(); // danh sách đang thêm (bên trái)
        private List<Movie> _loaded = new();                 // danh sách đã đọc từ input5.txt
        private readonly string _inputPath = Path.Combine(Application.StartupPath, "input5.txt");
        private readonly string _outputPath = Path.Combine(Application.StartupPath, "output5.txt");

        public Bai05()
        {
            InitializeComponent();
            richTextBox1.ReadOnly = true;
            richTextBox1.WordWrap = false;
            progressBar_TienTrinh.Minimum = 0;
            progressBar_TienTrinh.Maximum = 100;
            progressBar_TienTrinh.Value = 0;
        }
        public Bai05(Point location, Size size)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.Manual;
            this.Location = location;
        }

        private static bool TryParseInt(string s, out int v)
        {
            return int.TryParse((s ?? "").Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out v);
        }

        private static bool TryParseMoney(string s, out decimal v)
        {
            s = (s ?? "").Trim().Replace(',', '.'); // chấp nhận , hoặc .
            return decimal.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out v) && v >= 0;
        }

        private static string Money(decimal d) => d.ToString("N0", CultureInfo.InvariantCulture);
        private static string Pct(double x) => (x * 100.0).ToString("0.##", CultureInfo.InvariantCulture) + " %";

        private void AppendPreview(IEnumerable<Movie> list, bool withStats = false)
        {
            var sb = new StringBuilder();
            foreach (var m in list)
            {
                if (!withStats)
                {
                    sb.AppendLine($"{m.Title}");
                    sb.AppendLine($"{m.BasePrice}");
                    sb.AppendLine($"{m.Room}");
                    sb.AppendLine($"{m.Seat}");
                    sb.AppendLine($"{m.Sold}");
                }
                else
                {
                    sb.AppendLine($"{m.Title}");
                    sb.AppendLine($"Room: {m.Room}");
                    sb.AppendLine($"Price: {Money(m.BasePrice)} | Sold: {m.Sold} / {m.Seat} | Remain: {m.Remain}");
                    sb.AppendLine($"Sell-through: {Pct(m.SellThrough)} | Revenue: {Money(m.Revenue)} | Rank: {m.Rank}");
                }
                sb.AppendLine();
            }
            richTextBox1.Text = sb.ToString();
        }
        private void UpdateTotals(IEnumerable<Movie> list)
        {
            var movies = list.ToList();
            textBox_TongPhim.Text = movies.Count.ToString();
            textBox_TongDaBan.Text = movies.Sum(m => m.Sold).ToString();
            textBox_TongCon.Text = movies.Sum(m => m.Remain).ToString();
            textBox_TongDoanhThu.Text = Money(movies.Sum(m => m.Revenue));
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }
        //WriteFile
        private void button_Write_Click(object sender, EventArgs e)
        
            => button_WriteInput_Click(sender, e);
        
        //ReadFile
        private void button2_Click(object sender, EventArgs e)
        
            => button_ReadInput_Click(sender, e);
        

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void button_Add_Click(object sender, EventArgs e)
        {
            string title = (textBox1.Text ?? "").Trim();
            string room = (textBox3.Text ?? "").Trim();

            if (string.IsNullOrWhiteSpace(title)) { MessageBox.Show("Name không được rỗng."); return; }
            if (string.IsNullOrWhiteSpace(room)) { MessageBox.Show("Room không được rỗng."); return; }

            if (!TryParseMoney(textBox2.Text, out decimal price))
            {
                MessageBox.Show("Price phải là số không âm."); return;
            }
            if (!TryParseInt(textBox4.Text, out int seat) || seat < 0)
            {
                MessageBox.Show("Seat phải là số nguyên không âm."); return;
            }
            if (!TryParseInt(textBox5.Text, out int sold) || sold < 0)
            {
                MessageBox.Show("Sold phải là số nguyên không âm."); return;
            }
            if (sold > seat)
            {
                MessageBox.Show("Sold không được lớn hơn Seat."); return;
            }

            _bufferToWrite.Add(new Movie
            {
                Title = title,
                BasePrice = price,
                Room = room,
                Seat = seat,
                Sold = sold
            });

            AppendPreview(_bufferToWrite, withStats: false);

            // clear nhập
            textBox1.Clear(); textBox2.Clear(); textBox3.Clear(); textBox4.Clear(); textBox5.Clear();
            textBox1.Focus();
        }

        private void button_Clear_Click(object sender, EventArgs e)
        {
            textBox1.Clear(); textBox2.Clear(); textBox3.Clear(); textBox4.Clear(); textBox5.Clear();
        }

        private void button_WriteInput_Click(object sender, EventArgs e)
        {
            if (_bufferToWrite.Count == 0)
            {
                MessageBox.Show("Chưa có dữ liệu để ghi. Hãy Add trước.");
                return;
            }

            try
            {
                var sb = new StringBuilder();
                foreach (var m in _bufferToWrite)
                {
                    sb.AppendLine(m.Title);
                    sb.AppendLine(m.BasePrice.ToString(CultureInfo.InvariantCulture));
                    sb.AppendLine(m.Room);
                    sb.AppendLine(m.Seat.ToString(CultureInfo.InvariantCulture));
                    sb.AppendLine(m.Sold.ToString(CultureInfo.InvariantCulture));
                    sb.AppendLine(); // ngăn cách
                }
                File.WriteAllText(_inputPath, sb.ToString(), new UTF8Encoding(false));
                MessageBox.Show($"Đã ghi input vào:\n{_inputPath}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi ghi input: " + ex.Message);
            }
        }

        private void button_ReadInput_Click(object sender, EventArgs e)
        {
            try
            {
                if (!File.Exists(_inputPath))
                {
                    MessageBox.Show($"Không tìm thấy file input: {_inputPath}");
                    return;
                }

                string content = File.ReadAllText(_inputPath, Encoding.UTF8);

                // Tách block theo dòng trống
                var blocks = Regex.Split(content.Trim(), @"\r?\n\s*\r?\n+")
                                  .Select(b => b.Replace("\r\n", "\n"))
                                  .Where(b => !string.IsNullOrWhiteSpace(b))
                                  .ToList();

                var list = new List<Movie>();
                int lineErr = 0;

                foreach (var blk in blocks)
                {
                    var lines = blk.Split('\n');
                    if (lines.Length < 5) { lineErr++; continue; }

                    string title = lines[0].Trim();
                    string priceS = lines[1].Trim();
                    string room = lines[2].Trim();
                    string seatS = lines[3].Trim();
                    string soldS = lines[4].Trim();

                    if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(room)) { lineErr++; continue; }
                    if (!TryParseMoney(priceS, out decimal price)) { lineErr++; continue; }
                    if (!TryParseInt(seatS, out int seat) || seat < 0) { lineErr++; continue; }
                    if (!TryParseInt(soldS, out int sold) || sold < 0 || sold > seat) { lineErr++; continue; }

                    list.Add(new Movie { Title = title, BasePrice = price, Room = room, Seat = seat, Sold = sold });
                }

                _loaded = list;
                AppendPreview(_loaded, withStats: false);
                UpdateTotals(_loaded);

                string msg = $"Đã đọc {_loaded.Count} phim.";
                if (lineErr > 0) msg += $"\nBỏ qua {lineErr} khối do định dạng/giá trị không hợp lệ.";
                MessageBox.Show(msg);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đọc input: " + ex.Message);
            }
        }

        private void textBox_TongPhim_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox_TongDaBan_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox_TongCon_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox_TongDoanhThu_TextChanged(object sender, EventArgs e)
        {

        }

        private void button_Compute_Click(object sender, EventArgs e)
        {
            if (_loaded == null || _loaded.Count == 0)
            {
                MessageBox.Show("Chưa có dữ liệu. Hãy Read input trước!");
                return;
            }

            var sorted = _loaded.OrderByDescending(m => m.Revenue).ToList();
            for (int i = 0; i < sorted.Count; i++) sorted[i].Rank = i + 1;

            // giữ nguyên thứ tự hiển thị theo rank
            _loaded = sorted;

            AppendPreview(_loaded, withStats: true);
            UpdateTotals(_loaded);

            MessageBox.Show("Đã tính thống kê & xếp hạng theo doanh thu (giảm dần).");
        }

        private async void button_Export_Click(object sender, EventArgs e)
        {
            if (_loaded == null || _loaded.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để export. Hãy Read input và Compute trước!");
                return;
            }

            progressBar_TienTrinh.Value = 0;

            try
            {
                int n = _loaded.Count;
                await Task.Run(() =>
                {
                    var sb = new StringBuilder();
                    sb.AppendLine("===== Box Office Report =====");
                    sb.AppendLine($"Generated at: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                    sb.AppendLine();

                    for (int i = 0; i < n; i++)
                    {
                        var m = _loaded[i];
                        sb.AppendLine($"{m.Title}");
                        sb.AppendLine($"Sold: {m.Sold}");
                        sb.AppendLine($"Remain: {m.Remain}");
                        sb.AppendLine($"Sell-through: {Pct(m.SellThrough)}");
                        sb.AppendLine($"Revenue: {Money(m.Revenue)}");
                        sb.AppendLine($"Rank: {m.Rank}");
                        sb.AppendLine();

                        int pct = (i + 1) * 100 / n;
                        this.Invoke(new Action(() => progressBar_TienTrinh.Value = pct));
                    }

                    // Tổng kết
                    sb.AppendLine("===== Summary =====");
                    sb.AppendLine($"Total films: {_loaded.Count}");
                    sb.AppendLine($"Total sold: {_loaded.Sum(x => x.Sold)}");
                    sb.AppendLine($"Total remaining: {_loaded.Sum(x => x.Remain)}");
                    sb.AppendLine($"Total revenue: {Money(_loaded.Sum(x => x.Revenue))}");

                    File.WriteAllText(_outputPath, sb.ToString(), new UTF8Encoding(false));
                });

                MessageBox.Show($"Đã xuất báo cáo ra:\n{_outputPath}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi export: " + ex.Message);
            }
        }

        private void progressBar_TienTrinh_Click(object sender, EventArgs e)
        {

        }
    }
}
