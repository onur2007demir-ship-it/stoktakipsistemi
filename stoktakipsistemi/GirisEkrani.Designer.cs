namespace stoktakipsistemi
{
    partial class GirisEkrani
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
            panelAccent = new Panel();
            lblBaslik = new Label();
            lblAltBaslik = new Label();
            lblKullanici = new Label();
            panelUserBox = new Panel();
            textBox1 = new TextBox();
            lblSifre = new Label();
            panelPassBox = new Panel();
            textBox2 = new TextBox();
            button1 = new Button();
            lblBilgi = new Label();
            panelCard.SuspendLayout();
            panelUserBox.SuspendLayout();
            panelPassBox.SuspendLayout();
            SuspendLayout();
            // 
            // panelCard
            // 
            panelCard.BackColor = Color.FromArgb(26, 36, 56);
            panelCard.Controls.Add(lblBilgi);
            panelCard.Controls.Add(button1);
            panelCard.Controls.Add(panelPassBox);
            panelCard.Controls.Add(lblSifre);
            panelCard.Controls.Add(panelUserBox);
            panelCard.Controls.Add(lblKullanici);
            panelCard.Controls.Add(lblAltBaslik);
            panelCard.Controls.Add(lblBaslik);
            panelCard.Controls.Add(panelAccent);
            panelCard.Location = new Point(40, 35);
            panelCard.Name = "panelCard";
            panelCard.Size = new Size(380, 445);
            panelCard.TabIndex = 0;
            // 
            // panelAccent
            // 
            panelAccent.BackColor = Color.FromArgb(16, 185, 129);
            panelAccent.Dock = DockStyle.Top;
            panelAccent.Location = new Point(0, 0);
            panelAccent.Name = "panelAccent";
            panelAccent.Size = new Size(380, 5);
            panelAccent.TabIndex = 0;
            // 
            // lblBaslik
            // 
            lblBaslik.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.White;
            lblBaslik.Location = new Point(0, 38);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(380, 38);
            lblBaslik.TabIndex = 1;
            lblBaslik.Text = "STOK TAKİP SİSTEMİ";
            lblBaslik.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblAltBaslik
            // 
            lblAltBaslik.Font = new Font("Segoe UI", 9.5F);
            lblAltBaslik.ForeColor = Color.FromArgb(148, 163, 184);
            lblAltBaslik.Location = new Point(0, 78);
            lblAltBaslik.Name = "lblAltBaslik";
            lblAltBaslik.Size = new Size(380, 24);
            lblAltBaslik.TabIndex = 2;
            lblAltBaslik.Text = "Devam etmek için hesabınıza giriş yapın";
            lblAltBaslik.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblKullanici
            // 
            lblKullanici.AutoSize = true;
            lblKullanici.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblKullanici.ForeColor = Color.FromArgb(203, 213, 225);
            lblKullanici.Location = new Point(40, 134);
            lblKullanici.Name = "lblKullanici";
            lblKullanici.Size = new Size(109, 20);
            lblKullanici.TabIndex = 3;
            lblKullanici.Text = "KULLANICI ADI";
            // 
            // panelUserBox
            // 
            panelUserBox.BackColor = Color.FromArgb(15, 23, 42);
            panelUserBox.Controls.Add(textBox1);
            panelUserBox.Location = new Point(40, 160);
            panelUserBox.Name = "panelUserBox";
            panelUserBox.Size = new Size(300, 42);
            panelUserBox.TabIndex = 4;
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.FromArgb(15, 23, 42);
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Font = new Font("Segoe UI", 11F);
            textBox1.ForeColor = Color.White;
            textBox1.Location = new Point(12, 9);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(276, 25);
            textBox1.TabIndex = 0;
            // 
            // lblSifre
            // 
            lblSifre.AutoSize = true;
            lblSifre.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSifre.ForeColor = Color.FromArgb(203, 213, 225);
            lblSifre.Location = new Point(40, 224);
            lblSifre.Name = "lblSifre";
            lblSifre.Size = new Size(47, 20);
            lblSifre.TabIndex = 5;
            lblSifre.Text = "ŞİFRE";
            // 
            // panelPassBox
            // 
            panelPassBox.BackColor = Color.FromArgb(15, 23, 42);
            panelPassBox.Controls.Add(textBox2);
            panelPassBox.Location = new Point(40, 250);
            panelPassBox.Name = "panelPassBox";
            panelPassBox.Size = new Size(300, 42);
            panelPassBox.TabIndex = 6;
            // 
            // textBox2
            // 
            textBox2.BackColor = Color.FromArgb(15, 23, 42);
            textBox2.BorderStyle = BorderStyle.None;
            textBox2.Font = new Font("Segoe UI", 11F);
            textBox2.ForeColor = Color.White;
            textBox2.Location = new Point(12, 9);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(276, 25);
            textBox2.TabIndex = 0;
            textBox2.UseSystemPasswordChar = true;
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
            button1.Location = new Point(40, 326);
            button1.Name = "button1";
            button1.Size = new Size(300, 46);
            button1.TabIndex = 7;
            button1.Text = "GİRİŞ YAP";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // lblBilgi
            // 
            lblBilgi.Font = new Font("Segoe UI", 8.5F);
            lblBilgi.ForeColor = Color.FromArgb(100, 116, 139);
            lblBilgi.Location = new Point(0, 396);
            lblBilgi.Name = "lblBilgi";
            lblBilgi.Size = new Size(380, 24);
            lblBilgi.TabIndex = 8;
            lblBilgi.Text = "Personel & Depocu Yetkili Giriş Paneli";
            lblBilgi.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // GirisEkrani
            // 
            AcceptButton = button1;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(15, 23, 42);
            ClientSize = new Size(460, 515);
            Controls.Add(panelCard);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "GirisEkrani";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Stok Takip - Giriş";
            panelCard.ResumeLayout(false);
            panelCard.PerformLayout();
            panelUserBox.ResumeLayout(false);
            panelUserBox.PerformLayout();
            panelPassBox.ResumeLayout(false);
            panelPassBox.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelCard;
        private Panel panelAccent;
        private Label lblBaslik;
        private Label lblAltBaslik;
        private Label lblKullanici;
        private Panel panelUserBox;
        private TextBox textBox1;
        private Label lblSifre;
        private Panel panelPassBox;
        private TextBox textBox2;
        private Button button1;
        private Label lblBilgi;
    }
}