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
    public partial class Odeme: Form
    {
        public Odeme()
        {
            InitializeComponent();
        }
        // SQL veritabanı bağlantısını tanımlar (LocalDB kullanılarak)
        SqlConnection baglanti = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\alika\OneDrive\Belgeler\SporDb.mdf;Integrated Security=True;Connect Timeout=30");
        private void FillName() // Üye ad-soyadlarını ComboBox'a doldurmaya yarar bu kod blogu
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("select UAdSoyad from UyeTbl",baglanti); // Üye adlarını alır tablodan
            SqlDataReader rdr; 
            rdr = komut.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Columns.Add("UAdSoyad", typeof(string));
            dt.Load(rdr); // Reader'dan gelen veriler tabloya yükler
            AdSoyadCB.ValueMember = "UAdSoyad"; // ComboBox da kayıtlı kişileri gösterir
            AdSoyadCB.DataSource = dt;  // ComboBox'a veri kaynağı atanır

            baglanti.Close();
        }

        private void Adfilitrele()
        {
            baglanti.Open();
            string query = "select *from OdemeTbl where OUye='"+AraTb.Text+"'";
            SqlDataAdapter sda = new SqlDataAdapter(query, baglanti); // Verileri çeker data adapterdan 
            SqlCommandBuilder builder = new SqlCommandBuilder();
            var ds = new DataSet();  // Veri kümesi oluşturur
            sda.Fill(ds); // oluşturdugumuz veri kümesini doldurur
            OdemeDGV.DataSource = ds.Tables[0]; // oluşan kümeyi data gredview aktarır
            baglanti.Close();
        }

        private void uyeler()
        {
            baglanti.Open();
            string query = "select *from OdemeTbl";
            SqlDataAdapter sda = new SqlDataAdapter(query, baglanti); // Verileri çeker data adapterdan 
            SqlCommandBuilder builder = new SqlCommandBuilder();
            var ds = new DataSet();  // Veri kümesi oluşturur
            sda.Fill(ds); // oluşturdugumuz veri kümesini doldurur
            OdemeDGV.DataSource = ds.Tables[0]; // oluşan kümeyi data gredview aktarır
            baglanti.Close();
        }
        private void button2_Click(object sender, EventArgs e)  // Temizle butonu: AdSoyad ve Tutar alanlarını temizler
        {
            AdSoyadCB.Text = "";
            OdemeTb.Text = "";
        }

        private void button1_Click(object sender, EventArgs e)  // Ana Sayfa butonu: Ana sayfaya yönlendirir
        {
            AnaSayfa anaSayfa = new AnaSayfa();
            anaSayfa.Show();
            this.Hide();
        }

        private void Odeme_Load(object sender, EventArgs e)  // Form yüklendiğinde tabloyu doldurur
        {
            FillName(); // Üyeleri yükler veri tabanında ki
            uyeler(); // ödeme listesini yükler
        }
        // Ödeme yap butonu yeni ödeme kayıt ekler ve tekrara ödeme yapılmaması için uyarır bu button 
        private void button3_Click(object sender, EventArgs e)
        {
            if (AdSoyadCB.Text == "" || OdemeTb.Text == "")
            {
                MessageBox.Show("Eksik Bilgi"); // Boş alan kontrolü yapar 
            }
            else
            {
                string odemeperiyot = Periyot.Value.Month.ToString() + Periyot.Value.Year.ToString();  // Ödeme periyodunu ay yıl olarak oluşturur
                baglanti.Open();
                // Aynı kişi aynı ayda ödeme yapmış mı kontrol eder
                SqlDataAdapter sda = new SqlDataAdapter("select count(*)from OdemeTbl where OUye='"+AdSoyadCB.SelectedValue.ToString()+"'and OAy='"+odemeperiyot+"'",baglanti);
                DataTable dt = new DataTable();
                sda.Fill(dt); 
                if (dt.Rows[0][0].ToString() == "1")
                {
                    MessageBox.Show("Zaten Ödeme Yapıldı"); // Aynı ay içinde tekrar ödeme yapılmasını engeller

                }
                else
                {
                    // Yeni ödeme kayıt aldıgımız kişiyi gösterir
                    string query = "Insert into OdemeTbl values ('" + odemeperiyot + "','" + AdSoyadCB.SelectedValue.ToString() + "'," + OdemeTb.Text + ")";
                    SqlCommand komut = new SqlCommand(query, baglanti); // açtıgımız baglantı nesnesi ile sql sorgu gönderir
                    komut.ExecuteNonQuery();
                    MessageBox.Show("Tutar Başarıyla Ödendi");

                }
                baglanti.Close();
                uyeler();  // Listeyi ekledikden sonra güncelemeyi saglar

            }
        }

        private void label3_Click(object sender, EventArgs e)
        {
            Application.Exit();  // x dügmesini basıldıgında uygulamayı kapatır

        }

        private void button4_Click(object sender, EventArgs e)
        {
            Adfilitrele();
            AraTb.Text = ""; // arama kutusunu temizler 
        }

        private void button5_Click(object sender, EventArgs e)
        {
            uyeler();
        }
    }
}
