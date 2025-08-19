using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace FitnesProje
{
    public partial class VerilerForm : Form
    {
        // Veritabanı Bağlantısı
        SqlConnection baglanti = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\alika\OneDrive\Belgeler\SporDb.mdf;Integrated Security=True;Connect Timeout=30");

        public VerilerForm()
        {
            InitializeComponent();
        }

        private void VerilerForm_Load(object sender, EventArgs e) // metod ları tanımladık form yüklendiginde çalışıcak 
        {
            ToplamUyeSayisi();
            SilinenUyeSayisi();
            SonOdemeler();
            SonEklenenUyeler();
            SonSilinenUyeler();
            SonEklenenUyeSayisi();

        }

        // Toplam Üye Sayısını Gösteren Fonksiyon
        private void ToplamUyeSayisi()
        {
            try
            {
                baglanti.Open();
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM UyeTbl", baglanti);  // Bütün üyeleri sayıyoruz
                int sayi = (int)cmd.ExecuteScalar();
                lblToplamUye.Text = "Toplam Üye Sayısı: " + sayi.ToString();
                baglanti.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        // Silinen Üye Sayısını Gösteren Fonksiyon
        private void SilinenUyeSayisi()
        {
            try
            {
                baglanti.Open();
                // Ödeme yapmayanlar silinen olarak kabul ediliyor
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM UyeTbl WHERE UOdeme IS NULL OR UOdeme = 0", baglanti);
                int sayi = (int)cmd.ExecuteScalar();
                lblSilinenUye.Text = "Silinen Üye Sayısı: " + sayi.ToString();
                baglanti.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void SonEklenenUyeSayisi()
        {
            try
            {
                baglanti.Open();
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM (SELECT TOP 5 UId FROM UyeTbl ORDER BY UId DESC) AS SonUyeler", baglanti);
                int sayi = (int)cmd.ExecuteScalar();
                lblSonEklenenUye.Text = "Son Eklenen Üye Sayısı: " + sayi.ToString();
                baglanti.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }


        // Son Ödemeler
        private void SonOdemeler()
        {
            try
            {
                baglanti.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT TOP 5 OId, OUye, OMiktar, OAy FROM OdemeTbl ORDER BY OAy DESC", baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvOdemeler.DataSource = dt;  // DataGridView'e veriyi atıyoruz
                baglanti.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        // Son Eklenen Üyeler
        private void SonEklenenUyeler()
        {
            try
            {
                baglanti.Open();
                // Ödeme yapmış ve en son eklenen üyeleri getiriyoruz
                SqlDataAdapter da = new SqlDataAdapter("SELECT TOP 5 UId, UAdSoyad, UTelefon, UYas FROM UyeTbl WHERE UOdeme IS NOT NULL ORDER BY UZamanlama DESC", baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvEklenen.DataSource = dt;  // DataGridView'e veriyi atıyoruz
                baglanti.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        // Son Silinen Üyeler
        private void SonSilinenUyeler()
        {
            try
            {
                baglanti.Open();
                // Silinen üyeler için uygun kriter
                SqlDataAdapter da = new SqlDataAdapter("SELECT TOP 5 UId, UAdSoyad, UTelefon, UYas FROM UyeTbl WHERE UOdeme IS NULL OR UOdeme = 0 ORDER BY UZamanlama DESC", baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvSilinen.DataSource = dt;  // DataGridView'e veriyi atıyoruz
                baglanti.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            AnaSayfa anaSayfa = new AnaSayfa();
            anaSayfa.Show();
            this.Hide();
        }
    }
}
