using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab01_Bai01
{
    public partial class Bai01 : Form
    {
        public Bai01()
        {
            InitializeComponent();
        }

        private void labelHeading_Click(object sender, EventArgs e)
        {

        }

        private void Bai01_Load(object sender, EventArgs e)
        {

        }

        private void textBoxSoNguyenb_TextChanged(object sender, EventArgs e)
        {

        }

        private void labelSoNguyena_Click(object sender, EventArgs e)
        {

        }

        private void textBoxSoNguyena_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void labelketqua_Click(object sender, EventArgs e)
        {

        }

        private void buttonXoa_Click_1(object sender, EventArgs e)
        {
            textBoxSoNguyena.Text = "";
            textBoxSoNguyenb.Text = "";
            labelketqua.Text = "";
        }

        private void buttonTinhTong_Click_1(object sender, EventArgs e)
        {
            int tong;
            Console.WriteLine(textBoxSoNguyena.Text);
            Console.WriteLine(textBoxSoNguyenb.Text);
            tong = int.Parse(textBoxSoNguyena.Text) + int.Parse(textBoxSoNguyenb.Text);
            labelketqua.Text = tong + "";
        }

        private void buttonThoat_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void labelKQ_Click_1(object sender, EventArgs e)
        {

        }
    }
}
