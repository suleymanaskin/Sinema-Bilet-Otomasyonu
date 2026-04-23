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
    public partial class koltukSecim : Form
    {
        public koltukSecim()
        {
            InitializeComponent();
        }

        private void koltukSecim_Load(object sender, EventArgs e)
        {
            int koltukNo = 1;
            int baslangicX = 150; 
            int baslangicY = 120; 

            for (int satir = 0; satir < 6; satir++)
            {
                
                for (int sutun = 0; sutun < 8; sutun++)
                {
                    Button btnKoltuk = new Button();
                    btnKoltuk.Width = 45;
                    btnKoltuk.Height = 45;
                    btnKoltuk.Text = koltukNo.ToString();

                    btnKoltuk.Left = baslangicX + (sutun * 50);
                    btnKoltuk.Top = baslangicY + (satir * 50);  

                    btnKoltuk.BackColor = Color.LightGreen; 
                    btnKoltuk.Cursor = Cursors.Hand;


                    btnKoltuk.Click += Koltuk_Tikladi_Click; ;

                    
                    this.Controls.Add(btnKoltuk);

                    koltukNo++;
                }
            }
        }

        private void Koltuk_Tikladi_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            
            if (btn.BackColor == Color.LightGreen)
            {
                btn.BackColor = Color.Red;
                SiparisManager.SecilenKoltuklar.Add(btn.Text);
            }
            
            else if (btn.BackColor == Color.Red)
            {
                btn.BackColor = Color.LightGreen;
                SiparisManager.SecilenKoltuklar.Remove(btn.Text);
            }
        }

        private void btn_geridon_Click(object sender, EventArgs e)
        {
            AnaSayfa anasayfadon = new AnaSayfa();
            anasayfadon.Show();
            this.Hide(); 
        }

        private void btn_odemegec_Click(object sender, EventArgs e)
        {
            if (SiparisManager.SecilenKoltuklar.Count == 0)
            {
                MessageBox.Show("Lütfen en az bir koltuk seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            
            SiparisManager.GenelToplam = SiparisManager.SecilenKoltuklar.Count * SiparisManager.BiletFiyati;

            odeme ode = new odeme();
            ode.Show();
            this.Hide();
        }
    }
}
