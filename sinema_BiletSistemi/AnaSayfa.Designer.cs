namespace sinema_BiletSistemi
{
    partial class AnaSayfa
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.cbx_secim = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rb_ogrenci = new System.Windows.Forms.RadioButton();
            this.rb_yetiskin = new System.Windows.Forms.RadioButton();
            this.lbx_vizyon = new System.Windows.Forms.ListBox();
            this.label2 = new System.Windows.Forms.Label();
            this.tbx_isim = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.rb_seans1 = new System.Windows.Forms.RadioButton();
            this.rb_seans2 = new System.Windows.Forms.RadioButton();
            this.rb_seans3 = new System.Windows.Forms.RadioButton();
            this.label5 = new System.Windows.Forms.Label();
            this.btn_ileri = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // cbx_secim
            // 
            this.cbx_secim.FormattingEnabled = true;
            this.cbx_secim.Location = new System.Drawing.Point(251, 40);
            this.cbx_secim.Name = "cbx_secim";
            this.cbx_secim.Size = new System.Drawing.Size(230, 21);
            this.cbx_secim.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(52, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(134, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "Vizyondaki Filmler";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.rb_yetiskin);
            this.groupBox1.Controls.Add(this.rb_ogrenci);
            this.groupBox1.Location = new System.Drawing.Point(269, 174);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(209, 46);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Ücret Tarifesini Seçin";
            // 
            // rb_ogrenci
            // 
            this.rb_ogrenci.AutoSize = true;
            this.rb_ogrenci.Location = new System.Drawing.Point(17, 19);
            this.rb_ogrenci.Name = "rb_ogrenci";
            this.rb_ogrenci.Size = new System.Drawing.Size(62, 17);
            this.rb_ogrenci.TabIndex = 0;
            this.rb_ogrenci.TabStop = true;
            this.rb_ogrenci.Text = "Ögrenci";
            this.rb_ogrenci.UseVisualStyleBackColor = true;
            // 
            // rb_yetiskin
            // 
            this.rb_yetiskin.AutoSize = true;
            this.rb_yetiskin.Location = new System.Drawing.Point(119, 19);
            this.rb_yetiskin.Name = "rb_yetiskin";
            this.rb_yetiskin.Size = new System.Drawing.Size(62, 17);
            this.rb_yetiskin.TabIndex = 1;
            this.rb_yetiskin.TabStop = true;
            this.rb_yetiskin.Text = "Yetişkin";
            this.rb_yetiskin.UseVisualStyleBackColor = true;
            // 
            // lbx_vizyon
            // 
            this.lbx_vizyon.FormattingEnabled = true;
            this.lbx_vizyon.Location = new System.Drawing.Point(33, 41);
            this.lbx_vizyon.Name = "lbx_vizyon";
            this.lbx_vizyon.Size = new System.Drawing.Size(197, 264);
            this.lbx_vizyon.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(342, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(75, 15);
            this.label2.TabIndex = 4;
            this.label2.Text = "Film Seçin";
            // 
            // tbx_isim
            // 
            this.tbx_isim.Location = new System.Drawing.Point(303, 226);
            this.tbx_isim.Name = "tbx_isim";
            this.tbx_isim.Size = new System.Drawing.Size(178, 20);
            this.tbx_isim.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(238, 229);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(59, 13);
            this.label3.TabIndex = 6;
            this.label3.Text = "Ad Soyad :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(342, 78);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(69, 16);
            this.label4.TabIndex = 8;
            this.label4.Text = "Seanslar";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.rb_seans3);
            this.groupBox2.Controls.Add(this.rb_seans2);
            this.groupBox2.Controls.Add(this.rb_seans1);
            this.groupBox2.Location = new System.Drawing.Point(269, 97);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(200, 55);
            this.groupBox2.TabIndex = 9;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Seans Seç";
            // 
            // rb_seans1
            // 
            this.rb_seans1.AutoSize = true;
            this.rb_seans1.Location = new System.Drawing.Point(7, 20);
            this.rb_seans1.Name = "rb_seans1";
            this.rb_seans1.Size = new System.Drawing.Size(52, 17);
            this.rb_seans1.TabIndex = 0;
            this.rb_seans1.TabStop = true;
            this.rb_seans1.Text = "10:00";
            this.rb_seans1.UseVisualStyleBackColor = true;
            // 
            // rb_seans2
            // 
            this.rb_seans2.AutoSize = true;
            this.rb_seans2.Location = new System.Drawing.Point(65, 20);
            this.rb_seans2.Name = "rb_seans2";
            this.rb_seans2.Size = new System.Drawing.Size(52, 17);
            this.rb_seans2.TabIndex = 1;
            this.rb_seans2.TabStop = true;
            this.rb_seans2.Text = "13:00";
            this.rb_seans2.UseVisualStyleBackColor = true;
            // 
            // rb_seans3
            // 
            this.rb_seans3.AutoSize = true;
            this.rb_seans3.Location = new System.Drawing.Point(129, 20);
            this.rb_seans3.Name = "rb_seans3";
            this.rb_seans3.Size = new System.Drawing.Size(52, 17);
            this.rb_seans3.TabIndex = 2;
            this.rb_seans3.TabStop = true;
            this.rb_seans3.Text = "16:00";
            this.rb_seans3.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.Location = new System.Drawing.Point(352, 155);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(48, 16);
            this.label5.TabIndex = 10;
            this.label5.Text = "Tarife";
            // 
            // btn_ileri
            // 
            this.btn_ileri.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_ileri.Location = new System.Drawing.Point(315, 265);
            this.btn_ileri.Name = "btn_ileri";
            this.btn_ileri.Size = new System.Drawing.Size(102, 40);
            this.btn_ileri.TabIndex = 11;
            this.btn_ileri.Text = "İleri";
            this.btn_ileri.UseVisualStyleBackColor = true;
            this.btn_ileri.Click += new System.EventHandler(this.btn_ileri_Click);
            // 
            // AnaSayfa
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(519, 355);
            this.Controls.Add(this.btn_ileri);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.tbx_isim);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lbx_vizyon);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cbx_secim);
            this.Name = "AnaSayfa";
            this.Text = "Ana Sayfa";
            this.Load += new System.EventHandler(this.AnaSayfa_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cbx_secim;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton rb_yetiskin;
        private System.Windows.Forms.RadioButton rb_ogrenci;
        private System.Windows.Forms.ListBox lbx_vizyon;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbx_isim;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton rb_seans3;
        private System.Windows.Forms.RadioButton rb_seans2;
        private System.Windows.Forms.RadioButton rb_seans1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btn_ileri;
    }
}

