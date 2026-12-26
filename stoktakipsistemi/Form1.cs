using proje.sts;
using System.ComponentModel;

namespace stoktakipsistemi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        bool menuAcikMi = false;

        private void button1_Click(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (menuAcikMi == false)
            {
                panel1.Width += 5;

                if (panel1.Width >= 200)
                {
                    button1.Text = "◀";
                    panel1.Width = 200;
                    menuAcikMi = true;
                    timer1.Stop();
                }
            }
            else
            {
                panel1.Width -= 5;

                if (panel1.Width <= 50)
                {
                    button1.Text = "▶";
                    panel1.Width = 50;
                    menuAcikMi = false;
                    timer1.Stop();
                }
            }
        }

        public void KartlariGuncelle()
        {

            int toplamCesit = VeriDeposu.depolar.Count;

            int kritikSayisi = 0;
            double toplamMaliyet = 0;


            for (int i = 0; i < VeriDeposu.depolar.Count; i++)
            {
                depo d = VeriDeposu.depolar[i];
                if (d.ürünadet <= d.kritikadet)
                {
                    kritikSayisi++;
                }
                toplamMaliyet += d.ürünadet * d.ürünalısfiyat;
            }


            label6.Text = toplamCesit.ToString();
            label7.Text = kritikSayisi.ToString();
            label8.Text = toplamMaliyet.ToString("N2") + " ₺";
            label9.Text = VeriDeposu.irsaliyeler.Count.ToString();
        }
        public void TabloyuGuncelle()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = VeriDeposu.depolar;

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dataGridView1.Columns["ürünserino"].HeaderText = "Seri No";
            dataGridView1.Columns["ürünad"].HeaderText = "Ürün Adı";
            dataGridView1.Columns["ürünkategori"].HeaderText = "Kategori";
            dataGridView1.Columns["ürünadet"].HeaderText = "Adet";
            dataGridView1.Columns["ürünalısfiyat"].HeaderText = "Alış Fiyatı";
            dataGridView1.Columns["ürünsatısfiyat"].HeaderText = "Satış Fiyatı";
            dataGridView1.Columns["ürünalısTarih"].HeaderText = "Alış Tarihi";
            dataGridView1.Columns["ürünsonkullanmaTarih"].HeaderText = "SKT";
            dataGridView1.Columns["kritikadet"].HeaderText = "Kritik Adet";
            KartlariGuncelle();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            eklemesayfasi ekleme = new eklemesayfasi(this);
            ekleme.Show();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            AlisSatisIrsaliye sayfa = new AlisSatisIrsaliye(this);
            sayfa.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            IrsaliyeArsiv arsiv = new IrsaliyeArsiv();
            arsiv.Show();
        }
    }

    

        
    
}