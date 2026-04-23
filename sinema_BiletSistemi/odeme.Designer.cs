namespace sinema_BiletSistemi
{
    partial class odeme
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.tbx_Adsoyad = new System.Windows.Forms.TextBox();
            this.mstx_kartno = new System.Windows.Forms.MaskedTextBox();
            this.mstx_cvv = new System.Windows.Forms.MaskedTextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.lst_fis = new System.Windows.Forms.ListBox();
            this.lbl_durum = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(55, 57);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Ad Soyad";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(35, 85);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(73, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Kart Numarası";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(80, 114);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(28, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "CVV";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(111, 29);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(120, 16);
            this.label4.TabIndex = 3;
            this.label4.Text = "Ödeme İşlemleri";
            // 
            // tbx_Adsoyad
            // 
            this.tbx_Adsoyad.Location = new System.Drawing.Point(114, 57);
            this.tbx_Adsoyad.Name = "tbx_Adsoyad";
            this.tbx_Adsoyad.Size = new System.Drawing.Size(152, 20);
            this.tbx_Adsoyad.TabIndex = 4;
            // 
            // mstx_kartno
            // 
            this.mstx_kartno.Location = new System.Drawing.Point(115, 83);
            this.mstx_kartno.Mask = "0 0 0 0  0 0 0 0  0 0 0 0  0 0 0 0";
            this.mstx_kartno.Name = "mstx_kartno";
            this.mstx_kartno.Size = new System.Drawing.Size(166, 20);
            this.mstx_kartno.TabIndex = 5;
            // 
            // mstx_cvv
            // 
            this.mstx_cvv.Location = new System.Drawing.Point(115, 109);
            this.mstx_cvv.Mask = "0 0 0";
            this.mstx_cvv.Name = "mstx_cvv";
            this.mstx_cvv.Size = new System.Drawing.Size(100, 20);
            this.mstx_cvv.TabIndex = 6;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.YellowGreen;
            this.button1.Location = new System.Drawing.Point(115, 151);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(135, 31);
            this.button1.TabIndex = 7;
            this.button1.Text = "Öde Ve Fiş Yazdır";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.IndianRed;
            this.button2.Location = new System.Drawing.Point(38, 151);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(59, 61);
            this.button2.TabIndex = 8;
            this.button2.Text = "Tüm İşlemleri İptal Et";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // lst_fis
            // 
            this.lst_fis.FormattingEnabled = true;
            this.lst_fis.Location = new System.Drawing.Point(339, 29);
            this.lst_fis.Name = "lst_fis";
            this.lst_fis.Size = new System.Drawing.Size(384, 394);
            this.lst_fis.TabIndex = 9;
            // 
            // lbl_durum
            // 
            this.lbl_durum.AutoSize = true;
            this.lbl_durum.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_durum.Location = new System.Drawing.Point(103, 196);
            this.lbl_durum.Name = "lbl_durum";
            this.lbl_durum.Size = new System.Drawing.Size(50, 16);
            this.lbl_durum.TabIndex = 10;
            this.lbl_durum.Text = "label5";
            // 
            // timer1
            // 
            this.timer1.Interval = 2000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // odeme
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(741, 450);
            this.Controls.Add(this.lbl_durum);
            this.Controls.Add(this.lst_fis);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.mstx_cvv);
            this.Controls.Add(this.mstx_kartno);
            this.Controls.Add(this.tbx_Adsoyad);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "odeme";
            this.Text = "Ödeme Ekranı";
            this.Load += new System.EventHandler(this.odeme_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox tbx_Adsoyad;
        private System.Windows.Forms.MaskedTextBox mstx_kartno;
        private System.Windows.Forms.MaskedTextBox mstx_cvv;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.ListBox lst_fis;
        private System.Windows.Forms.Label lbl_durum;
        private System.Windows.Forms.Timer timer1;
    }
}