namespace WindowsFormsApp2
{
    partial class fBaslangic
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
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.bCikis = new System.Windows.Forms.Button();
            this.bKullaniciDegistir = new System.Windows.Forms.Button();
            this.bYedekleme = new System.Windows.Forms.Button();
            this.bFiyatGuncelle = new System.Windows.Forms.Button();
            this.bAyarlar = new System.Windows.Forms.Button();
            this.bUrunGiris = new System.Windows.Forms.Button();
            this.bStok = new System.Windows.Forms.Button();
            this.bGenelRapor = new System.Windows.Forms.Button();
            this.bSatisIslemi = new System.Windows.Forms.Button();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.lKullanici = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.Controls.Add(this.bCikis, 2, 2);
            this.tableLayoutPanel1.Controls.Add(this.bKullaniciDegistir, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.bYedekleme, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.bFiyatGuncelle, 2, 1);
            this.tableLayoutPanel1.Controls.Add(this.bAyarlar, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.bUrunGiris, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.bStok, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.bGenelRapor, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.bSatisIslemi, 0, 0);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(90, 136);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 3;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1132, 515);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // bCikis
            // 
            this.bCikis.BackColor = System.Drawing.Color.Red;
            this.bCikis.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bCikis.FlatAppearance.BorderColor = System.Drawing.Color.Red;
            this.bCikis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bCikis.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.bCikis.ForeColor = System.Drawing.Color.White;
            this.bCikis.Location = new System.Drawing.Point(757, 345);
            this.bCikis.Name = "bCikis";
            this.bCikis.Size = new System.Drawing.Size(372, 167);
            this.bCikis.TabIndex = 8;
            this.bCikis.Text = "Çıkış";
            this.bCikis.UseVisualStyleBackColor = false;
            this.bCikis.Click += new System.EventHandler(this.bCikis_Click);
            // 
            // bKullaniciDegistir
            // 
            this.bKullaniciDegistir.BackColor = System.Drawing.Color.DimGray;
            this.bKullaniciDegistir.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bKullaniciDegistir.FlatAppearance.BorderColor = System.Drawing.Color.DimGray;
            this.bKullaniciDegistir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bKullaniciDegistir.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.bKullaniciDegistir.ForeColor = System.Drawing.Color.White;
            this.bKullaniciDegistir.Location = new System.Drawing.Point(380, 345);
            this.bKullaniciDegistir.Name = "bKullaniciDegistir";
            this.bKullaniciDegistir.Size = new System.Drawing.Size(371, 167);
            this.bKullaniciDegistir.TabIndex = 7;
            this.bKullaniciDegistir.Text = "Kullanıcı Değiştir";
            this.bKullaniciDegistir.UseVisualStyleBackColor = false;
            this.bKullaniciDegistir.Click += new System.EventHandler(this.bKullaniciDegistir_Click);
            // 
            // bYedekleme
            // 
            this.bYedekleme.BackColor = System.Drawing.Color.SlateGray;
            this.bYedekleme.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bYedekleme.FlatAppearance.BorderColor = System.Drawing.Color.SlateGray;
            this.bYedekleme.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bYedekleme.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.bYedekleme.ForeColor = System.Drawing.Color.White;
            this.bYedekleme.Location = new System.Drawing.Point(3, 345);
            this.bYedekleme.Name = "bYedekleme";
            this.bYedekleme.Size = new System.Drawing.Size(371, 167);
            this.bYedekleme.TabIndex = 6;
            this.bYedekleme.Text = "Yedekleme\r\n(BACKUP)";
            this.bYedekleme.UseVisualStyleBackColor = false;
            this.bYedekleme.Click += new System.EventHandler(this.bYedekleme_Click);
            // 
            // bFiyatGuncelle
            // 
            this.bFiyatGuncelle.BackColor = System.Drawing.Color.DarkSlateGray;
            this.bFiyatGuncelle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bFiyatGuncelle.FlatAppearance.BorderColor = System.Drawing.Color.DarkSlateGray;
            this.bFiyatGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bFiyatGuncelle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.bFiyatGuncelle.ForeColor = System.Drawing.Color.White;
            this.bFiyatGuncelle.Location = new System.Drawing.Point(757, 174);
            this.bFiyatGuncelle.Name = "bFiyatGuncelle";
            this.bFiyatGuncelle.Size = new System.Drawing.Size(372, 165);
            this.bFiyatGuncelle.TabIndex = 5;
            this.bFiyatGuncelle.Text = "Fiyat Güncelle";
            this.bFiyatGuncelle.UseVisualStyleBackColor = false;
            this.bFiyatGuncelle.Click += new System.EventHandler(this.bFiyatGuncelle_Click);
            // 
            // bAyarlar
            // 
            this.bAyarlar.BackColor = System.Drawing.Color.Sienna;
            this.bAyarlar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bAyarlar.FlatAppearance.BorderColor = System.Drawing.Color.Sienna;
            this.bAyarlar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bAyarlar.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.bAyarlar.ForeColor = System.Drawing.Color.White;
            this.bAyarlar.Location = new System.Drawing.Point(380, 174);
            this.bAyarlar.Name = "bAyarlar";
            this.bAyarlar.Size = new System.Drawing.Size(371, 165);
            this.bAyarlar.TabIndex = 4;
            this.bAyarlar.Text = "Ayarlar";
            this.bAyarlar.UseVisualStyleBackColor = false;
            this.bAyarlar.Click += new System.EventHandler(this.bAyarlar_Click);
            // 
            // bUrunGiris
            // 
            this.bUrunGiris.BackColor = System.Drawing.Color.DarkGoldenrod;
            this.bUrunGiris.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bUrunGiris.FlatAppearance.BorderColor = System.Drawing.Color.DarkGoldenrod;
            this.bUrunGiris.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bUrunGiris.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.bUrunGiris.ForeColor = System.Drawing.Color.White;
            this.bUrunGiris.Location = new System.Drawing.Point(3, 174);
            this.bUrunGiris.Name = "bUrunGiris";
            this.bUrunGiris.Size = new System.Drawing.Size(371, 165);
            this.bUrunGiris.TabIndex = 3;
            this.bUrunGiris.Text = "Ürün Giriş";
            this.bUrunGiris.UseVisualStyleBackColor = false;
            this.bUrunGiris.Click += new System.EventHandler(this.bUrunGiris_Click);
            // 
            // bStok
            // 
            this.bStok.BackColor = System.Drawing.Color.DarkCyan;
            this.bStok.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bStok.FlatAppearance.BorderColor = System.Drawing.Color.DarkCyan;
            this.bStok.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bStok.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.bStok.ForeColor = System.Drawing.Color.White;
            this.bStok.Location = new System.Drawing.Point(757, 3);
            this.bStok.Name = "bStok";
            this.bStok.Size = new System.Drawing.Size(372, 165);
            this.bStok.TabIndex = 2;
            this.bStok.Text = "Stok Takibi";
            this.bStok.UseVisualStyleBackColor = false;
            this.bStok.Click += new System.EventHandler(this.bStok_Click);
            // 
            // bGenelRapor
            // 
            this.bGenelRapor.BackColor = System.Drawing.Color.ForestGreen;
            this.bGenelRapor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bGenelRapor.FlatAppearance.BorderColor = System.Drawing.Color.ForestGreen;
            this.bGenelRapor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bGenelRapor.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.bGenelRapor.ForeColor = System.Drawing.Color.White;
            this.bGenelRapor.Location = new System.Drawing.Point(380, 3);
            this.bGenelRapor.Name = "bGenelRapor";
            this.bGenelRapor.Size = new System.Drawing.Size(371, 165);
            this.bGenelRapor.TabIndex = 1;
            this.bGenelRapor.Text = "Genel Rapor";
            this.bGenelRapor.UseVisualStyleBackColor = false;
            this.bGenelRapor.Click += new System.EventHandler(this.bGenelRapor_Click);
            // 
            // bSatisIslemi
            // 
            this.bSatisIslemi.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.bSatisIslemi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bSatisIslemi.FlatAppearance.BorderColor = System.Drawing.Color.DeepSkyBlue;
            this.bSatisIslemi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bSatisIslemi.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.bSatisIslemi.ForeColor = System.Drawing.Color.White;
            this.bSatisIslemi.Location = new System.Drawing.Point(3, 3);
            this.bSatisIslemi.Name = "bSatisIslemi";
            this.bSatisIslemi.Size = new System.Drawing.Size(371, 165);
            this.bSatisIslemi.TabIndex = 0;
            this.bSatisIslemi.Text = "Satış İşlemi";
            this.bSatisIslemi.UseVisualStyleBackColor = false;
            this.bSatisIslemi.Click += new System.EventHandler(this.bSatisIslemi_Click);
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 3;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tableLayoutPanel2.Controls.Add(this.lKullanici, 0, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(0, 739);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(1336, 50);
            this.tableLayoutPanel2.TabIndex = 1;
            // 
            // lKullanici
            // 
            this.lKullanici.AutoSize = true;
            this.lKullanici.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lKullanici.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lKullanici.ForeColor = System.Drawing.Color.White;
            this.lKullanici.Location = new System.Drawing.Point(3, 0);
            this.lKullanici.Name = "lKullanici";
            this.lKullanici.Size = new System.Drawing.Size(528, 50);
            this.lKullanici.TabIndex = 2;
            this.lKullanici.Text = "Atacan";
            this.lKullanici.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(566, 87);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(287, 29);
            this.label6.TabIndex = 8;
            this.label6.Text = "Barkodlu Satış Programı";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Tai Le", 40F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(447, 9);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(394, 78);
            this.label5.TabIndex = 7;
            this.label5.Text = "YAKOSOFT";
            // 
            // fBaslangic
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(1336, 789);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.tableLayoutPanel2);
            this.Controls.Add(this.tableLayoutPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximumSize = new System.Drawing.Size(1336, 789);
            this.MinimumSize = new System.Drawing.Size(1336, 789);
            this.Name = "fBaslangic";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Barkodlu Satış Programı";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Button bCikis;
        private System.Windows.Forms.Button bKullaniciDegistir;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        public System.Windows.Forms.Button bSatisIslemi;
        public System.Windows.Forms.Button bFiyatGuncelle;
        public System.Windows.Forms.Button bAyarlar;
        public System.Windows.Forms.Button bUrunGiris;
        public System.Windows.Forms.Button bStok;
        public System.Windows.Forms.Button bGenelRapor;
        public System.Windows.Forms.Button bYedekleme;
        public System.Windows.Forms.Label lKullanici;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
    }
}