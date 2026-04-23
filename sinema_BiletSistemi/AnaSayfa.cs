using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace sinema_BiletSistemi
{
    public partial class AnaSayfa : Form
    {
        public AnaSayfa()
        {
            InitializeComponent();
        }
        string biletBilgileri = "";
        private void AnaSayfa_Load(object sender, EventArgs e)
        {
            string[] vizyondakiFilmler = {
            "Interstellar", "The Matrix", "Oppenheimer", "Dune: Çöl Gezegeni Bölüm İki",
            "The Dark Knight", "Avatar: Suyun Yolu", "Yüzüklerin Efendisi: Kralın Dönüşü", "Örümcek-Adam"
            };
             
            lbx_vizyon.Items.AddRange(vizyondakiFilmler);
            cbx_secim.Items.AddRange(vizyondakiFilmler);
        }
        
        private void btn_ileri_Click(object sender, EventArgs e)
        {  
            biletBilgileri = "";
            if (string.IsNullOrWhiteSpace(tbx_isim.Text))
            {
                MessageBox.Show("Lütfen adınızı giriniz.");
                return;
            }
            biletBilgileri +=tbx_isim.Text + " ";
            if (cbx_secim.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen bir film seçiniz.");
                return;
            }
            biletBilgileri += "Seçilen Film: " + cbx_secim.SelectedItem.ToString() + " ";
            if (rb_ogrenci.Checked)
            {
                SiparisManager.BiletTuru = "Öğrenci";
                SiparisManager.BiletFiyati = 100;
            }
            else if (rb_yetiskin.Checked)
            {
                SiparisManager.BiletTuru = "Yetişkin";
                SiparisManager.BiletFiyati = 150;
            }
            else
            {
                MessageBox.Show("Lütfen bilet türünü seçiniz.");
                return;
            }
            SiparisManager.MusteriAdSoyad = tbx_isim.Text;
            SiparisManager.FilmAdi = cbx_secim.SelectedItem.ToString();
            if (rb_seans1.Checked)
            {
                SiparisManager.Seans = " 10:00";
            }
            else if (rb_seans2.Checked)
            {
                SiparisManager.Seans = " 13:00";
            }
            else if (rb_seans3.Checked)
            {
                SiparisManager.Seans = " 16:00";
            }
            else
            {
                MessageBox.Show("Lütfen seans saatini seçiniz.");
                return;
            }
            koltukSecim koltukFormu = new koltukSecim();
            koltukFormu.Show();
            this.Hide(); 

        }

      
    }
}
