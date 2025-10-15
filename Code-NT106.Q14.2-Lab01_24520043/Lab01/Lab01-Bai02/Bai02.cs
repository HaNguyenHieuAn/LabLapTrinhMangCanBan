namespace Lab01_Bai02
{
    public partial class Bai02 : Form
    {
        public Bai02()
        {
            InitializeComponent();
        }

        private void Bai02_Load(object sender, EventArgs e)
        {
            
        }

        private void textSo1_TextChanged(object sender, EventArgs e)
        {

        }

        private void labelHeading_Click(object sender, EventArgs e)
        {

        }

        private void textBoxSo2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxSo3_TextChanged(object sender, EventArgs e)
        {

        }

        private void labelKqSln_Click(object sender, EventArgs e)
        {

        }

        private void labelKqSnn_Click(object sender, EventArgs e)
        {

        }

        private void buttonXoa_Click_1(object sender, EventArgs e)
        {
            textBoxSo1.Text = "";
            textBoxSo2.Text = "";
            textBoxSo3.Text = "";
            labelKqSln.Text = "";
            labelKqSnn.Text = "";
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonTim_Click_1(object sender, EventArgs e)
        {
            int ketquaSln, ketquaSnn;
            Console.WriteLine(textBoxSo1.Text);
            Console.WriteLine(textBoxSo2.Text);
            Console.WriteLine(textBoxSo3.Text);
            ketquaSln = Math.Max(Math.Max(int.Parse(textBoxSo1.Text), int.Parse(textBoxSo2.Text)), int.Parse(textBoxSo3.Text));
            ketquaSnn = Math.Min(Math.Min(int.Parse(textBoxSo1.Text), int.Parse(textBoxSo2.Text)), int.Parse(textBoxSo3.Text));
            labelKqSln.Text = ketquaSln + "";
            labelKqSnn.Text = ketquaSnn + "";
        }
    }
}
