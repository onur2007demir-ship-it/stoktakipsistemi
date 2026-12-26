using proje.sts;
using static stoktakipsistemi.Form1;

namespace stoktakipsistemi
{
    public partial class AlisSatisIrsaliye : Form
    {
        Form1 anaForm;

        public AlisSatisIrsaliye(Form1 gelenForm)
        {
            InitializeComponent();
            anaForm = gelenForm;

            
            comboBox1.SelectedIndexChanged += (s, args) => OzetGuncelle();
            numericUpDown1.ValueChanged += (s, args) => OzetGuncelle();
            radioButton1.CheckedChanged += (s, args) => OzetGuncelle();
        }

        private void AlisSatisIrsaliye_Load(object sender, EventArgs e)
        {
            comboBox1.DisplayMember = "ürünad";
            comboBox1.DataSource = VeriDeposu.depolar;
            OzetGuncelle();
        }

        private void OzetGuncelle()
        {
            
            if (radioButton1.Checked)
            {
                button1.Text = "SATIŞ İRSALİYESİ KES";
                button1.BackColor = Color.FromArgb(220, 38, 38);
                button1.FlatAppearance.MouseOverBackColor = Color.FromArgb(185, 28, 28);
                button1.FlatAppearance.MouseDownBackColor = Color.FromArgb(153, 27, 27);
            }
            else
            {
                button1.Text = "ALIŞ İRSALİYESİ KES";
                button1.BackColor = Color.FromArgb(16, 185, 129);
                button1.FlatAppearance.MouseOverBackColor = Color.FromArgb(5, 150, 105);
                button1.FlatAppearance.MouseDownBackColor = Color.FromArgb(4, 120, 87);
            }

            
            if (comboBox1.SelectedItem is depo secilenUrun)
            {
                int adet = Convert.ToInt32(numericUpDown1.Value);
                double birimFiyat = radioButton1.Checked
                    ? secilenUrun.ürünsatısfiyat
                    : secilenUrun.ürünalısfiyat;
                double toplam = adet * birimFiyat;

                lblBilgi.Text = $"Stok: {secilenUrun.ürünadet} adet  •  Birim: {birimFiyat:N2} ₺  •  Tutar: {toplam:N2} ₺";
                lblBilgi.ForeColor = (radioButton1.Checked && adet > secilenUrun.ürünadet)
                    ? Color.FromArgb(248, 113, 113)
                    : Color.FromArgb(148, 163, 184);
            }
            else
            {
                lblBilgi.Text = "Depoda kayıtlı ürün bulunmuyor. Önce ürün ekleyin.";
                lblBilgi.ForeColor = Color.FromArgb(148, 163, 184);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Lütfen önce depoya ürün ekleyin ve bir ürün seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int adet = Convert.ToInt32(numericUpDown1.Value);
            if (adet <= 0)
            {
                MessageBox.Show("Adet 0'dan büyük olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            depo secilenUrun = (depo)comboBox1.SelectedItem;

            string islemTuru;
            double birimFiyat;

            if (radioButton1.Checked)
            {
                if (secilenUrun.ürünadet < adet)
                {
                    MessageBox.Show($"Yetersiz stok! Depoda sadece {secilenUrun.ürünadet} adet var.", "Yetersiz Stok", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                secilenUrun.ürünadet -= adet;
                islemTuru = "Satış";
                birimFiyat = secilenUrun.ürünsatısfiyat;

                
            }
            else
            {
                secilenUrun.ürünadet += adet;
                islemTuru = "Alış";
                birimFiyat = secilenUrun.ürünalısfiyat;
            }

            Irsaliye yeniIrsaliye = new Irsaliye
            {
                IrsaliyeNo = "IRS-" + (VeriDeposu.irsaliyeler.Count + 1001),
                IslemTuru = islemTuru,
                FirmaAdi = textBox1.Text.Trim(),
                UrunAdi = secilenUrun.ürünad,
                Adet = adet,
                BirimFiyat = birimFiyat,
                ToplamTutar = adet * birimFiyat,
                Tarih = DateTime.Now
            };

            VeriDeposu.irsaliyeler.Add(yeniIrsaliye);

            anaForm.TabloyuGuncelle();

            MessageBox.Show(
                $"İrsaliye No: {yeniIrsaliye.IrsaliyeNo}\n" +
                $"İşlem: {yeniIrsaliye.IslemTuru}\n" +
                $"Firma: {yeniIrsaliye.FirmaAdi}\n" +
                $"Ürün: {yeniIrsaliye.UrunAdi} ({yeniIrsaliye.Adet} adet)\n" +
                $"Toplam Tutar: {yeniIrsaliye.ToplamTutar:N2} ₺\n" +
                $"Tarih: {yeniIrsaliye.Tarih:dd.MM.yyyy HH:mm}",
                "İrsaliye Kesildi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            textBox1.Clear();
            numericUpDown1.Value = 0;
            OzetGuncelle();
        }
    }
}