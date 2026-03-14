namespace Modul3_103022400224
{
    public partial class Form1 : Form
    {
        int hasil = 0;
        int NA = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Konversi(object sender, EventArgs e)
        {
            if (comboBox1.Text == "Celcius" && comboBox2.Text == "Fahrenheit")
            {
                NA = int.Parse(textBox1.Text);
                hasil = (NA * 9 / 5) + 32;
                textBox2.Text = hasil.ToString();
            }
            else if (comboBox1.Text == "Fahrenheit" && comboBox2.Text == "Celcius")
            {
                NA = int.Parse(textBox1.Text);
                hasil = (NA - 32) * 5 / 9;
                textBox2.Text = hasil.ToString();
            }
            else if (comboBox1.Text == "Celcius" && comboBox2.Text == "Kelvin")
            {
                NA = int.Parse(textBox1.Text);
                hasil = NA + 273;
                textBox2.Text = hasil.ToString();
            }
            else if (comboBox1.Text == "Kelvin" && comboBox2.Text == "Celcius")
            {
                NA = int.Parse(textBox1.Text);
                hasil = NA - 273;
                textBox2.Text = hasil.ToString();
            }
            else if (comboBox1.Text == "Fahrenheit" && comboBox2.Text == "Kelvin")
            {
                NA = int.Parse(textBox1.Text);
                hasil = (NA - 32) * 5 / 9 + 273;
                textBox2.Text = hasil.ToString();
            }
            else if (comboBox1.Text == "Kelvin" && comboBox2.Text == "Fahrenheit")
            {
                NA = int.Parse(textBox1.Text);
                hasil = (NA - 273) * 9 / 5 + 32;
                textBox2.Text = hasil.ToString();
            }
            else if (comboBox1.Text == "Celcius" && comboBox2.Text == "Reamur")
            {
                NA = int.Parse(textBox1.Text);
                hasil = (4 * NA) / 5;
                textBox2.Text = hasil.ToString();
            }
            else if (comboBox1.Text == "Fahrenheit" && comboBox2.Text == "Reamur")
            {
                NA = int.Parse(textBox1.Text);
                hasil = (NA - 32) * 4 / 9;
                textBox2.Text = hasil.ToString();
            }
            else if (comboBox1.Text == "Kelvin" && comboBox2.Text == "Reamur")
            {
                NA = int.Parse(textBox1.Text);
                hasil = (4 * (NA - 273)) / 5;
                textBox2.Text = hasil.ToString();
            }
            else if (comboBox1.Text == "Reamur" && comboBox2.Text == "Celcius")
            {
                NA = int.Parse(textBox1.Text);
                hasil = (5 * NA) / 4;
                textBox2.Text = hasil.ToString();
            }
            else if (comboBox1.Text == "Reamur" && comboBox2.Text == "Fahrenheit")
            {
                NA = int.Parse(textBox1.Text);
                hasil = ((9 * NA) / 4) + 32;
                textBox2.Text = hasil.ToString();
            }
            else if (comboBox1.Text == "Reamur" && comboBox2.Text == "Kelvin")
            {
                NA = int.Parse(textBox1.Text);
                hasil = ((5 * NA) / 4) + 273;
                textBox2.Text = hasil.ToString();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.Text == "" || comboBox2.Text == "")
            {
                MessageBox.Show("Pilih satuan terlebih dahulu!");
                return;
            }
            else if (textBox1.Text == "")
            {
                MessageBox.Show("Masukkan angka yang valid!");
                return;
            }
            Konversi(sender, e);
        }
    }
}
