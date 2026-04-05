namespace Not_Kayit_Sistemi
{
    partial class FrmOgretmenDetay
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            groupBox1 = new GroupBox();
            button1 = new Button();
            TxtSoyad = new TextBox();
            label3 = new Label();
            TxtAd = new TextBox();
            MskNumara = new MaskedTextBox();
            label2 = new Label();
            label1 = new Label();
            groupBox2 = new GroupBox();
            TxtSinav3 = new TextBox();
            label6 = new Label();
            button2 = new Button();
            TxtSinav2 = new TextBox();
            label4 = new Label();
            TxtSinav1 = new TextBox();
            label5 = new Label();
            groupBox3 = new GroupBox();
            LblKalan = new Label();
            LblGecen = new Label();
            LblOrtalama = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            groupBox4 = new GroupBox();
            dataGridView1 = new DataGridView();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(TxtSoyad);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(TxtAd);
            groupBox1.Controls.Add(MskNumara);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.ForeColor = Color.Gold;
            groupBox1.Location = new Point(9, 5);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(304, 219);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Öğrenci Ekle";
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(42, 54, 80);
            button1.FlatStyle = FlatStyle.Flat;
            button1.Location = new Point(98, 169);
            button1.Name = "button1";
            button1.Size = new Size(170, 37);
            button1.TabIndex = 6;
            button1.Text = "Öğrenci Kaydet";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // TxtSoyad
            // 
            TxtSoyad.Location = new Point(98, 121);
            TxtSoyad.Name = "TxtSoyad";
            TxtSoyad.Size = new Size(170, 27);
            TxtSoyad.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(35, 124);
            label3.Name = "label3";
            label3.Size = new Size(57, 19);
            label3.TabIndex = 4;
            label3.Text = "Soyad:";
            // 
            // TxtAd
            // 
            TxtAd.Location = new Point(98, 88);
            TxtAd.Name = "TxtAd";
            TxtAd.Size = new Size(170, 27);
            TxtAd.TabIndex = 3;
            // 
            // MskNumara
            // 
            MskNumara.Location = new Point(98, 55);
            MskNumara.Mask = "0000";
            MskNumara.Name = "MskNumara";
            MskNumara.Size = new Size(170, 27);
            MskNumara.TabIndex = 2;
            MskNumara.ValidatingType = typeof(int);
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(59, 91);
            label2.Name = "label2";
            label2.Size = new Size(33, 19);
            label2.TabIndex = 1;
            label2.Text = "Ad:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(22, 60);
            label1.Name = "label1";
            label1.Size = new Size(70, 19);
            label1.TabIndex = 0;
            label1.Text = "Numara:";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(TxtSinav3);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(button2);
            groupBox2.Controls.Add(TxtSinav2);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(TxtSinav1);
            groupBox2.Controls.Add(label5);
            groupBox2.ForeColor = Color.Gold;
            groupBox2.Location = new Point(321, 5);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(304, 219);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Sınav Notları";
            groupBox2.Enter += groupBox2_Enter;
            // 
            // TxtSinav3
            // 
            TxtSinav3.Location = new Point(92, 118);
            TxtSinav3.Name = "TxtSinav3";
            TxtSinav3.Size = new Size(170, 27);
            TxtSinav3.TabIndex = 8;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(23, 121);
            label6.Name = "label6";
            label6.Size = new Size(63, 19);
            label6.TabIndex = 7;
            label6.Text = "Sınav 3:";
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(42, 54, 80);
            button2.FlatStyle = FlatStyle.Flat;
            button2.Location = new Point(92, 169);
            button2.Name = "button2";
            button2.Size = new Size(170, 37);
            button2.TabIndex = 6;
            button2.Text = "Güncelle";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // TxtSinav2
            // 
            TxtSinav2.Location = new Point(92, 85);
            TxtSinav2.Name = "TxtSinav2";
            TxtSinav2.Size = new Size(170, 27);
            TxtSinav2.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(22, 90);
            label4.Name = "label4";
            label4.Size = new Size(64, 19);
            label4.TabIndex = 4;
            label4.Text = "Sınav 2:";
            // 
            // TxtSinav1
            // 
            TxtSinav1.Location = new Point(92, 52);
            TxtSinav1.Name = "TxtSinav1";
            TxtSinav1.Size = new Size(170, 27);
            TxtSinav1.TabIndex = 3;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(22, 57);
            label5.Name = "label5";
            label5.Size = new Size(64, 19);
            label5.TabIndex = 1;
            label5.Text = "Sınav 1:";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(LblKalan);
            groupBox3.Controls.Add(LblGecen);
            groupBox3.Controls.Add(LblOrtalama);
            groupBox3.Controls.Add(label7);
            groupBox3.Controls.Add(label8);
            groupBox3.Controls.Add(label9);
            groupBox3.ForeColor = Color.Gold;
            groupBox3.Location = new Point(633, 5);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(304, 219);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "Sınav Notları";
            // 
            // LblKalan
            // 
            LblKalan.AutoSize = true;
            LblKalan.Font = new Font("Corbel", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 162);
            LblKalan.Location = new Point(183, 134);
            LblKalan.Name = "LblKalan";
            LblKalan.Size = new Size(30, 23);
            LblKalan.TabIndex = 10;
            LblKalan.Text = "00";
            // 
            // LblGecen
            // 
            LblGecen.AutoSize = true;
            LblGecen.Font = new Font("Corbel", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 162);
            LblGecen.Location = new Point(183, 103);
            LblGecen.Name = "LblGecen";
            LblGecen.Size = new Size(30, 23);
            LblGecen.TabIndex = 9;
            LblGecen.Text = "00";
            // 
            // LblOrtalama
            // 
            LblOrtalama.AutoSize = true;
            LblOrtalama.Font = new Font("Corbel", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 162);
            LblOrtalama.Location = new Point(183, 70);
            LblOrtalama.Name = "LblOrtalama";
            LblOrtalama.Size = new Size(30, 23);
            LblOrtalama.TabIndex = 8;
            LblOrtalama.Text = "00";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(80, 137);
            label7.Name = "label7";
            label7.Size = new Size(97, 19);
            label7.TabIndex = 7;
            label7.Text = "Kalan Sayısı:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(77, 106);
            label8.Name = "label8";
            label8.Size = new Size(100, 19);
            label8.TabIndex = 4;
            label8.Text = "Geçen Sayısı:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(96, 73);
            label9.Name = "label9";
            label9.Size = new Size(81, 19);
            label9.TabIndex = 1;
            label9.Text = "Ortalama:";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(dataGridView1);
            groupBox4.ForeColor = Color.Gold;
            groupBox4.Location = new Point(9, 227);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(928, 274);
            groupBox4.TabIndex = 3;
            groupBox4.TabStop = false;
            groupBox4.Text = "Sınav Notları";
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = Color.FromArgb(42, 54, 80);
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.SteelBlue;
            dataGridViewCellStyle1.Font = new Font("Corbel", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 162);
            dataGridViewCellStyle1.ForeColor = Color.Gold;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            dataGridView1.DefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.GridColor = Color.Gold;
            dataGridView1.Location = new Point(3, 23);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(922, 248);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellClick += dataGridView1_CellClick;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // FrmOgretmenDetay
            // 
            AutoScaleDimensions = new SizeF(9F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(42, 54, 80);
            ClientSize = new Size(949, 507);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Font = new Font("Corbel", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 162);
            ForeColor = Color.Gold;
            Margin = new Padding(4);
            Name = "FrmOgretmenDetay";
            Text = "FrmOgretmenDetay";
            Load += FrmOgretmenDetay_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Button button1;
        private TextBox TxtSoyad;
        private Label label3;
        private TextBox TxtAd;
        private MaskedTextBox MskNumara;
        private Label label2;
        private Label label1;
        private GroupBox groupBox2;
        private Button button2;
        private TextBox TxtSinav2;
        private Label label4;
        private TextBox TxtSinav1;
        private TextBox TxtSinav3;
        private Label label6;
        private Label label5;
        private GroupBox groupBox3;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label LblKalan;
        private Label LblGecen;
        private Label LblOrtalama;
        private GroupBox groupBox4;
        private DataGridView dataGridView1;
    }
}