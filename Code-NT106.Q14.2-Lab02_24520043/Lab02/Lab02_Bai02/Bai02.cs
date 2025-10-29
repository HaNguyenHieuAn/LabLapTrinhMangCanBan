using System.Text;
using System.Text.RegularExpressions;

namespace Lab02_Bai02
{
    public partial class Bai02 : Form
    {
        public Bai02()
        {
            InitializeComponent();
        }

        public Bai02(Point location, Size size)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.Manual;
            this.Location = location;
            this.Size = size;
        }

        private void Bai02_Load(object sender, EventArgs e)
        {

        }

        private void button_Exit_Click(object sender, EventArgs e)
        {
            //Home BT = new Home(this.Location, this.Size);
            //BT.Show();
            //this.Hide();
        }

        private void label_WordsCount_Click(object sender, EventArgs e)
        {

        }

        private void button_ReadFile_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog
            {
                Title = "Chọn file .txt cần đọc",
                Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*",
                InitialDirectory = Application.StartupPath
            })
            {
                if (ofd.ShowDialog() != DialogResult.OK) return;

                try
                {
                    var fi = new FileInfo(ofd.FileName);

                    string content;
                    using (var sr = new StreamReader(ofd.FileName, Encoding.UTF8, true))
                        content = sr.ReadToEnd();

                    // Đếm
                    int lineCount = content.Length == 0 ? 0
                        : content.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None).Length;
                    int wordCount = Regex.Matches(content, @"\S+").Count; // token theo whitespace
                    int charCount = content.Length;                       // gồm cả \r\n

                    // Hiển thị
                    richTextBox_FileName.Text = ofd.SafeFileName;         // hoặc fi.Name
                    richTextBox_Size.Text = FormatSize(fi.Length);
                    richTextBox_URL.Text = fi.FullName;                   // hoặc new Uri(fi.FullName).AbsoluteUri
                    richTextBox_LineCount.Text = lineCount.ToString();
                    richTextBox_WordsCount.Text = wordCount.ToString();
                    richTextBox_CharacterCount.Text = charCount.ToString();
                    richTextBox_NoiDung.Text = content;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi đọc file: " + ex.Message,
                                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private static string FormatSize(long bytes)
        {
            string[] units = { "bytes", "KB", "MB", "GB" };
            double size = bytes; int i = 0;
            while (size >= 1024 && i < units.Length - 1) { size /= 1024; i++; }
            return $"{size:0.##} {units[i]}";
        }
    }
}