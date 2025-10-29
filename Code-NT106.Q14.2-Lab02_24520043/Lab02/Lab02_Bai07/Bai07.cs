using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Lab02_Bai07
{
    public partial class Bai07 : Form
    {
        public Bai07()
        {
            InitializeComponent();
            if (pictureBox != null)
            {
                pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
                pictureBox.Visible = false;
            }
            if (richTextBox != null)
            {
                richTextBox.ReadOnly = true;
                richTextBox.WordWrap = false;
                richTextBox.Visible = false;
            }
        }
        public Bai07(Point location, Size size)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.Manual;
            this.Location = location;
        }
        private void treeView_AfterSelect(object sender, TreeViewEventArgs e)
        {
            // chỉ nạp 1 lần: nếu dưới node chỉ có 1 node giả (Tag=null) thì mới nạp
            if (e.Node.Nodes.Count == 1 && e.Node.Nodes[0].Tag == null)
            {
                LoadChildren(e.Node);
            }
        }
        private void treeView_BeforeExpand(object sender, TreeViewCancelEventArgs e)
        {
            // chỉ nạp 1 lần: nếu dưới node chỉ có 1 node giả (Tag=null) thì mới nạp
            if (e.Node.Nodes.Count == 1 && e.Node.Nodes[0].Tag == null)
            {
                LoadChildren(e.Node);
            }
        }
        private void LoadChildren(TreeNode parent)
        {
            string? dir = parent.Tag as string;
            if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir)) return;

            try
            {
                treeView.BeginUpdate();
                parent.Nodes.Clear();

                // thư mục con
                foreach (var sub in SafeGetDirectories(dir))
                {
                    var nd = new TreeNode(Path.GetFileName(sub))
                    {
                        Tag = sub
                    };
                    // thêm node giả để có thể expand tiếp
                    nd.Nodes.Add(new TreeNode());
                    parent.Nodes.Add(nd);
                }

                // file con
                foreach (var f in SafeGetFiles(dir))
                {
                    parent.Nodes.Add(new TreeNode(Path.GetFileName(f)) { Tag = f });
                }
            }
            finally
            {
                treeView.EndUpdate();
            }
        }
        //private void treeView_AfterSelect(object sender, TreeViewEventArgs e)
        //{
        //    string? path = e.Node.Tag as string;
        //    if (string.IsNullOrEmpty(path)) return;

        //    if (File.Exists(path))
        //        ShowFile(path);
        //    // nếu là thư mục thì không làm gì thêm; double-click sẽ expand
        //}

        private void treeView_NodeMouseDoubleClick(object? sender, TreeNodeMouseClickEventArgs e)
        {
            string? path = e.Node.Tag as string;
            if (string.IsNullOrEmpty(path)) return;

            if (Directory.Exists(path))
            {
                // mở/đóng thư mục
                if (!e.Node.IsExpanded) e.Node.Expand();
                else e.Node.Collapse();
            }
            else if (File.Exists(path))
            {
                ShowFile(path);
            }
        }

        // ======= Viewer: bật/tắt PictureBox & RichTextBox chồng nhau =======
        private void ShowFile(string path)
        {
            var ext = Path.GetExtension(path).ToLowerInvariant();

            // ảnh
            if (IsImage(ext))
            {
                richTextBox.Visible = false;
                pictureBox.Visible = true;
                pictureBox.BringToFront();

                // giải phóng ảnh cũ để tránh khóa file/rò rỉ
                if (pictureBox.Image != null)
                {
                    var old = pictureBox.Image;
                    pictureBox.Image = null;
                    old.Dispose();
                }

                // mở ảnh không khóa file nguồn
                using var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                pictureBox.Image = Image.FromStream(fs);
            }
            // text
            else if (IsText(ext))
            {
                pictureBox.Visible = false;
                richTextBox.Visible = true;
                richTextBox.BringToFront();

                // thử UTF-8 trước, nếu lỗi thử ANSI
                try
                {
                    richTextBox.Text = File.ReadAllText(path, Encoding.UTF8);
                }
                catch
                {
                    richTextBox.Text = File.ReadAllText(path, Encoding.Default);
                }
            }
            // loại khác: hiển thị info cơ bản
            else
            {
                pictureBox.Visible = false;
                richTextBox.Visible = true;
                richTextBox.BringToFront();

                var fi = new FileInfo(path);
                richTextBox.Text =
                    $"Không có viewer cho loại file này: {ext}\n\n" +
                    $"Tên: {fi.Name}\nĐường dẫn: {fi.FullName}\n" +
                    $"Kích thước: {fi.Length} bytes\n" +
                    $"Cập nhật: {fi.LastWriteTime}";
            }

            // (tùy chọn) cập nhật tiêu đề group box nếu bạn có
            if (groupBox_FileContent != null)
                groupBox_FileContent.Text = $"File Content - {Path.GetFileName(path)}";
        }

        private static bool IsImage(string ext) =>
            new[] { ".jpg", ".jpeg", ".png", ".bmp", ".gif", ".tif", ".tiff" }.Contains(ext);

        private static bool IsText(string ext) =>
            new[] { ".txt", ".log", ".csv", ".json", ".xml", ".ini", ".cs", ".md" }.Contains(ext);

        // Helpers: đọc thư mục an toàn (bỏ qua lỗi quyền truy cập)
        private static string[] SafeGetDirectories(string path)
        {
            try { return Directory.GetDirectories(path); }
            catch { return Array.Empty<string>(); }
        }

        private static string[] SafeGetFiles(string path)
        {
            try { return Directory.GetFiles(path); }
            catch { return Array.Empty<string>(); }
        }

        private void groupBox_FileContent_Enter(object sender, EventArgs e)
        {

        }

        private void pictureBox_Click(object sender, EventArgs e)
        {

        }

        private void richTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void Bai07_Load(object sender, EventArgs e)
        {
            try
            {
                treeView.BeginUpdate();
                treeView.Nodes.Clear();

                foreach (var d in DriveInfo.GetDrives().Where(x => x.IsReady))
                {
                    var n = new TreeNode(d.Name)
                    {
                        Tag = d.RootDirectory.FullName
                    };
                    n.Nodes.Add(new TreeNode()); // node giả
                    treeView.Nodes.Add(n);
                }
            }
            finally
            {
                treeView.EndUpdate();
            }
        }
    }
}
