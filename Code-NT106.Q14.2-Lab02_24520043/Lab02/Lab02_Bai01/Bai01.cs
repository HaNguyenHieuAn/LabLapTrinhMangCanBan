using System.Globalization;
using System.Text;

namespace Lab02_Bai01
{
    public partial class Bai01 : Form
    {
        private string inputFilePath;
        private string outputFilePath;
        public Bai01()
        {
            InitializeComponent();
            InitializeFilePaths();
        }

        public Bai01(Point location, Size size)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.Manual;
            this.Location = location;
            this.Size = size;
            InitializeFilePaths();
        }

        private void InitializeFilePaths()
        {
            string folderPath = Application.StartupPath;

            inputFilePath = Path.Combine(folderPath, "input1.txt");
            outputFilePath = Path.Combine(folderPath, "output1.txt");

            if (!File.Exists(inputFilePath))
            {
                try
                {
                    File.WriteAllText(inputFilePath, "Ha Nguyen Hieu An\nMasv: 24520043\nLop: MMTT2024.1\nMon: lap trinh mang can ban");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Không thể tạo file input1.txt: {ex.Message}");
                }
            }
        }
        private void button_Doc_Click(object sender, EventArgs e)
        {
            try
            {
                if (!File.Exists(inputFilePath))
                {
                    MessageBox.Show($"Không tìm thấy file: {inputFilePath}");
                    return;
                }

                using (var sr = new StreamReader(inputFilePath, Encoding.UTF8, true))
                {
                    richTextBox_NoiDung.Text = sr.ReadToEnd(); // đúng “ReadToEnd”
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi đọc file: {ex.Message}", "Lỗi",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button_Ghi_Click(object sender, EventArgs e)
        {
            try
            {
                var input = richTextBox_NoiDung.Text;
                if (string.IsNullOrWhiteSpace(input))
                {
                    MessageBox.Show("Không có nội dung để ghi!");
                    return;
                }

                var upper = input.ToUpper(new CultureInfo("vi-VN"));

                using (var sw = new StreamWriter(outputFilePath, false, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false)))
                {
                    sw.Write(upper); // đúng “StreamWriter”
                }

                MessageBox.Show($"Đã ghi ra: {outputFilePath}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi ghi file: {ex.Message}", "Lỗi",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
