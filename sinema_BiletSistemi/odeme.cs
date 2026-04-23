using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using System.Windows.Forms;

namespace sinema_BiletSistemi
{
    public partial class odeme : Form
    {
        public odeme()
        {
            InitializeComponent();
        }

        private void odeme_Load(object sender, EventArgs e)
        {
           
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbx_Adsoyad.Text))
            {
                MessageBox.Show("Lütfen Ad Soyad Giriniz.");
                return;
            }
            if (mstx_kartno.MaskFull == false)
            {
                MessageBox.Show("Kart Numarasını Eksiksiz Girin");
                return;
            }
            if (mstx_cvv.MaskFull == false)
            {
                MessageBox.Show("CVV Numarasını Eksiksiz Girin");
                return;
            }
            lbl_durum.Text = "Ödeme Onayı Bekleniyor...";
            lbl_durum.ForeColor = Color.Orange;
            timer1.Start();

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Stop(); 
            lbl_durum.Text = "Ödeme Başarıyla Alındı!";
            lbl_durum.ForeColor = Color.Green;

            
            lst_fis.Items.Clear();
            lst_fis.Items.Add("******* SİNEMA BİLETİ *******");
            lst_fis.Items.Add("Tarih: " + DateTime.Now.ToShortDateString());
            lst_fis.Items.Add("Müşteri: " + tbx_Adsoyad.Text);

            
            lst_fis.Items.Add("Film: " + SiparisManager.FilmAdi);
            lst_fis.Items.Add("Seans: " + SiparisManager.Seans);
            lst_fis.Items.Add("Bilet Türü: " + SiparisManager.BiletTuru);

            
            string koltuklar = string.Join(", ", SiparisManager.SecilenKoltuklar);
            lst_fis.Items.Add("Koltuklar: " + koltuklar);

            lst_fis.Items.Add("-----------------------------");
            lst_fis.Items.Add("TOPLAM TUTAR: " + SiparisManager.GenelToplam + " TL");
            lst_fis.Items.Add("*****************************");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Restart(); 
        }
    }
}
