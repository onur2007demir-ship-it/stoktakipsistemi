using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using proje.sts;

namespace stoktakipsistemi
{
    public partial class IrsaliyeArsiv : Form
    {
        public IrsaliyeArsiv()
        {
            InitializeComponent();
        }

        private void IrsaliyeArsiv_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = VeriDeposu.irsaliyeler;

            
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ReadOnly = true;

            
            dataGridView1.Columns["IrsaliyeNo"].HeaderText = "İrsaliye No";
            dataGridView1.Columns["IslemTuru"].HeaderText = "İşlem Türü";
            dataGridView1.Columns["FirmaAdi"].HeaderText = "Firma Adı";
            dataGridView1.Columns["UrunAdi"].HeaderText = "Ürün Adı";
            dataGridView1.Columns["Adet"].HeaderText = "Adet";
            dataGridView1.Columns["BirimFiyat"].HeaderText = "Birim Fiyat";
            dataGridView1.Columns["ToplamTutar"].HeaderText = "Toplam Tutar";
            dataGridView1.Columns["Tarih"].HeaderText = "Tarih";

            
            dataGridView1.Columns["BirimFiyat"].DefaultCellStyle.Format = "N2";
            dataGridView1.Columns["ToplamTutar"].DefaultCellStyle.Format = "N2";
            dataGridView1.Columns["Tarih"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
        }
    }
}
