namespace stoktakipsistemi
{
    public partial class GirisEkrani : Form
    {
        public GirisEkrani()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string kullanici = textBox1.Text.Trim();
            string sifre = textBox2.Text.Trim();

            if (kullanici == "personel" && sifre == "1234")
            {
                Form1 anaForm = new Form1();
                anaForm.FormClosed += (s, args) => this.Show();

                this.Hide();
                anaForm.Show();
                textBox2.Clear();
            }
            else if (kullanici == "depocu" && sifre == "1234")
            {
                IrsaliyeArsiv arsivForm = new IrsaliyeArsiv();
                arsivForm.FormClosed += (s, args) => this.Show();

                this.Hide();
                arsivForm.Show();
                textBox2.Clear();
            }
            else
            {
                MessageBox.Show("Kullanıcı adı veya şifre hatalı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}