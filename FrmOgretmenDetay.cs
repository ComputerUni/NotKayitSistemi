using Microsoft.Data.SqlClient;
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
    public partial class FrmOgretmenDetay : Form
    {
        public FrmOgretmenDetay()
        {
            InitializeComponent();
        }

        SqlConnection baglanti = new SqlConnection(@"Data Source=YOUR_PC_DB;Initial Catalog=DbNotKayit;Integrated Security=True;Trust Server Certificate=True");

        void Listele()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM TBLDERS", baglanti);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        void GecenKalanHesapla()
        {
            baglanti.Open();
            SqlCommand gecen = new SqlCommand("SELECT COUNT(*) FROM TBLDERS WHERE DURUM=1", baglanti);
            LblGecen.Text = gecen.ExecuteScalar().ToString();

            SqlCommand kalan = new SqlCommand("SELECT COUNT(*) FROM TBLDERS WHERE DURUM=0", baglanti);
            LblKalan.Text = kalan.ExecuteScalar().ToString();
            baglanti.Close();

        }
        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void FrmOgretmenDetay_Load(object sender, EventArgs e)
        {
            Listele();
            GecenKalanHesapla();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand ekle = new SqlCommand("INSERT INTO TBLDERS (OGRNUMARA, OGRAD, OGRSOYAD) VALUES (@P1, @P2, @P3)", baglanti);
            ekle.Parameters.AddWithValue("@P1", MskNumara.Text);
            ekle.Parameters.AddWithValue("@P2", TxtAd.Text);
            ekle.Parameters.AddWithValue("@P3", TxtSoyad.Text);
            ekle.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show("Öğrenci Kaydı Başarıyla Sisteme Eklendi", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Listele();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int secilen = dataGridView1.SelectedCells[0].RowIndex;
            MskNumara.Text = dataGridView1.Rows[secilen].Cells[1].Value.ToString();
            TxtAd.Text = dataGridView1.Rows[secilen].Cells[2].Value.ToString();
            TxtSoyad.Text = dataGridView1.Rows[secilen].Cells[3].Value.ToString();
            TxtSinav1.Text = dataGridView1.Rows[secilen].Cells[4].Value.ToString();
            TxtSinav2.Text = dataGridView1.Rows[secilen].Cells[5].Value.ToString();
            TxtSinav3.Text = dataGridView1.Rows[secilen].Cells[6].Value.ToString();
            LblOrtalama.Text = dataGridView1.Rows[secilen].Cells[7].Value.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            double ortalama, s1, s2, s3;
            string durum;
            s1 = Convert.ToDouble(TxtSinav1.Text);
            s2 = Convert.ToDouble(TxtSinav2.Text);
            s3 = Convert.ToDouble(TxtSinav3.Text);

            ortalama = (s1 + s2 + s3) / 3.0;
            LblOrtalama.Text = ortalama.ToString("0.00");

            if(ortalama >= 50)
            {
                durum = "Geçti";
            }
            else
            {
                durum = "Kaldı";
            }

            baglanti.Open();
            SqlCommand ortEkle = new SqlCommand("UPDATE TBLDERS SET OGRS1=@P1, OGRS2=@P2, OGRS3=@P3, ORTALAMA=@P4, DURUM=@P5 WHERE OGRNUMARA=@P6", baglanti);
            ortEkle.Parameters.AddWithValue("@P1", TxtSinav1.Text);
            ortEkle.Parameters.AddWithValue("@P2", TxtSinav2.Text);
            ortEkle.Parameters.AddWithValue("@P3", TxtSinav3.Text);
            ortEkle.Parameters.AddWithValue("@P4", decimal.Parse(LblOrtalama.Text));
            ortEkle.Parameters.AddWithValue("@P5", durum);
            ortEkle.Parameters.AddWithValue("@P6", MskNumara.Text);
            ortEkle.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show("Öğrencinin Ortalama Kaydı Başarıyla Güncellendi", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Listele();
           
        }
    }
}
