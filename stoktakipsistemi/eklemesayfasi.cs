using proje.sts;

namespace stoktakipsistemi
{
    public partial class eklemesayfasi : Form
    {
        Form1 anaForm;

        public eklemesayfasi(Form1 gelenForm)
        {
            InitializeComponent();
            anaForm = gelenForm;

            
            numericUpDown1.ValueChanged += (s, args) => OzetGuncelle();
            numericUpDown2.ValueChanged += (s, args) => OzetGuncelle();
            numericUpDown3.ValueChanged += (s, args) => OzetGuncelle();
            numericUpDown5.ValueChanged += (s, args) => OzetGuncelle();
        }

        private void eklemesayfasi_Load(object sender, EventArgs e)
        {
            
            if (comboBox1.Items.Count == 0)
            {
                comboBox1.Items.AddRange(new object[]
                {
                    "Elektronik",
                    "Gıda",
                    "Kırtasiye",
                    "Giyim",
                    "Temizlik",
                    "Hırdavat",
                    "Diğer"
                });
            }

            OzetGuncelle();
        }

        private void OzetGuncelle()
        {
            int adet = Convert.ToInt32(numericUpDown1.Value);
            int kritik = Convert.ToInt32(numericUpDown5.Value);
            double alis = Convert.ToDouble(numericUpDown2.Value);
            double satis = Convert.ToDouble(numericUpDown3.Value);

            double toplamMaliyet = adet * alis;
            double birimKar = satis - alis;

            if (satis > 0 && satis < alis)
            {
                lblBilgi.Text = $"Dikkat: Satış fiyatı alışın altında!  •  Maliyet: {toplamMaliyet:N2} ₺  •  Birim Zarar: {birimKar:N2} ₺";
                lblBilgi.ForeColor = Color.FromArgb(248, 113, 113);
            }
            else if (adet > 0 && adet <= kritik)
            {
                lblBilgi.Text = $"Maliyet: {toplamMaliyet:N2} ₺  •  Birim Kâr: {birimKar:N2} ₺  •  Kritik stok seviyesinde";
                lblBilgi.ForeColor = Color.FromArgb(251, 191, 36);
            }
            else
            {
                lblBilgi.Text = $"Toplam Stok Maliyeti: {toplamMaliyet:N2} ₺  •  Birim Kâr: {birimKar:N2} ₺";
                lblBilgi.ForeColor = Color.FromArgb(148, 163, 184);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Lütfen ürün seri numarasını girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Lütfen ürün adını girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox2.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(comboBox1.Text))
            {
                MessageBox.Show("Lütfen bir kategori seçin veya yazın.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBox1.Focus();
                return;
            }

            depo entitiy = new depo();
            entitiy.ürünserino = textBox1.Text.Trim();
            entitiy.ürünad = textBox2.Text.Trim();
            entitiy.ürünkategori = comboBox1.Text.Trim();
            entitiy.ürünadet = Convert.ToInt32(numericUpDown1.Value);
            entitiy.ürünalısfiyat = Convert.ToDouble(numericUpDown2.Value);
            entitiy.ürünsatısfiyat = Convert.ToDouble(numericUpDown3.Value);
            entitiy.ürünalısTarih = DateTime.Now;
            entitiy.ürünsonkullanmaTarih = dateTimePicker1.Value;
            entitiy.kritikadet = Convert.ToInt32(numericUpDown5.Value);

            VeriDeposu.depolar.Add(entitiy);
            anaForm.TabloyuGuncelle();

            MessageBox.Show(
                $"{entitiy.ürünad} ({entitiy.ürünserino}) depoya eklendi.",
                "Ürün Kaydedildi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            textBox1.Clear();
            textBox2.Clear();
            comboBox1.SelectedIndex = -1;
            comboBox1.Text = string.Empty;
            numericUpDown1.Value = 0;
            numericUpDown2.Value = 0;
            numericUpDown3.Value = 0;
            numericUpDown5.Value = 0;
            dateTimePicker1.Value = DateTime.Now;
            textBox1.Focus();
            OzetGuncelle();
        }
    }
}