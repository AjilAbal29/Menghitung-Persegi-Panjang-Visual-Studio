namespace menghitung_persegi_panjang
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            double panjang = Convert.ToDouble(panjang1.Text);
            double lebar = Convert.ToDouble(lebar1.Text);

            double luas = panjang * lebar;

            label3.Text = "Hasil Luas: " + luas.ToString();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void panjang1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
