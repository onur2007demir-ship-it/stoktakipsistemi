namespace stoktakipsistemi
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            panel1 = new Panel();
            button5 = new Button();
            panel3 = new Panel();
            button4 = new Button();
            button3 = new Button();
            panel2 = new Panel();
            button1 = new Button();
            timer1 = new System.Windows.Forms.Timer(components);
            panel4 = new Panel();
            label6 = new Label();
            label2 = new Label();
            panel5 = new Panel();
            label7 = new Label();
            label3 = new Label();
            panel6 = new Panel();
            label8 = new Label();
            label4 = new Label();
            panel7 = new Panel();
            label9 = new Label();
            label5 = new Label();
            label1 = new Label();
            panel8 = new Panel();
            label10 = new Label();
            dataGridView1 = new DataGridView();
            panel1.SuspendLayout();
            panel4.SuspendLayout();
            panel5.SuspendLayout();
            panel6.SuspendLayout();
            panel7.SuspendLayout();
            panel8.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(16, 13, 28);
            panel1.Controls.Add(button5);
            panel1.Controls.Add(panel3);
            panel1.Controls.Add(button4);
            panel1.Controls.Add(button3);
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(button1);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(61, 618);
            panel1.TabIndex = 0;
            // 
            // button5
            // 
            button5.BackColor = Color.FromArgb(0, 64, 0);
            button5.Dock = DockStyle.Top;
            button5.FlatStyle = FlatStyle.Flat;
            button5.ForeColor = Color.Green;
            button5.ImageAlign = ContentAlignment.MiddleLeft;
            button5.Location = new Point(0, 199);
            button5.Name = "button5";
            button5.Size = new Size(61, 30);
            button5.TabIndex = 4;
            button5.Text = "➕ Yeni Ürün Kayıt";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(16, 13, 28);
            panel3.Dock = DockStyle.Top;
            panel3.Location = new Point(0, 130);
            panel3.Name = "panel3";
            panel3.Size = new Size(61, 69);
            panel3.TabIndex = 5;
            // 
            // button4
            // 
            button4.BackColor = Color.FromArgb(30, 41, 59);
            button4.Dock = DockStyle.Top;
            button4.FlatStyle = FlatStyle.Popup;
            button4.ForeColor = Color.Silver;
            button4.ImageAlign = ContentAlignment.MiddleLeft;
            button4.Location = new Point(0, 100);
            button4.Name = "button4";
            button4.Size = new Size(61, 30);
            button4.TabIndex = 3;
            button4.Text = "📜 İrsaliye Arşivi";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(30, 41, 59);
            button3.Dock = DockStyle.Top;
            button3.FlatStyle = FlatStyle.Popup;
            button3.ForeColor = Color.Silver;
            button3.ImageAlign = ContentAlignment.MiddleLeft;
            button3.Location = new Point(0, 70);
            button3.Name = "button3";
            button3.Size = new Size(61, 30);
            button3.TabIndex = 2;
            button3.Text = "🔄 Alış Satış İrsaliye";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click_1;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(16, 13, 28);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 29);
            panel2.Name = "panel2";
            panel2.Size = new Size(61, 41);
            panel2.TabIndex = 1;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(30, 41, 59);
            button1.Dock = DockStyle.Top;
            button1.FlatStyle = FlatStyle.Popup;
            button1.ForeColor = Color.Silver;
            button1.Location = new Point(0, 0);
            button1.Name = "button1";
            button1.Size = new Size(61, 29);
            button1.TabIndex = 1;
            button1.Text = "▶";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // timer1
            // 
            timer1.Interval = 10;
            timer1.Tick += timer1_Tick;
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(30, 41, 59);
            panel4.Controls.Add(label6);
            panel4.Controls.Add(label2);
            panel4.Location = new Point(136, 70);
            panel4.Name = "panel4";
            panel4.Size = new Size(193, 103);
            panel4.TabIndex = 1;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 17F);
            label6.ForeColor = Color.Silver;
            label6.Location = new Point(13, 40);
            label6.Name = "label6";
            label6.Size = new Size(33, 40);
            label6.TabIndex = 6;
            label6.Text = "0";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F);
            label2.ForeColor = Color.Silver;
            label2.Location = new Point(0, 3);
            label2.Name = "label2";
            label2.Size = new Size(158, 23);
            label2.TabIndex = 5;
            label2.Text = "Toplam Ürün Çeşidi";
            // 
            // panel5
            // 
            panel5.BackColor = Color.FromArgb(30, 41, 59);
            panel5.Controls.Add(label7);
            panel5.Controls.Add(label3);
            panel5.Location = new Point(363, 70);
            panel5.Name = "panel5";
            panel5.Size = new Size(193, 103);
            panel5.TabIndex = 2;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 17F);
            label7.ForeColor = Color.Silver;
            label7.Location = new Point(14, 40);
            label7.Name = "label7";
            label7.Size = new Size(33, 40);
            label7.TabIndex = 7;
            label7.Text = "0";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F);
            label3.ForeColor = Color.Silver;
            label3.Location = new Point(0, 3);
            label3.Name = "label3";
            label3.Size = new Size(140, 23);
            label3.TabIndex = 6;
            label3.Text = "Kritik Stok Uyarısı";
            // 
            // panel6
            // 
            panel6.BackColor = Color.FromArgb(30, 41, 59);
            panel6.Controls.Add(label8);
            panel6.Controls.Add(label4);
            panel6.Location = new Point(585, 70);
            panel6.Name = "panel6";
            panel6.Size = new Size(193, 103);
            panel6.TabIndex = 2;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 17F);
            label8.ForeColor = Color.Silver;
            label8.Location = new Point(14, 40);
            label8.Name = "label8";
            label8.Size = new Size(33, 40);
            label8.TabIndex = 7;
            label8.Text = "0";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F);
            label4.ForeColor = Color.Silver;
            label4.Location = new Point(0, 3);
            label4.Name = "label4";
            label4.Size = new Size(152, 23);
            label4.TabIndex = 6;
            label4.Text = "Depo Stok Maliyeti";
            // 
            // panel7
            // 
            panel7.BackColor = Color.FromArgb(30, 41, 59);
            panel7.Controls.Add(label9);
            panel7.Controls.Add(label5);
            panel7.Location = new Point(799, 70);
            panel7.Name = "panel7";
            panel7.Size = new Size(193, 103);
            panel7.TabIndex = 2;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 17F);
            label9.ForeColor = Color.Silver;
            label9.Location = new Point(14, 40);
            label9.Name = "label9";
            label9.Size = new Size(33, 40);
            label9.TabIndex = 7;
            label9.Text = "0";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10F);
            label5.ForeColor = Color.Silver;
            label5.Location = new Point(0, 3);
            label5.Name = "label5";
            label5.Size = new Size(120, 23);
            label5.TabIndex = 6;
            label5.Text = "Kesilen İrsaliye";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.ForeColor = Color.Silver;
            label1.Location = new Point(527, 9);
            label1.Name = "label1";
            label1.Size = new Size(88, 46);
            label1.TabIndex = 3;
            label1.Text = "Stok";
            // 
            // panel8
            // 
            panel8.BackColor = Color.FromArgb(30, 41, 59);
            panel8.BorderStyle = BorderStyle.Fixed3D;
            panel8.Controls.Add(label10);
            panel8.Location = new Point(136, 216);
            panel8.Name = "panel8";
            panel8.Size = new Size(856, 55);
            panel8.TabIndex = 5;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label10.ForeColor = Color.Silver;
            label10.Location = new Point(11, 11);
            label10.Name = "label10";
            label10.Size = new Size(227, 23);
            label10.TabIndex = 8;
            label10.Text = "Canlı Depo Envanter Listesi";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(136, 267);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(856, 234);
            dataGridView1.TabIndex = 6;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(15, 23, 42);
            ClientSize = new Size(1102, 618);
            Controls.Add(label1);
            Controls.Add(panel7);
            Controls.Add(panel6);
            Controls.Add(panel5);
            Controls.Add(panel1);
            Controls.Add(panel4);
            Controls.Add(dataGridView1);
            Controls.Add(panel8);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            panel7.ResumeLayout(false);
            panel7.PerformLayout();
            panel8.ResumeLayout(false);
            panel8.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Button button1;
        private System.Windows.Forms.Timer timer1;
        private Button button4;
        private Button button3;
        private Button button5;
        private Panel panel2;
        private Panel panel3;
        private Panel panel4;
        private Panel panel5;
        private Panel panel6;
        private Panel panel7;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Panel panel8;
        private Label label10;
        private DataGridView dataGridView1;
    }
}
