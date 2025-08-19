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

namespace FitnesProje
{
    public partial class GuncelleSil: Form
    {
        public GuncelleSil()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\alika\OneDrive\Belgeler\SporDb.mdf;Integrated Security=True;Connect Timeout=30");
        private void uyeler() // Veritabanındaki tüm üyeleri DataGridView'e yükleyen metotdur aşagıdaki kod blogu
        {
            baglanti.Open(); // veri tabanı baglantısı açmak için 
            string query = "select *from UyeTbl"; // Üyeleri seçen sorgudur
            SqlDataAdapter sda = new SqlDataAdapter(query, baglanti);
            SqlCommandBuilder builder = new SqlCommandBuilder();
            var ds = new DataSet(); 
            sda.Fill(ds); // Veriler dataset'e doldurur 
            UyeDGV.DataSource = ds.Tables[0]; // DataGridView'e veri atanır tablodaki kişileri 

            baglanti.Close();
        }

        private void GuncelleSil_Load(object sender, EventArgs e)
        {
            uyeler(); // Form yüklendiğinde çalışır ve üyeleri getirir uye tablosundan 
        }
        int key = 0; // secilen üyenin ıdsini tutmaya yarar 

        private void UyeDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (UyeDGV.CurrentRow != null && UyeDGV.CurrentRow.Index >= 0) // Geçerli satır seçili mi seciliyse form alanını doldurur
            {
                var selectedRow = UyeDGV.CurrentRow;

                // Eğer hücre değeri null değilse al, değilse varsayılan bir değer ata
                key = selectedRow.Cells[0].Value != null ? Convert.ToInt32(selectedRow.Cells[0].Value.ToString()) : 0;
                AdSoyadTb.Text = selectedRow.Cells[1].Value?.ToString();
                TelefonTb.Text = selectedRow.Cells[2].Value?.ToString();
                CinsiyetCb.Text = selectedRow.Cells[3].Value?.ToString();
                YasTb.Text = selectedRow.Cells[4].Value?.ToString();
                OdemeTb.Text = selectedRow.Cells[5].Value?.ToString();
                ZamanlamaCb.Text = selectedRow.Cells[6].Value?.ToString();
            }
        }

        private void button2_Click(object sender, EventArgs e) // temizleme butonu doldurulan degerler silinir kod blogunda 
        {
            AdSoyadTb.Text = "";
            TelefonTb.Text = "";
            CinsiyetCb.Text = "";
            YasTb.Text = "";
            OdemeTb.Text = "";
            ZamanlamaCb.Text = "";
        }

        private void button4_Click(object sender, EventArgs e) // ana sayfaya gitmeye yarar kod blogu
        {
            AnaSayfa anaSayfa = new AnaSayfa();
            anaSayfa.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e) // sil butnonu kodudur secili üyeleri siler
        {
            if (key == 0)
            {
                MessageBox.Show("Silinecek Üyeyi Seçiniz");
            }
            else
            {
                try
                {
                    baglanti.Open();
                    string query = "delete from UyeTbl where UId=" + key + ";";
                    SqlCommand komut = new SqlCommand(query, baglanti);
                    komut.ExecuteNonQuery();
                    MessageBox.Show("Üye Başarıyla Silindi");
                    baglanti.Close();
                    uyeler(); // sildikden sonra yeni üye listesini getirir
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e) // güncelle butonu kodudur secili üyeyi günceler
        {
            if (key == 0||AdSoyadTb.Text==""||TelefonTb.Text==""||CinsiyetCb.Text==""||YasTb.Text==""||OdemeTb.Text==""||ZamanlamaCb.Text=="")
            {
                MessageBox.Show("Eksik Bilgi"); // eger eksik bilgi varsa ekrana eksik bilgi yazdırır ve güncelmez
            }
            else
            {
                try
                {
                    baglanti.Open();
                    string query = "update UyeTbl set UAdSoyad='"+AdSoyadTb.Text+"',UTelefon='"+TelefonTb.Text+"',UCinsiyet='"+CinsiyetCb.Text+"',UYas='"+YasTb.Text+"',UOdeme='"+OdemeTb.Text+"',UZamanlama='"+ZamanlamaCb.Text+"' where UId="+key+";";
                    SqlCommand komut = new SqlCommand(query, baglanti);
                    komut.ExecuteNonQuery();
                    MessageBox.Show("Üye Başarıyla Güncellendi");
                    baglanti.Close();
                    uyeler();
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {
            Application.Exit(); // kapat butnonudur x basıldıgında uygulama kapanır 
        }
    }
}
