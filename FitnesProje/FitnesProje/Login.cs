using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FitnesProje
{
    public partial class Login: Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e) 
        {
            KulanıcıTb.Text = "";
            SifreTb.Text = "";
        }

        private void button1_Click(object sender, EventArgs e) // giriş butonu için kod blogu oluşturdugmuz şifre ve kulanıcı adı ile giriş yapmnak için
        {
            if (KulanıcıTb.Text == "" || SifreTb.Text == "") // eger kulanıcı adı yada şifre bosa hata veriri ve ekrana hata mesajı yazdırır
            {
                MessageBox.Show("Eksik Bilgi");
            }
            else if (KulanıcıTb.Text == "Admin" &&SifreTb.Text == "1234")// bu biizm oluşturdugmuz kuklanıcı adı bölümü ve bu dogru ise ana sayfaya yönlendirir
            {
                AnaSayfa anaSayfa = new AnaSayfa();
                anaSayfa.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Hatalı Kulanıcı yada Sifre"); // eger kulanıcı adını veya şifreyi yanlış girerse hata mesajı verir
            }
        }
    }
}
