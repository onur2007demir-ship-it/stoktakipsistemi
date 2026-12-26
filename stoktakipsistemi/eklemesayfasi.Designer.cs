namespace stoktakipsistemi
{
    partial class eklemesayfasi
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelCard = new Panel();
            lblBilgi = new Label();
            button1 = new Button();
            panelSatisBox = new Panel();
            numericUpDown3 = new NumericUpDown();
            lblSatis = new Label();
            panelAlisBox = new Panel();
            numericUpDown2 = new NumericUpDown();
            lblAlis = new Label();
            panelKritikBox = new Panel();
            numericUpDown5 = new NumericUpDown();
            lblKritik = new Label();
            panelAdetBox = new Panel();
            numericUpDown1 = new NumericUpDown();
            lblAdet = new Label();
            panelSktBox = new Panel();
            dateTimePicker1 = new DateTimePicker();
            lblSkt = new Label();
            panelKategoriBox = new Panel();
            comboBox1 = new ComboBox();
            lblKategori = new Label();
            panelUrunAdBox = new Panel();
            textBox2 = new TextBox();
            lblUrunAd = new Label();
            panelSeriNoBox = new Panel();
            textBox1 = new TextBox();
            lblSeriNo = new Label();
            panelDivider = new Panel();
            lblAltBaslik = new Label();
            lblBaslik = new Label();
            panelAccent = new Panel();
            panelCard.SuspendLayout();
            panelSatisBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown3).BeginInit();
            panelAlisBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown2).BeginInit();
            panelKritikBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown5).BeginInit();
            panelAdetBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            panelSktBox.SuspendLayout();
            panelKategoriBox.SuspendLayout();
            panelUrunAdBox.SuspendLayout();
            panelSeriNoBox.SuspendLayout();
            SuspendLayout();
            // 
            // panelCard
            // 
            panelCard.BackColor = Color.FromArgb(26, 36, 56);
            panelCard.Controls.Add(lblBilgi);
            panelCard.Controls.Add(button1);
            panelCard.Controls.Add(panelSatisBox);
            panelCard.Controls.Add(lblSatis);
            panelCard.Controls.Add(panelAlisBox);
            panelCard.Controls.Add(lblAlis);
            panelCard.Controls.Add(panelKritikBox);
            panelCard.Controls.Add(lblKritik);
            panelCard.Controls.Add(panelAdetBox);
            panelCard.Controls.Add(lblAdet);
            panelCard.Controls.Add(panelSktBox);
            panelCard.Controls.Add(lblSkt);
            panelCard.Controls.Add(panelKategoriBox);
            panelCard.Controls.Add(lblKategori);
            panelCard.Controls.Add(panelUrunAdBox);
            panelCard.Controls.Add(lblUrunAd);
            panelCard.Controls.Add(panelSeriNoBox);
            panelCard.Controls.Add(lblSeriNo);
            panelCard.Controls.Add(panelDivider);
            panelCard.Controls.Add(lblAltBaslik);
            panelCard.Controls.Add(lblBaslik);
            panelCard.Controls.Add(panelAccent);
            panelCard.Location = new Point(28, 20);
            panelCard.Name = "panelCard";
            panelCard.Size = new Size(584, 538);
            panelCard.TabIndex = 0;
            // 
            // lblBilgi
            // 
            lblBilgi.Font = new Font("Segoe UI", 8.5F);
            lblBilgi.ForeColor = Color.FromArgb(148, 163, 184);
            lblBilgi.Location = new Point(16, 486);
            lblBilgi.Name = "lblBilgi";
            lblBilgi.Size = new Size(552, 26);
            lblBilgi.TabIndex = 21;
            lblBilgi.Text = "Kayıt sonrası depo tablosu ve üst kartlar otomatik güncellenir";
            lblBilgi.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(16, 185, 129);
            button1.Cursor = Cursors.Hand;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatAppearance.MouseDownBackColor = Color.FromArgb(4, 120, 87);
            button1.FlatAppearance.MouseOverBackColor = Color.FromArgb(5, 150, 105);
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            button1.ForeColor = Color.White;
            button1.Location = new Point(36, 424);
            button1.Name = "button1";
            button1.Size = new Size(512, 48);
            button1.TabIndex = 20;
            button1.Text = "ÜRÜNÜ KAYDET";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // panelSatisBox
            // 
            panelSatisBox.BackColor = Color.FromArgb(15, 23, 42);
            panelSatisBox.Controls.Add(numericUpDown3);
            panelSatisBox.Location = new Point(304, 356);
            panelSatisBox.Name = "panelSatisBox";
            panelSatisBox.Size = new Size(244, 40);
            panelSatisBox.TabIndex = 19;
            // 
            // numericUpDown3
            // 
            numericUpDown3.BackColor = Color.FromArgb(15, 23, 42);
            numericUpDown3.BorderStyle = BorderStyle.None;
            numericUpDown3.DecimalPlaces = 2;
            numericUpDown3.Font = new Font("Segoe UI", 11F);
            numericUpDown3.ForeColor = Color.White;
            numericUpDown3.Location = new Point(12, 8);
            numericUpDown3.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            numericUpDown3.Name = "numericUpDown3";
            numericUpDown3.Size = new Size(220, 28);
            numericUpDown3.TabIndex = 0;
            // 
            // lblSatis
            // 
            lblSatis.AutoSize = true;
            lblSatis.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSatis.ForeColor = Color.FromArgb(203, 213, 225);
            lblSatis.Location = new Point(304, 334);
            lblSatis.Name = "lblSatis";
            lblSatis.Size = new Size(123, 20);
            lblSatis.TabIndex = 18;
            lblSatis.Text = "SATIŞ FİYATI (₺)";
            // 
            // panelAlisBox
            // 
            panelAlisBox.BackColor = Color.FromArgb(15, 23, 42);
            panelAlisBox.Controls.Add(numericUpDown2);
            panelAlisBox.Location = new Point(36, 356);
            panelAlisBox.Name = "panelAlisBox";
            panelAlisBox.Size = new Size(244, 40);
            panelAlisBox.TabIndex = 17;
            // 
            // numericUpDown2
            // 
            numericUpDown2.BackColor = Color.FromArgb(15, 23, 42);
            numericUpDown2.BorderStyle = BorderStyle.None;
            numericUpDown2.DecimalPlaces = 2;
            numericUpDown2.Font = new Font("Segoe UI", 11F);
            numericUpDown2.ForeColor = Color.White;
            numericUpDown2.Location = new Point(12, 8);
            numericUpDown2.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            numericUpDown2.Name = "numericUpDown2";
            numericUpDown2.Size = new Size(220, 28);
            numericUpDown2.TabIndex = 0;
            // 
            // lblAlis
            // 
            lblAlis.AutoSize = true;
            lblAlis.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAlis.ForeColor = Color.FromArgb(203, 213, 225);
            lblAlis.Location = new Point(36, 334);
            lblAlis.Name = "lblAlis";
            lblAlis.Size = new Size(115, 20);
            lblAlis.TabIndex = 16;
            lblAlis.Text = "ALIŞ FİYATI (₺)";
            // 
            // panelKritikBox
            // 
            panelKritikBox.BackColor = Color.FromArgb(15, 23, 42);
            panelKritikBox.Controls.Add(numericUpDown5);
            panelKritikBox.Location = new Point(304, 278);
            panelKritikBox.Name = "panelKritikBox";
            panelKritikBox.Size = new Size(244, 40);
            panelKritikBox.TabIndex = 15;
            // 
            // numericUpDown5
            // 
            numericUpDown5.BackColor = Color.FromArgb(15, 23, 42);
            numericUpDown5.BorderStyle = BorderStyle.None;
            numericUpDown5.Font = new Font("Segoe UI", 11F);
            numericUpDown5.ForeColor = Color.White;
            numericUpDown5.Location = new Point(12, 8);
            numericUpDown5.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numericUpDown5.Name = "numericUpDown5";
            numericUpDown5.Size = new Size(220, 28);
            numericUpDown5.TabIndex = 0;
            // 
            // lblKritik
            // 
            lblKritik.AutoSize = true;
            lblKritik.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblKritik.ForeColor = Color.FromArgb(203, 213, 225);
            lblKritik.Location = new Point(304, 256);
            lblKritik.Name = "lblKritik";
            lblKritik.Size = new Size(149, 20);
            lblKritik.TabIndex = 14;
            lblKritik.Text = "KRİTİK STOK ADEDİ";
            // 
            // panelAdetBox
            // 
            panelAdetBox.BackColor = Color.FromArgb(15, 23, 42);
            panelAdetBox.Controls.Add(numericUpDown1);
            panelAdetBox.Location = new Point(36, 278);
            panelAdetBox.Name = "panelAdetBox";
            panelAdetBox.Size = new Size(244, 40);
            panelAdetBox.TabIndex = 13;
            // 
            // numericUpDown1
            // 
            numericUpDown1.BackColor = Color.FromArgb(15, 23, 42);
            numericUpDown1.BorderStyle = BorderStyle.None;
            numericUpDown1.Font = new Font("Segoe UI", 11F);
            numericUpDown1.ForeColor = Color.White;
            numericUpDown1.Location = new Point(12, 8);
            numericUpDown1.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(220, 28);
            numericUpDown1.TabIndex = 0;
            // 
            // lblAdet
            // 
            lblAdet.AutoSize = true;
            lblAdet.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAdet.ForeColor = Color.FromArgb(203, 213, 225);
            lblAdet.Location = new Point(36, 256);
            lblAdet.Name = "lblAdet";
            lblAdet.Size = new Size(144, 20);
            lblAdet.TabIndex = 12;
            lblAdet.Text = "BAŞLANGIÇ ADEDİ";
            // 
            // panelSktBox
            // 
            panelSktBox.BackColor = Color.FromArgb(15, 23, 42);
            panelSktBox.Controls.Add(dateTimePicker1);
            panelSktBox.Location = new Point(304, 200);
            panelSktBox.Name = "panelSktBox";
            panelSktBox.Size = new Size(244, 40);
            panelSktBox.TabIndex = 11;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Font = new Font("Segoe UI", 10.5F);
            dateTimePicker1.Format = DateTimePickerFormat.Short;
            dateTimePicker1.Location = new Point(10, 5);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(224, 31);
            dateTimePicker1.TabIndex = 0;
            // 
            // lblSkt
            // 
            lblSkt.AutoSize = true;
            lblSkt.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSkt.ForeColor = Color.FromArgb(203, 213, 225);
            lblSkt.Location = new Point(304, 178);
            lblSkt.Name = "lblSkt";
            lblSkt.Size = new Size(183, 20);
            lblSkt.TabIndex = 10;
            lblSkt.Text = "SON KULLANMA TARİHİ";
            // 
            // panelKategoriBox
            // 
            panelKategoriBox.BackColor = Color.FromArgb(15, 23, 42);
            panelKategoriBox.Controls.Add(comboBox1);
            panelKategoriBox.Location = new Point(36, 200);
            panelKategoriBox.Name = "panelKategoriBox";
            panelKategoriBox.Size = new Size(244, 40);
            panelKategoriBox.TabIndex = 9;
            // 
            // comboBox1
            // 
            comboBox1.BackColor = Color.FromArgb(15, 23, 42);
            comboBox1.FlatStyle = FlatStyle.Flat;
            comboBox1.Font = new Font("Segoe UI", 10.5F);
            comboBox1.ForeColor = Color.White;
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(10, 5);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(224, 31);
            comboBox1.TabIndex = 0;
            // 
            // lblKategori
            // 
            lblKategori.AutoSize = true;
            lblKategori.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblKategori.ForeColor = Color.FromArgb(203, 213, 225);
            lblKategori.Location = new Point(36, 178);
            lblKategori.Name = "lblKategori";
            lblKategori.Size = new Size(83, 20);
            lblKategori.TabIndex = 8;
            lblKategori.Text = "KATEGORİ";
            // 
            // panelUrunAdBox
            // 
            panelUrunAdBox.BackColor = Color.FromArgb(15, 23, 42);
            panelUrunAdBox.Controls.Add(textBox2);
            panelUrunAdBox.Location = new Point(304, 122);
            panelUrunAdBox.Name = "panelUrunAdBox";
            panelUrunAdBox.Size = new Size(244, 40);
            panelUrunAdBox.TabIndex = 7;
            // 
            // textBox2
            // 
            textBox2.BackColor = Color.FromArgb(15, 23, 42);
            textBox2.BorderStyle = BorderStyle.None;
            textBox2.Font = new Font("Segoe UI", 11F);
            textBox2.ForeColor = Color.White;
            textBox2.Location = new Point(12, 8);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(220, 25);
            textBox2.TabIndex = 0;
            // 
            // lblUrunAd
            // 
            lblUrunAd.AutoSize = true;
            lblUrunAd.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblUrunAd.ForeColor = Color.FromArgb(203, 213, 225);
            lblUrunAd.Location = new Point(304, 100);
            lblUrunAd.Name = "lblUrunAd";
            lblUrunAd.Size = new Size(84, 20);
            lblUrunAd.TabIndex = 6;
            lblUrunAd.Text = "ÜRÜN ADI";
            // 
            // panelSeriNoBox
            // 
            panelSeriNoBox.BackColor = Color.FromArgb(15, 23, 42);
            panelSeriNoBox.Controls.Add(textBox1);
            panelSeriNoBox.Location = new Point(36, 122);
            panelSeriNoBox.Name = "panelSeriNoBox";
            panelSeriNoBox.Size = new Size(244, 40);
            panelSeriNoBox.TabIndex = 5;
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.FromArgb(15, 23, 42);
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Font = new Font("Segoe UI", 11F);
            textBox1.ForeColor = Color.White;
            textBox1.Location = new Point(12, 8);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(220, 25);
            textBox1.TabIndex = 0;
            // 
            // lblSeriNo
            // 
            lblSeriNo.AutoSize = true;
            lblSeriNo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSeriNo.ForeColor = Color.FromArgb(203, 213, 225);
            lblSeriNo.Location = new Point(36, 100);
            lblSeriNo.Name = "lblSeriNo";
            lblSeriNo.Size = new Size(67, 20);
            lblSeriNo.TabIndex = 4;
            lblSeriNo.Text = "SERİ NO";
            // 
            // panelDivider
            // 
            panelDivider.BackColor = Color.FromArgb(51, 65, 85);
            panelDivider.Location = new Point(36, 84);
            panelDivider.Name = "panelDivider";
            panelDivider.Size = new Size(512, 1);
            panelDivider.TabIndex = 3;
            // 
            // lblAltBaslik
            // 
            lblAltBaslik.Font = new Font("Segoe UI", 9.5F);
            lblAltBaslik.ForeColor = Color.FromArgb(148, 163, 184);
            lblAltBaslik.Location = new Point(0, 52);
            lblAltBaslik.Name = "lblAltBaslik";
            lblAltBaslik.Size = new Size(584, 22);
            lblAltBaslik.TabIndex = 2;
            lblAltBaslik.Text = "Depoya yeni ürün kaydı oluşturun ve stok bilgilerini girin";
            lblAltBaslik.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblBaslik
            // 
            lblBaslik.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.White;
            lblBaslik.Location = new Point(0, 18);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(584, 34);
            lblBaslik.TabIndex = 1;
            lblBaslik.Text = "YENİ ÜRÜN EKLE";
            lblBaslik.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelAccent
            // 
            panelAccent.BackColor = Color.FromArgb(16, 185, 129);
            panelAccent.Dock = DockStyle.Top;
            panelAccent.Location = new Point(0, 0);
            panelAccent.Name = "panelAccent";
            panelAccent.Size = new Size(584, 5);
            panelAccent.TabIndex = 0;
            // 
            // eklemesayfasi
            // 
            AcceptButton = button1;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(15, 23, 42);
            ClientSize = new Size(640, 578);
            Controls.Add(panelCard);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "eklemesayfasi";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Stok Takip - Yeni Ürün Ekle";
            Load += eklemesayfasi_Load;
            panelCard.ResumeLayout(false);
            panelCard.PerformLayout();
            panelSatisBox.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)numericUpDown3).EndInit();
            panelAlisBox.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)numericUpDown2).EndInit();
            panelKritikBox.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)numericUpDown5).EndInit();
            panelAdetBox.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            panelSktBox.ResumeLayout(false);
            panelKategoriBox.ResumeLayout(false);
            panelUrunAdBox.ResumeLayout(false);
            panelUrunAdBox.PerformLayout();
            panelSeriNoBox.ResumeLayout(false);
            panelSeriNoBox.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelCard;
        private Panel panelAccent;
        private Label lblBaslik;
        private Label lblAltBaslik;
        private Panel panelDivider;
        private Label lblSeriNo;
        private Panel panelSeriNoBox;
        private TextBox textBox1;
        private Label lblUrunAd;
        private Panel panelUrunAdBox;
        private TextBox textBox2;
        private Label lblKategori;
        private Panel panelKategoriBox;
        private ComboBox comboBox1;
        private Label lblSkt;
        private Panel panelSktBox;
        private DateTimePicker dateTimePicker1;
        private Label lblAdet;
        private Panel panelAdetBox;
        private NumericUpDown numericUpDown1;
        private Label lblKritik;
        private Panel panelKritikBox;
        private NumericUpDown numericUpDown5;
        private Label lblAlis;
        private Panel panelAlisBox;
        private NumericUpDown numericUpDown2;
        private Label lblSatis;
        private Panel panelSatisBox;
        private NumericUpDown numericUpDown3;
        private Button button1;
        private Label lblBilgi;
    }
}