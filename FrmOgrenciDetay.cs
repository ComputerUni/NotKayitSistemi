using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Not_Kayit_Sistemi
{
    public partial class FrmOgrenciDetay : Form
    {
        public FrmOgrenciDetay()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection(@"Data Source=YOUR_PC_DB;Initial Catalog=DbNotKayit;Integrated Security=True;Trust Server Certificate=True");
        public string numara;
        private void FrmOgrenciDetay_Load(object sender, EventArgs e)
        {
            LblNumara.Text = numara;

            baglanti.Open();
            SqlCommand getir = new SqlCommand("SELECT * FROM TBLDERS WHERE OGRNUMARA=@p1",baglanti);
            getir.Parameters.AddWithValue("@p1", numara);
            SqlDataReader oku = getir.ExecuteReader();
            while(oku.Read())
            {
                //Veritabanındaki 2. ve 3. sütunları belirtiyoruz ad ve soyad var bu sütunlarda.
                LblAdSoyad.Text = oku[2].ToString() + " " + oku[3].ToString();
                LblSinav1.Text = oku[4].ToString();
                LblSinav2.Text = oku[5].ToString();
                LblSinav3.Text = oku[6].ToString();
                LblOrtalama.Text = oku[7].ToString();
                LblDurum.Text = oku[8].ToString();
                if (oku[8].ToString() == "True")
                {
                    LblDurum.Text = "Geçti";
                }
                else
                {
                    LblDurum.Text = "Kaldı";
                }
            }
            baglanti.Close();
        }
    }
}
