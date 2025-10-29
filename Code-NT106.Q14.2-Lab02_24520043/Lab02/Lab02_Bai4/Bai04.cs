using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Lab02_Bai4
{
    public partial class Bai04 : Form
    {
        public class Student
        {
            public string Name { get; set; } = "";
            public string Id { get; set; } = "";         // MSSV 8 chữ số
            public string Phone { get; set; } = "";      // 10 chữ số bắt đầu 0
            public float Course1 { get; set; }
            public float Course2 { get; set; }
            public float Course3 { get; set; }
            public float Average { get; set; }           // sẽ tính khi đọc
        }

        private readonly List<Student> _bufferToWrite = new(); // dữ liệu bên trái -> ghi input4.txt
        private List<Student> _loaded = new();                 // dữ liệu đã đọc + đã tính điểm
        private int _pageIndex = 0;

        private string _inputPath = Path.Combine(Application.StartupPath, "input4.txt");
        private string _outputPath = Path.Combine(Application.StartupPath, "output4.txt");

        public Bai04()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.ControlBox = true;
            this.MaximizeBox = true;
            this.MinimizeBox = true;
            this.HelpButton = false;
        }
        public Bai04(Point location, Size size) : this()
        {
            this.StartPosition = FormStartPosition.Manual;
            this.Location = location;
        }
        private static bool IsValidPhone(string s) => Regex.IsMatch(s ?? "", @"^0\d{9}$");
        private static bool IsValidId(string s) => Regex.IsMatch(s ?? "", @"^\d{8}$");

        private static bool TryParseScore(string s, out float v)
        {
            s = (s ?? "").Trim().Replace(',', '.'); // chấp nhận , hoặc .
            if (float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out v))
            {
                if (v >= 0 && v <= 10) return true;
            }
            v = 0;
            return false;
        }

        private static float Round2(float x) =>
            (float)Math.Round(x, 2, MidpointRounding.AwayFromZero);

        private static string F(float x)
        {
            // in gọn, tối đa 2 chữ số thập phân
            if (Math.Abs(x % 1) < 1e-9) return ((int)Math.Round(x)).ToString();
            return x.ToString("0.##", CultureInfo.InvariantCulture);
        }

        private static string OneStudentPretty(Student s)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"{s.Name}");
            sb.AppendLine($"{s.Id}");
            sb.AppendLine($"{s.Phone}");
            sb.AppendLine($"{F(s.Course1)}");
            sb.AppendLine($"{F(s.Course2)}");
            sb.AppendLine($"{F(s.Course3)}");
            sb.AppendLine($"{F(s.Average)}");
            sb.AppendLine(); // dòng trống phân tách
            return sb.ToString();
        }

        private void RefreshCenterList(IEnumerable<Student> list)
        {
            var sb = new StringBuilder();
            foreach (var s in list)
                sb.Append(OneStudentPretty(s));
            richTextBox_NoiDung.Text = sb.ToString();
        }

        private void ShowCurrent()
        {
            if (_loaded == null || _loaded.Count == 0)
            {
                // xoá bên phải
                textBox_OutName.Text = textBox_OutID.Text = textBox_OutPhone.Text = "";
                textBox_OutCourse1.Text = textBox_OutCourse2.Text = textBox_OutCourse3.Text = textBox_OutAverage.Text = "";
                textBox_Page.Text = "0/0";
                return;
            }

            if (_pageIndex < 0) _pageIndex = 0;
            if (_pageIndex >= _loaded.Count) _pageIndex = _loaded.Count - 1;

            var s = _loaded[_pageIndex];
            textBox_OutName.Text = s.Name;
            textBox_OutID.Text = s.Id;
            textBox_OutPhone.Text = s.Phone;
            textBox_OutCourse1.Text = F(s.Course1);
            textBox_OutCourse2.Text = F(s.Course2);
            textBox_OutCourse3.Text = F(s.Course3);
            textBox_OutAverage.Text = F(s.Average);
            textBox_Page.Text = $"{_pageIndex + 1}/{_loaded.Count}";
        }


        private void richTextBox_NoiDung_TextChanged(object sender, EventArgs e)
        {

        }

        private void button_Write_Click(object sender, EventArgs e)
        {
            if (_bufferToWrite.Count == 0)
            {
                MessageBox.Show("Chưa có dữ liệu để ghi. Hãy Add trước.");
                return;
            }

            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                var json = JsonSerializer.Serialize(_bufferToWrite, options);
                File.WriteAllText(_inputPath, json, new UTF8Encoding(false));
                MessageBox.Show($"Đã ghi {_bufferToWrite.Count} sinh viên vào:\n{_inputPath}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi ghi file: " + ex.Message);
            }
        }

        private void button_Read_Click(object sender, EventArgs e)
        {
            try
            {
                if (!File.Exists(_inputPath))
                {
                    MessageBox.Show($"Không tìm thấy file input: {_inputPath}\nHãy ghi dữ liệu trước.");
                    return;
                }

                string json = File.ReadAllText(_inputPath, Encoding.UTF8);
                var list = JsonSerializer.Deserialize<List<Student>>(json) ?? new List<Student>();
                if (list.Count == 0)
                {
                    MessageBox.Show("File input rỗng."); return;
                }

                // Tính Average + ràng buộc lại (phòng khi file nhập tay)
                foreach (var s in list)
                {
                    if (!IsValidId(s.Id)) throw new Exception($"MSSV không hợp lệ: {s.Id}");
                    if (!IsValidPhone(s.Phone)) throw new Exception($"SĐT không hợp lệ: {s.Phone}");

                    s.Average = Round2((s.Course1 + s.Course2 + s.Course3) / 3f);
                }

                // Ghi output4.txt
                var options = new JsonSerializerOptions { WriteIndented = true };
                var outJson = JsonSerializer.Serialize(list, options);
                File.WriteAllText(_outputPath, outJson, new UTF8Encoding(false));

                // Lưu vào state để phân trang
                _loaded = list;
                _pageIndex = 0;

                // Hiển thị giữa + trang hiện tại bên phải
                RefreshCenterList(_loaded);
                ShowCurrent();

                MessageBox.Show($"Đã đọc input, tính điểm và ghi ra:\n{_outputPath}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đọc/tính: " + ex.Message);
            }
        }

        private void textBox_Name_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox_ID_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox_Phone_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox_Course1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox_Course2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox_Course3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox_Average_TextChanged(object sender, EventArgs e)
        {

        }

        private void button_Add_Click(object sender, EventArgs e)
        {
            var name = (textBox_Name.Text ?? "").Trim();
            var id = (textBox_ID.Text ?? "").Trim();
            var phone = (textBox_Phone.Text ?? "").Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Name không được rỗng."); return;
            }
            if (!IsValidId(id))
            {
                MessageBox.Show("MSSV phải là **8 chữ số**."); return;
            }
            if (!IsValidPhone(phone))
            {
                MessageBox.Show("SĐT phải **10 chữ số** và bắt đầu bằng **0**."); return;
            }

            if (!TryParseScore(textBox_Course1.Text, out float c1) ||
                !TryParseScore(textBox_Course2.Text, out float c2) ||
                !TryParseScore(textBox_Course3.Text, out float c3))
            {
                MessageBox.Show("Điểm mỗi môn phải là số trong **[0..10]**."); return;
            }

            var st = new Student
            {
                Name = name,
                Id = id,
                Phone = phone,
                Course1 = c1,
                Course2 = c2,
                Course3 = c3,
                Average = 0 // không nhập, sẽ tính khi đọc file
            };

            _bufferToWrite.Add(st);

            // Hiển thị tất cả đang chờ ghi vào file
            RefreshCenterList(_bufferToWrite);

            // Clear ô nhập bên trái (trừ Name có thể giữ lại nếu bạn muốn)
            textBox_Name.Clear();
            textBox_ID.Clear();
            textBox_Phone.Clear();
            textBox_Course1.Clear();
            textBox_Course2.Clear();
            textBox_Course3.Clear();
            textBox_Average.Clear(); // không dùng
            textBox_Name.Focus();
        }

        private void textBox_OutName_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox_OutID_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox_OutPhone_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox_OutCourse1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox_OutCourse2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox_OutCourse3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox_OutAverage_TextChanged(object sender, EventArgs e)
        {

        }

        private void button_Back_Click(object sender, EventArgs e)
        {
            if (_loaded == null || _loaded.Count == 0) return;
            _pageIndex = Math.Max(0, _pageIndex - 1);
            ShowCurrent();
        }

        private void button_Next_Click(object sender, EventArgs e)
        {
            if (_loaded == null || _loaded.Count == 0) return;
            _pageIndex = Math.Min(_loaded.Count - 1, _pageIndex + 1);
            ShowCurrent();
        }

        private void textBox_Page_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
