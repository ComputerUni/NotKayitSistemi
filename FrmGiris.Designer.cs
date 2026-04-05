namespace Not_Kayit_Sistemi
{
    partial class FrmGiris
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmGiris));
            label1 = new Label();
            BtnGirisYap = new Button();
            pictureBox1 = new PictureBox();
            label2 = new Label();
            maskedTextBox1 = new MaskedTextBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Corbel", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 162);
            label1.ForeColor = Color.Gold;
            label1.Location = new Point(58, 106);
            label1.Name = "label1";
            label1.Size = new Size(147, 19);
            label1.TabIndex = 0;
            label1.Text = "ÖĞRENCİ NUMARA:";
            // 
            // BtnGirisYap
            // 
            BtnGirisYap.BackColor = Color.FromArgb(42, 54, 80);
            BtnGirisYap.FlatStyle = FlatStyle.Flat;
            BtnGirisYap.ForeColor = Color.Gold;
            BtnGirisYap.Location = new Point(108, 140);
            BtnGirisYap.Name = "BtnGirisYap";
            BtnGirisYap.Size = new Size(221, 40);
            BtnGirisYap.TabIndex = 2;
            BtnGirisYap.Text = "Giriş Yap";
            BtnGirisYap.UseVisualStyleBackColor = false;
            BtnGirisYap.Click += BtnGirisYap_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(-1, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(92, 86);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Corbel", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 162);
            label2.ForeColor = Color.Gold;
            label2.Location = new Point(108, 31);
            label2.Name = "label2";
            label2.Size = new Size(279, 26);
            label2.TabIndex = 4;
            label2.Text = "OKUL SİSTEMİ GİRİŞ SAYFASI";
            // 
            // maskedTextBox1
            // 
            maskedTextBox1.Location = new Point(211, 103);
            maskedTextBox1.Mask = "0000";
            maskedTextBox1.Name = "maskedTextBox1";
            maskedTextBox1.Size = new Size(188, 27);
            maskedTextBox1.TabIndex = 1;
            maskedTextBox1.ValidatingType = typeof(int);
            maskedTextBox1.MaskInputRejected += maskedTextBox1_MaskInputRejected;
            maskedTextBox1.TextChanged += maskedTextBox1_TextChanged;
            // 
            // FrmGiris
            // 
            AutoScaleDimensions = new SizeF(9F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(42, 54, 80);
            ClientSize = new Size(445, 192);
            Controls.Add(label2);
            Controls.Add(pictureBox1);
            Controls.Add(BtnGirisYap);
            Controls.Add(maskedTextBox1);
            Controls.Add(label1);
            Font = new Font("Corbel", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ForeColor = Color.White;
            Margin = new Padding(4);
            Name = "FrmGiris";
            Text = "ÖğrenciNotKayitSistemi";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button BtnGirisYap;
        private PictureBox pictureBox1;
        private Label label2;
        private MaskedTextBox maskedTextBox1;
    }
}
