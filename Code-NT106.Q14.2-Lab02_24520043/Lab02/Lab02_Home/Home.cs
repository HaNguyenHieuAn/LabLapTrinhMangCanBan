using Lab02_Bai01;
using Lab02_Bai02;
using Lab02_Bai03;
using Lab02_Bai4;
using Lab02_Bai05;
using Lab02_Bai6;
using Lab02_Bai07;

namespace Lab02_Home
{
    public partial class Home : Form
    {
        public Home()
        {
            InitializeComponent();
        }
        public Home(Point location, Size size)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.Manual;
            this.Location = location;
            this.Size = size;
        }

        private void Home_Load(object sender, EventArgs e)
        {
            
        }
        private void OpenChild(Form child)
        {
            child.WindowState = this.WindowState;

            child.StartPosition = FormStartPosition.Manual;

            if (this.WindowState == FormWindowState.Normal)
            {
                child.Location = this.Location;
                child.ClientSize = this.ClientSize;
            }

            child.AutoScaleMode = AutoScaleMode.Dpi;     
            child.AutoScroll = true;

            child.MinimumSize = this.MinimumSize; 
            child.FormClosed += (s, e) => { if (!this.IsDisposed) this.Show(); };
            child.Show();
            this.Hide();
        }
        private void button_Bai01_Click(object sender, EventArgs e)
        {
            OpenChild(new Bai01(this.Location, this.Size));
        }
        private void button_Bai02_Click(object sender, EventArgs e)
        {
            OpenChild(new Bai02(this.Location, this.Size));
        }
        private void button_Bai03_Click(object sender, EventArgs e)
        {
            OpenChild(new Bai03(this.Location, this.Size));
        }
        private void button_Bai04_Click(object sender, EventArgs e)
        {
            OpenChild(new Bai04(this.Location, this.Size));
        }
        private void button_Bai05_Click(object sender, EventArgs e)
        {
            OpenChild(new Bai05(this.Location, this.Size));
        }
        private void button_Bai06_Click(object sender, EventArgs e)
        {
            OpenChild(new Bai06(this.Location, this.Size));
        }
        private void button_Bai07_Click(object sender, EventArgs e)
        {
            OpenChild(new Bai07(this.Location, this.Size));
        }
    }
}
