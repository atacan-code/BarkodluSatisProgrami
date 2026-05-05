namespace WindowsFormsApp2
{
    partial class fFiyatGuncelle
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
            this.btnCikis = new System.Windows.Forms.Button();
            this.bKaydet = new WindowsFormsApp2.bStandart();
            this.lStandart5 = new WindowsFormsApp2.lStandart();
            this.lMevcutFiyat = new WindowsFormsApp2.lStandart();
            this.lUrunAdi = new WindowsFormsApp2.lStandart();
            this.lBarkod = new WindowsFormsApp2.lStandart();
            this.lStandart4 = new WindowsFormsApp2.lStandart();
            this.lStandart3 = new WindowsFormsApp2.lStandart();
            this.lStandart2 = new WindowsFormsApp2.lStandart();
            this.lStandart1 = new WindowsFormsApp2.lStandart();
            this.tBarkod = new WindowsFormsApp2.tStandart();
            this.tYeniFiyat = new WindowsFormsApp2.tNumeric();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.btnCikis, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.bKaydet, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 324);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(378, 108);
            this.tableLayoutPanel1.TabIndex = 10;
            // 
            // btnCikis
            // 
            this.btnCikis.BackColor = System.Drawing.Color.Red;
            this.btnCikis.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCikis.FlatAppearance.BorderColor = System.Drawing.Color.Red;
            this.btnCikis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCikis.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnCikis.ForeColor = System.Drawing.Color.White;
            this.btnCikis.Location = new System.Drawing.Point(190, 1);
            this.btnCikis.Margin = new System.Windows.Forms.Padding(1);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(187, 106);
            this.btnCikis.TabIndex = 10;
            this.btnCikis.Text = "Çıkış";
            this.btnCikis.UseVisualStyleBackColor = false;
            this.btnCikis.Click += new System.EventHandler(this.btnCikis_Click_1);
            // 
            // bKaydet
            // 
            this.bKaydet.BackColor = System.Drawing.Color.LimeGreen;
            this.bKaydet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bKaydet.FlatAppearance.BorderColor = System.Drawing.Color.GreenYellow;
            this.bKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bKaydet.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.bKaydet.ForeColor = System.Drawing.Color.White;
            this.bKaydet.Location = new System.Drawing.Point(1, 1);
            this.bKaydet.Margin = new System.Windows.Forms.Padding(1);
            this.bKaydet.Name = "bKaydet";
            this.bKaydet.Size = new System.Drawing.Size(187, 106);
            this.bKaydet.TabIndex = 9;
            this.bKaydet.Text = "Kaydet";
            this.bKaydet.UseVisualStyleBackColor = false;
            this.bKaydet.Click += new System.EventHandler(this.bKaydet_Click);
            // 
            // lStandart5
            // 
            this.lStandart5.AutoSize = true;
            this.lStandart5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lStandart5.ForeColor = System.Drawing.Color.DarkCyan;
            this.lStandart5.Location = new System.Drawing.Point(7, 202);
            this.lStandart5.Name = "lStandart5";
            this.lStandart5.Size = new System.Drawing.Size(98, 25);
            this.lStandart5.TabIndex = 9;
            this.lStandart5.Text = "Yeni Fiyat";
            // 
            // lMevcutFiyat
            // 
            this.lMevcutFiyat.AutoSize = true;
            this.lMevcutFiyat.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lMevcutFiyat.ForeColor = System.Drawing.Color.DarkCyan;
            this.lMevcutFiyat.Location = new System.Drawing.Point(117, 141);
            this.lMevcutFiyat.Name = "lMevcutFiyat";
            this.lMevcutFiyat.Size = new System.Drawing.Size(0, 25);
            this.lMevcutFiyat.TabIndex = 7;
            // 
            // lUrunAdi
            // 
            this.lUrunAdi.AutoSize = true;
            this.lUrunAdi.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lUrunAdi.ForeColor = System.Drawing.Color.DarkCyan;
            this.lUrunAdi.Location = new System.Drawing.Point(117, 116);
            this.lUrunAdi.Name = "lUrunAdi";
            this.lUrunAdi.Size = new System.Drawing.Size(0, 25);
            this.lUrunAdi.TabIndex = 6;
            // 
            // lBarkod
            // 
            this.lBarkod.AutoSize = true;
            this.lBarkod.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lBarkod.ForeColor = System.Drawing.Color.DarkCyan;
            this.lBarkod.Location = new System.Drawing.Point(117, 91);
            this.lBarkod.Name = "lBarkod";
            this.lBarkod.Size = new System.Drawing.Size(0, 25);
            this.lBarkod.TabIndex = 5;
            // 
            // lStandart4
            // 
            this.lStandart4.AutoSize = true;
            this.lStandart4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lStandart4.ForeColor = System.Drawing.Color.DarkCyan;
            this.lStandart4.Location = new System.Drawing.Point(12, 141);
            this.lStandart4.Name = "lStandart4";
            this.lStandart4.Size = new System.Drawing.Size(70, 25);
            this.lStandart4.TabIndex = 4;
            this.lStandart4.Text = "Fiyat : ";
            // 
            // lStandart3
            // 
            this.lStandart3.AutoSize = true;
            this.lStandart3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lStandart3.ForeColor = System.Drawing.Color.DarkCyan;
            this.lStandart3.Location = new System.Drawing.Point(12, 116);
            this.lStandart3.Name = "lStandart3";
            this.lStandart3.Size = new System.Drawing.Size(99, 25);
            this.lStandart3.TabIndex = 3;
            this.lStandart3.Text = "Ürün Adı :";
            // 
            // lStandart2
            // 
            this.lStandart2.AutoSize = true;
            this.lStandart2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lStandart2.ForeColor = System.Drawing.Color.DarkCyan;
            this.lStandart2.Location = new System.Drawing.Point(12, 91);
            this.lStandart2.Name = "lStandart2";
            this.lStandart2.Size = new System.Drawing.Size(85, 25);
            this.lStandart2.TabIndex = 2;
            this.lStandart2.Text = "Barkod :";
            // 
            // lStandart1
            // 
            this.lStandart1.AutoSize = true;
            this.lStandart1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lStandart1.ForeColor = System.Drawing.Color.DarkCyan;
            this.lStandart1.Location = new System.Drawing.Point(7, 9);
            this.lStandart1.Name = "lStandart1";
            this.lStandart1.Size = new System.Drawing.Size(164, 25);
            this.lStandart1.TabIndex = 1;
            this.lStandart1.Text = "Barkod Okutunuz";
            // 
            // tBarkod
            // 
            this.tBarkod.BackColor = System.Drawing.Color.White;
            this.tBarkod.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.tBarkod.Location = new System.Drawing.Point(12, 37);
            this.tBarkod.Name = "tBarkod";
            this.tBarkod.Size = new System.Drawing.Size(279, 30);
            this.tBarkod.TabIndex = 0;
            this.tBarkod.KeyDown += new System.Windows.Forms.KeyEventHandler(this.tBarkod_KeyDown);
            // 
            // tYeniFiyat
            // 
            this.tYeniFiyat.BackColor = System.Drawing.Color.White;
            this.tYeniFiyat.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.tYeniFiyat.Location = new System.Drawing.Point(12, 230);
            this.tYeniFiyat.Name = "tYeniFiyat";
            this.tYeniFiyat.Size = new System.Drawing.Size(115, 30);
            this.tYeniFiyat.TabIndex = 11;
            this.tYeniFiyat.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // fFiyatGuncelle
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ClientSize = new System.Drawing.Size(378, 432);
            this.Controls.Add(this.tYeniFiyat);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.lStandart5);
            this.Controls.Add(this.lMevcutFiyat);
            this.Controls.Add(this.lUrunAdi);
            this.Controls.Add(this.lBarkod);
            this.Controls.Add(this.lStandart4);
            this.Controls.Add(this.lStandart3);
            this.Controls.Add(this.lStandart2);
            this.Controls.Add(this.lStandart1);
            this.Controls.Add(this.tBarkod);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "fFiyatGuncelle";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "fFiyatGuncelle";
            this.Load += new System.EventHandler(this.fFiyatGuncelle_Load);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private tStandart tBarkod;
        private lStandart lStandart1;
        private lStandart lStandart2;
        private lStandart lStandart3;
        private lStandart lStandart4;
        private lStandart lBarkod;
        private lStandart lUrunAdi;
        private lStandart lMevcutFiyat;
        private lStandart lStandart5;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private bStandart bKaydet;
        private System.Windows.Forms.Button btnCikis;
        private tNumeric tYeniFiyat;
    }
}