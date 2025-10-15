using Lab01_Bai01;
using Lab01_Bai02;
using Lab01_Bai03;
using Lab01_Bai04;
using Lab01_Bai05;
using Lab01_Bai06;
using Lab01_Bai07;
using Lab01_Bai08;
using Lab01_Bai09;
namespace BaiTap
{
    public partial class BaiTap : Form
    {
        public BaiTap()
        {
            InitializeComponent();
        }

        private void labelBai01_Click(object sender, EventArgs e)
        {
           

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    
        private void buttonBai01_Click(object sender, EventArgs e)
        {
            Bai01 formBai1 = new Bai01();
            formBai1.Show();
        }

        private void buttonBai02_Click(object sender, EventArgs e)
        {
            Bai02 formBai2 = new Bai02();
            formBai2.Show();
        }

        private void buttonBai03_Click(object sender, EventArgs e)
        {
            var formBai3 = new Bai03();
            formBai3.Show();
        }

        private void buttonBai04_Click(object sender, EventArgs e)
        {
            Bai03_1 formBai3_1 = new Bai03_1();
            formBai3_1.Show();
        }

        private void buttonBai05_Click(object sender, EventArgs e)
        {
            Bai04 formBai4 = new Bai04();
            formBai4.Show();
        }

        private void buttonBai06_Click(object sender, EventArgs e)
        {
           Bai05 formBai5 = new Bai05();
           formBai5.Show();
        }

        private void buttonBai07_Click(object sender, EventArgs e)
        {
            Bai06 formBai6 = new Bai06();
            formBai6.Show();
        }

        private void buttonBai08_Click(object sender, EventArgs e)
        {
            Bai07 formBai7 = new Bai07();
            formBai7.Show();
        }

        private void buttonBai09_Click(object sender, EventArgs e)
        {
            Bai08 formBai8 = new Bai08();
            formBai8.Show();
        }
    }
}
