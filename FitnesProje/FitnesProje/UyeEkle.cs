using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace FitnesProje
{
    public partial class UyeEkle: Form
    {
        public UyeEkle()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\alika\OneDrive\Belgeler\SporDb.mdf;Integrated Security=True;Connect Timeout=30");

        private void UyeEkle_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Gerekli alanlar dolu mu boşmu kontrol etmek için 
            if (string.IsNullOrWhiteSpace(AdSoyadTb.Text) ||
                string.IsNullOrWhiteSpace(TelefonTb.Text) ||
                string.IsNullOrWhiteSpace(OdemeTb.Text) ||
                string.IsNullOrWhiteSpace(YasTb.Text) ||
                CinsiyetCb.SelectedItem == null ||
                ZamanlamaCb.SelectedItem == null)
            {
                MessageBox.Show("Eksik Bilgi"); // eksik bilgi varsa uyarır
            }
            else
            {
                try
                {
                    baglanti.Open();

                    string query = "INSERT INTO UyeTbl (UAdSoyad, UTelefon, UCinsiyet, UYas, UOdeme, UZamanlama) " +
                                   "VALUES (@AdSoyad, @Telefon, @Cinsiyet, @Yas, @Odeme, @Zamanlama)";

                    SqlCommand komut = new SqlCommand(query, baglanti);

                    komut.Parameters.AddWithValue("@AdSoyad", AdSoyadTb.Text);
                    komut.Parameters.AddWithValue("@Telefon", TelefonTb.Text);
                    komut.Parameters.AddWithValue("@Cinsiyet", CinsiyetCb.SelectedItem.ToString());
                    komut.Parameters.AddWithValue("@Yas", int.Parse(YasTb.Text));       // yaş integer ise
                    komut.Parameters.AddWithValue("@Odeme", decimal.Parse(OdemeTb.Text)); // ödeme decimal ise
                    komut.Parameters.AddWithValue("@Zamanlama", ZamanlamaCb.SelectedItem.ToString());

                    komut.ExecuteNonQuery();

                    MessageBox.Show("Üye Başarıyla Eklendi");

                    // Form alanlarını temizle
                    AdSoyadTb.Text = "";
                    TelefonTb.Text = "";
                    OdemeTb.Text = "";
                    YasTb.Text = "";
                    CinsiyetCb.SelectedIndex = -1;
                    ZamanlamaCb.SelectedIndex = -1;
                }
                catch (Exception Ex)
                {
                    MessageBox.Show("Hata: " + Ex.Message);
                }
                finally
                {
                    if (baglanti.State == ConnectionState.Open)
                        baglanti.Close();
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
            // temizle butonudur butona tıklandıgında form temizlenir
        {
            AdSoyadTb.Text = "";
            TelefonTb.Text = "";
            OdemeTb.Text = "";
            YasTb.Text = "";
            CinsiyetCb.Text = "";
            ZamanlamaCb.Text = "";
        }

        private void label3_Click(object sender, EventArgs e) // x e basıldıgında form sona erer
        {
            Application.Exit();
        }

        private void button4_Click(object sender, EventArgs e) // ana sayfa butonudur basıldıgındsa ana sayfaya yönlendirir
        {
            AnaSayfa anaSayfa = new AnaSayfa();
            anaSayfa.Show();
            this.Hide();
        }
    }
}
