namespace stoktakipsistemi
{
    partial class AlisSatisIrsaliye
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
            panelAdetBox = new Panel();
            numericUpDown1 = new NumericUpDown();
            label3 = new Label();
            panelFirmaBox = new Panel();
            textBox1 = new TextBox();
            label4 = new Label();
            panelUrunBox = new Panel();
            comboBox1 = new ComboBox();
            label1 = new Label();
            panelIslemTuru = new Panel();
            panelAlisBar = new Panel();
            radioButton2 = new RadioButton();
            panelIslemOrta = new Panel();
            radioButton1 = new RadioButton();
            panelSatisBar = new Panel();
            lblIslemTuru = new Label();
            panelDivider = new Panel();
            lblAltBaslik = new Label();
            lblBaslik = new Label();
            panelAccent = new Panel();
            panelCard.SuspendLayout();
            panelAdetBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            panelFirmaBox.SuspendLayout();
            panelUrunBox.SuspendLayout();
            panelIslemTuru.SuspendLayout();
            SuspendLayout();
            // 
            // panelCard
            // 
            panelCard.BackColor = Color.FromArgb(26, 36, 56);
            panelCard.Controls.Add(lblBilgi);
            panelCard.Controls.Add(button1);
            panelCard.Controls.Add(panelAdetBox);
            panelCard.Controls.Add(label3);
            panelCard.Controls.Add(panelFirmaBox);
            panelCard.Controls.Add(label4);
            panelCard.Controls.Add(panelUrunBox);
            panelCard.Controls.Add(label1);
            panelCard.Controls.Add(panelIslemTuru);
            panelCard.Controls.Add(lblIslemTuru);
            panelCard.Controls.Add(panelDivider);
            panelCard.Controls.Add(lblAltBaslik);
            panelCard.Controls.Add(lblBaslik);
            panelCard.Controls.Add(panelAccent);
            panelCard.Location = new Point(30, 26);
            panelCard.Name = "panelCard";
            panelCard.Size = new Size(500, 568);
            panelCard.TabIndex = 0;
            // 
            // lblBilgi
            // 
            lblBilgi.Font = new Font("Segoe UI", 8.5F);
            lblBilgi.ForeColor = Color.FromArgb(100, 116, 139);
            lblBilgi.Location = new Point(0, 534);
            lblBilgi.Name = "lblBilgi";
            lblBilgi.Size = new Size(500, 22);
            lblBilgi.TabIndex = 13;
            lblBilgi.Text = "İşlem sonrası stok adedi ve arşiv otomatik güncellenir";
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
            button1.Location = new Point(36, 474);
            button1.Name = "button1";
            button1.Size = new Size(428, 48);
            button1.TabIndex = 12;
            button1.Text = "İRSALİYE KES";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // panelAdetBox
            // 
            panelAdetBox.BackColor = Color.FromArgb(15, 23, 42);
            panelAdetBox.Controls.Add(numericUpDown1);
            panelAdetBox.Location = new Point(36, 404);
            panelAdetBox.Name = "panelAdetBox";
            panelAdetBox.Size = new Size(428, 42);
            panelAdetBox.TabIndex = 11;
            // 
            // numericUpDown1
            // 
            numericUpDown1.BackColor = Color.FromArgb(15, 23, 42);
            numericUpDown1.BorderStyle = BorderStyle.None;
            numericUpDown1.Font = new Font("Segoe UI", 11F);
            numericUpDown1.ForeColor = Color.White;
            numericUpDown1.Location = new Point(12, 9);
            numericUpDown1.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(404, 28);
            numericUpDown1.TabIndex = 0;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(203, 213, 225);
            label3.Location = new Point(36, 380);
            label3.Name = "label3";
            label3.Size = new Size(176, 20);
            label3.TabIndex = 10;
            label3.Text = "İŞLEM ADEDİ (MİKTAR)";
            // 
            // panelFirmaBox
            // 
            panelFirmaBox.BackColor = Color.FromArgb(15, 23, 42);
            panelFirmaBox.Controls.Add(textBox1);
            panelFirmaBox.Location = new Point(36, 318);
            panelFirmaBox.Name = "panelFirmaBox";
            panelFirmaBox.Size = new Size(428, 42);
            panelFirmaBox.TabIndex = 9;
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.FromArgb(15, 23, 42);
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Font = new Font("Segoe UI", 11F);
            textBox1.ForeColor = Color.White;
            textBox1.Location = new Point(12, 9);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(404, 25);
            textBox1.TabIndex = 0;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(203, 213, 225);
            label4.Location = new Point(36, 294);
            label4.Name = "label4";
            label4.Size = new Size(168, 20);
            label4.TabIndex = 8;
            label4.Text = "FİRMA / MÜŞTERİ ADI";
            // 
            // panelUrunBox
            // 
            panelUrunBox.BackColor = Color.FromArgb(15, 23, 42);
            panelUrunBox.Controls.Add(comboBox1);
            panelUrunBox.Location = new Point(36, 232);
            panelUrunBox.Name = "panelUrunBox";
            panelUrunBox.Size = new Size(428, 42);
            panelUrunBox.TabIndex = 7;
            // 
            // comboBox1
            // 
            comboBox1.BackColor = Color.FromArgb(15, 23, 42);
            comboBox1.Cursor = Cursors.Hand;
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.FlatStyle = FlatStyle.Flat;
            comboBox1.Font = new Font("Segoe UI", 10.5F);
            comboBox1.ForeColor = Color.White;
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(12, 7);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(404, 31);
            comboBox1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(203, 213, 225);
            label1.Location = new Point(36, 208);
            label1.Name = "label1";
            label1.Size = new Size(106, 20);
            label1.TabIndex = 6;
            label1.Text = "ÜRÜN SEÇİMİ";
            // 
            // panelIslemTuru
            // 
            panelIslemTuru.BackColor = Color.FromArgb(15, 23, 42);
            panelIslemTuru.Controls.Add(panelAlisBar);
            panelIslemTuru.Controls.Add(radioButton2);
            panelIslemTuru.Controls.Add(panelIslemOrta);
            panelIslemTuru.Controls.Add(radioButton1);
            panelIslemTuru.Controls.Add(panelSatisBar);
            panelIslemTuru.Location = new Point(36, 140);
            panelIslemTuru.Name = "panelIslemTuru";
            panelIslemTuru.Size = new Size(428, 48);
            panelIslemTuru.TabIndex = 5;
            // 
            // panelAlisBar
            // 
            panelAlisBar.BackColor = Color.FromArgb(16, 185, 129);
            panelAlisBar.Location = new Point(424, 0);
            panelAlisBar.Name = "panelAlisBar";
            panelAlisBar.Size = new Size(4, 48);
            panelAlisBar.TabIndex = 2;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Cursor = Cursors.Hand;
            radioButton2.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            radioButton2.ForeColor = Color.FromArgb(52, 211, 153);
            radioButton2.Location = new Point(232, 12);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(152, 25);
            radioButton2.TabIndex = 1;
            radioButton2.Text = "Alış (Stok Girişi)";
            radioButton2.UseVisualStyleBackColor = true;
            // 
            // panelIslemOrta
            // 
            panelIslemOrta.BackColor = Color.FromArgb(51, 65, 85);
            panelIslemOrta.Location = new Point(213, 10);
            panelIslemOrta.Name = "panelIslemOrta";
            panelIslemOrta.Size = new Size(1, 28);
            panelIslemOrta.TabIndex = 1;
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Checked = true;
            radioButton1.Cursor = Cursors.Hand;
            radioButton1.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            radioButton1.ForeColor = Color.FromArgb(248, 113, 113);
            radioButton1.Location = new Point(20, 12);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(162, 25);
            radioButton1.TabIndex = 0;
            radioButton1.TabStop = true;
            radioButton1.Text = "Satış (Stok Çıkışı)";
            radioButton1.UseVisualStyleBackColor = true;
            // 
            // panelSatisBar
            // 
            panelSatisBar.BackColor = Color.FromArgb(239, 68, 68);
            panelSatisBar.Location = new Point(0, 0);
            panelSatisBar.Name = "panelSatisBar";
            panelSatisBar.Size = new Size(4, 48);
            panelSatisBar.TabIndex = 0;
            // 
            // lblIslemTuru
            // 
            lblIslemTuru.AutoSize = true;
            lblIslemTuru.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblIslemTuru.ForeColor = Color.FromArgb(203, 213, 225);
            lblIslemTuru.Location = new Point(36, 116);
            lblIslemTuru.Name = "lblIslemTuru";
            lblIslemTuru.Size = new Size(97, 20);
            lblIslemTuru.TabIndex = 4;
            lblIslemTuru.Text = "İŞLEM TÜRÜ";
            // 
            // panelDivider
            // 
            panelDivider.BackColor = Color.FromArgb(51, 65, 85);
            panelDivider.Location = new Point(36, 98);
            panelDivider.Name = "panelDivider";
            panelDivider.Size = new Size(428, 1);
            panelDivider.TabIndex = 3;
            // 
            // lblAltBaslik
            // 
            lblAltBaslik.Font = new Font("Segoe UI", 9.5F);
            lblAltBaslik.ForeColor = Color.FromArgb(148, 163, 184);
            lblAltBaslik.Location = new Point(0, 62);
            lblAltBaslik.Name = "lblAltBaslik";
            lblAltBaslik.Size = new Size(500, 22);
            lblAltBaslik.TabIndex = 2;
            lblAltBaslik.Text = "Stok hareketini seçin ve irsaliye oluşturun";
            lblAltBaslik.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblBaslik
            // 
            lblBaslik.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.White;
            lblBaslik.Location = new Point(0, 26);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(500, 36);
            lblBaslik.TabIndex = 1;
            lblBaslik.Text = "ALIŞ / SATIŞ İRSALİYESİ";
            lblBaslik.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelAccent
            // 
            panelAccent.BackColor = Color.FromArgb(16, 185, 129);
            panelAccent.Dock = DockStyle.Top;
            panelAccent.Location = new Point(0, 0);
            panelAccent.Name = "panelAccent";
            panelAccent.Size = new Size(500, 5);
            panelAccent.TabIndex = 0;
            // 
            // AlisSatisIrsaliye
            // 
            AcceptButton = button1;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(15, 23, 42);
            ClientSize = new Size(560, 620);
            Controls.Add(panelCard);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "AlisSatisIrsaliye";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Stok Takip - Alış / Satış İrsaliyesi";
            Load += AlisSatisIrsaliye_Load;
            panelCard.ResumeLayout(false);
            panelCard.PerformLayout();
            panelAdetBox.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            panelFirmaBox.ResumeLayout(false);
            panelFirmaBox.PerformLayout();
            panelUrunBox.ResumeLayout(false);
            panelIslemTuru.ResumeLayout(false);
            panelIslemTuru.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelCard;
        private Panel panelAccent;
        private Label lblBaslik;
        private Label lblAltBaslik;
        private Panel panelDivider;
        private Label lblIslemTuru;
        private Panel panelIslemTuru;
        private Panel panelSatisBar;
        private RadioButton radioButton1;
        private Panel panelIslemOrta;
        private RadioButton radioButton2;
        private Panel panelAlisBar;
        private Label label1;
        private Panel panelUrunBox;
        private ComboBox comboBox1;
        private Label label4;
        private Panel panelFirmaBox;
        private TextBox textBox1;
        private Label label3;
        private Panel panelAdetBox;
        private NumericUpDown numericUpDown1;
        private Button button1;
        private Label lblBilgi;
    }
}