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
    public partial class AnaSayfa: Form
    {
        public AnaSayfa() // ana sayfa formudur kod blogunda güncele sil ve ödeme , üye ekle nesleri oluşturu ve basıldııgndsa o sayfalara gitmeye yarar 
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            GuncelleSil guncelle = new GuncelleSil();
            guncelle.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            Odeme odeme = new Odeme();
            odeme.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            UyeEkle uyeekle = new UyeEkle();
            uyeekle.Show();
            this.Hide();
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            UyeleriGoruntule uyeleriGoruntule = new UyeleriGoruntule();
            uyeleriGoruntule.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            VerilerForm verilerForm = new VerilerForm();
            verilerForm.Show();
            this.Hide();
        }
    }
}
