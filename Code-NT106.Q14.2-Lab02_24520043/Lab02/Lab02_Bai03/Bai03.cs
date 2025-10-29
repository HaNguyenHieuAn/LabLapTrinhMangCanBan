using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Lab02_Bai03
{
    public partial class Bai03 : Form
    {
        private string inputFilePath;
        private string outputFilePath;
        public Bai03()
        {
            InitializeComponent();
        }
        public Bai03(Point location, Size size)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.Manual;
            this.Location = location;
            InitializeFilePaths();
        }
        private void Bai03_Load(object sender, EventArgs e)
        {
            InitializeFilePaths();
        }

        private void InitializeFilePaths()
        {
            string folderPath = Application.StartupPath;
            inputFilePath = Path.Combine(folderPath, "input3.txt");
            outputFilePath = Path.Combine(folderPath, "output3.txt");

            // Tạo file mẫu nếu chưa có
            if (!File.Exists(inputFilePath))
            {
                try
                {
                    string sample = 
                                    @"
                                    1 + 2 + 3 + 4
                                    12 – 7 – 5 + 2 – 3
                                    2024 – 1 – 2 + 3
                                    222 + 333 – 444.2 + 1
                                    (1 + 2) * 3 - 4 / 2
                                    10 / (2 + 3) * (4 - 1)";
                        
                    File.WriteAllText(inputFilePath, sample, new UTF8Encoding(false));
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Không thể tạo file input3.txt: {ex.Message}");
                }
            }
        }
        private void button_DocFileInput_Click(object sender, EventArgs e)
        {
            try
            {
                if (!File.Exists(inputFilePath))
                {
                    MessageBox.Show($"Không tìm thấy file: {inputFilePath}");
                    return;
                }

                string content = File.ReadAllText(inputFilePath, Encoding.UTF8);
                richTextBox_Input.Text = content;

                var lines = content.Replace("\r\n", "\n").Split('\n');
                var sb = new StringBuilder();

                foreach (var raw in lines)
                {
                    string expr = raw.Trim();
                    if (expr.Length == 0) continue;

                    try
                    {
                        double val = EvaluateExpression(expr);
                        sb.AppendLine($"{expr} = {FormatNumber(val)}");
                    }
                    catch (Exception exLine)
                    {
                        // Nếu dòng lỗi cú pháp vẫn in ra để biết dòng nào lỗi
                        sb.AppendLine($"{expr} = LỖI ({exLine.Message})");
                    }
                }

                richTextBox_Output.Text = sb.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi đọc/tính: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string FormatNumber(double x)
        {
            if (double.IsNaN(x) || double.IsInfinity(x))
                return "NaN";

            if (Math.Abs(x % 1) < 1e-12)
                return Math.Round(x).ToString(CultureInfo.InvariantCulture);

            return x.ToString("0.############", CultureInfo.InvariantCulture);
        }

        private void button_GhiFileOutput_Click(object sender, EventArgs e)
        {
            try
            {
                var outText = richTextBox_Output.Text;
                if (string.IsNullOrWhiteSpace(outText))
                {
                    MessageBox.Show("Không có nội dung để ghi!");
                    return;
                }

                File.WriteAllText(outputFilePath, outText, new UTF8Encoding(false));
                MessageBox.Show($"Đã ghi kết quả ra:\n{outputFilePath}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi ghi file: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Chuẩn hoá: thay dấu lạ & chuẩn hoá khoảng trắng
        private static string Normalize(string s)
        {
            if (s == null) return string.Empty;
            return s.Replace('\u00A0', ' ')   // non-breaking space
                    .Replace('–', '-')        // en-dash
                    .Replace('−', '-')        // minus sign
                    .Replace('×', '*')
                    .Replace('÷', '/')
                    .Replace(',', '.')        // 444,2 -> 444.2
                    .Trim();
        }

        // Độ ưu tiên
        private static int Precedence(char op) =>
            (op == '+' || op == '-') ? 1 :
            (op == '*' || op == '/') ? 2 : 0;

        // Áp dụng 1 toán tử lên 2 toán hạng (giữ order a op b)
        private static double ApplyOperator(char op, double b, double a) =>
            op switch
            {
                '+' => a + b,
                '-' => a - b,
                '*' => a * b,
                '/' => Math.Abs(b) < 1e-15 ? double.NaN : a / b,
                _ => double.NaN
            };

        // Pop & áp dụng top, kèm kiểm tra thiếu toán hạng
        private static void ApplyTop(Stack<double> values, Stack<char> ops)
        {
            if (values.Count < 2) throw new Exception("Thiếu toán hạng.");
            char op = ops.Pop();
            double b = values.Pop();
            double a = values.Pop();
            values.Push(ApplyOperator(op, b, a));
        }

        private double EvaluateExpression(string expression)
        {
            try
            {
                string expr = Normalize(expression);

                // Tách token nhưng giữ lại toán tử/ngoặc (lookahead/behind)
                var rawTokens = Regex.Split(expr, @"(?<=[+\-*/()])|(?=[+\-*/()])");

                var values = new Stack<double>();
                var ops = new Stack<char>();

                string prev = null; // "num" | "op" | "(" | null

                foreach (var tk in rawTokens)
                {
                    string token = tk.Trim();
                    if (token.Length == 0) continue;

                    // số
                    if (double.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, out double num))
                    {
                        values.Push(num);
                        prev = "num";
                        continue;
                    }

                    if (token == "(")
                    {
                        ops.Push('(');
                        prev = "(";
                        continue;
                    }

                    if (token == ")")
                    {
                        while (ops.Count > 0 && ops.Peek() != '(') ApplyTop(values, ops);
                        if (ops.Count == 0 || ops.Peek() != '(') throw new Exception("Thiếu ')'.");
                        ops.Pop(); // bỏ '('
                        prev = "num"; // sau ')' coi như đã có giá trị
                        continue;
                    }

                    if ("+-*/".Contains(token))
                    {
                        char op = token[0];

                        // Xử lý unary ±: đầu biểu thức, sau '(', hoặc sau 1 toán tử
                        if (prev == null || prev == "(" || prev == "op")
                        {
                            if (op == '+' || op == '-')
                            {
                                // biến thành 0 ± x
                                values.Push(0);
                            }
                            else
                            {
                                throw new Exception("Toán tử không hợp lệ (vị trí đơn ngôi).");
                            }
                        }

                        while (ops.Count > 0 && Precedence(ops.Peek()) >= Precedence(op))
                            ApplyTop(values, ops);

                        ops.Push(op);
                        prev = "op";
                        continue;
                    }

                    throw new Exception($"Token không hợp lệ: '{token}'.");
                }

                while (ops.Count > 0) ApplyTop(values, ops);

                if (values.Count != 1) throw new Exception("Cú pháp không hợp lệ.");
                return values.Pop();
            }
            catch
            {
                return double.NaN; // tuỳ bạn: có thể ném lỗi ra ngoài để hiển thị rõ hơn
            }
        }

        private void richTextBox_Input_TextChanged(object sender, EventArgs e)
        {

        }

        private void richTextBox_Output_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
