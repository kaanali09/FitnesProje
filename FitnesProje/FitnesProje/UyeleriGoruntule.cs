using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using static Guna.UI2.Native.WinApi;

namespace FitnesProje
{
    public partial class UyeleriGoruntule: Form
    {
        public UyeleriGoruntule()
        {
            InitializeComponent(); // form bileşenlerini başlatır
        }
        SqlConnection baglanti = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\alika\OneDrive\Belgeler\SporDb.mdf;Integrated Security=True;Connect Timeout=30");
        private void uyeler() // // Tüm üyeleri veritabanından çekip DataGridViewe yazdıran metotdur kod blogu
        {
            baglanti.Open(); // veri tabanı baglantısı açılır 
            string query = "select *from UyeTbl"; // üyeler tablosundsan tüm verileri secer
            SqlDataAdapter sda = new SqlDataAdapter(query,baglanti); // tüm verileri çekicegimiz adapter oluşturur
            SqlCommandBuilder builder = new SqlCommandBuilder();
            var ds = new DataSet(); // ds nesnesi oluşturur 
            sda.Fill(ds); // ds nesnesine verileri doldurur
            UyeDGV.DataSource = ds.Tables[0]; // data gredwieve veriler atanır 
            baglanti.Close(); // baglantı kapanır 
        }
        private void label3_Click(object sender, EventArgs e) 
        {
            Application.Exit();
        }

        private void UyeleriGoruntule_Load(object sender, EventArgs e) 
            // form yüklendiginde uyeler(); metoduyla üyeleri çagırır ve listeler
        {
            uyeler();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            AnaSayfa anaSayfa = new AnaSayfa(); // ana sayfaya yönlendirir
            anaSayfa.Show();
            this.Hide();
        }

        private void Adfilitrele()
        {
            baglanti.Open();
            string query = "select *from UyeTbl where UAdSoyad='" + AraUyeTb.Text + "'";
            SqlDataAdapter sda = new SqlDataAdapter(query, baglanti); // Verileri çeker data adapterdan 
            SqlCommandBuilder builder = new SqlCommandBuilder();
            var ds = new DataSet();  // Veri kümesi oluşturur
            sda.Fill(ds); // oluşturdugumuz veri kümesini doldurur
            UyeDGV.DataSource = ds.Tables[0]; // oluşan kümeyi data gredview aktarır
            baglanti.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Adfilitrele(); // ad filitrele mettodunu çagırır
            AraUyeTb.Text = ""; // arama kutusunu temizler
        }

        private void button2_Click(object sender, EventArgs e)
        {
            uyeler(); // uyeler mettodunu çagırır
        }
    }
}
