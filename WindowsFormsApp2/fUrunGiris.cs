using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class fUrunGiris : Form
    {
        internal string tBarkod;

        public fUrunGiris()
        {
            InitializeComponent();
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            Close();
        }

        BarkodluSatisEntities db = new BarkodluSatisEntities();

        private void t_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                string barkod = t.Text.Trim();
                if (db.Urun.Any(a => a.Barkod == barkod))
                {
                    var urun = db.Urun.Where(a => a.Barkod == barkod).SingleOrDefault();
                    tUrunAdı.Text = urun.UrunAd;
                    tAciklama.Text = urun.Aciklama;
                    cmbUrunGrubu.Text = urun.UrunGrup;
                    tAlisFiyati.Text = urun.AlisFiyat.ToString();
                    tSatisFiyati.Text = urun.SatisFiyat.ToString();
                    tMiktar.Text = urun.Miktar.ToString();
                    tKdvOrani.Text = urun.KDVOrani.ToString();
                    if (urun.Birim == "Kg")
                    {
                        chUrunTipi.Checked = true;
                    }
                    else
                    {
                        chUrunTipi.Checked = false;
                    }
                }
                else
                {
                    MessageBox.Show("Ürün Kayıtlı Değil. Kaydetmek için devam ediniz.");
                }
            }
        }

        private void Temizle()
        {
            t.Clear();
            t.Focus();
            tUrunAdı.Clear();
            tAciklama.Clear();
            tAlisFiyati.Text = 0.ToString("C2");
            tSatisFiyati.Text = 0.ToString("C2");
            tKdvOrani.Text = "8";
            tMiktar.Text = "0";
            chUrunTipi.Checked = false;
        }

        private void bKaydet_Click(object sender, EventArgs e)
        {
            if (t.Text != "" && tUrunAdı.Text != "" && cmbUrunGrubu.Text != "" && tAlisFiyati.Text != "" && tSatisFiyati.Text != "" && tMiktar.Text != "" && tKdvOrani.Text != "")
            {
                if (db.Urun.Any(a => a.Barkod == t.Text))
                {
                    var guncelle = db.Urun.Where(a => a.Barkod == t.Text).SingleOrDefault();
                    guncelle.UrunAd = tUrunAdı.Text;
                    guncelle.Aciklama = tAciklama.Text;
                    guncelle.UrunGrup = cmbUrunGrubu.Text;
                    guncelle.AlisFiyat = Convert.ToDouble(tAlisFiyati.Text);
                    guncelle.SatisFiyat = Convert.ToDouble(tSatisFiyati.Text);
                    guncelle.KDVOrani = Convert.ToInt32(tKdvOrani.Text);
                    guncelle.KDVTutar = Math.Round(Islemler.DoubleYap(tSatisFiyati.Text) * Convert.ToInt32(tKdvOrani.Text) / 100, 2);
                    guncelle.Miktar = Convert.ToDouble(tMiktar.Text);
                    guncelle.Onay = true;
                    if (chUrunTipi.Checked)
                    {
                        guncelle.Birim = "Kg";
                    }
                    else
                    {
                        guncelle.Birim = "Adet";
                    }
                    guncelle.Tarih = DateTime.Now;
                    guncelle.Kullanici = lKullanici.Text;
                    db.SaveChanges();
                    gridUrunler.DataSource = db.Urun.OrderByDescending(a => a.UrunId).Take(2000000).ToList();
                    Islemler.GridDuzenle(gridUrunler);
                }
                else
                {
                    Urun urun = new Urun();
                    urun.Barkod = t.Text;
                    urun.UrunAd = tUrunAdı.Text;
                    urun.Aciklama = tAciklama.Text;
                    urun.UrunGrup = cmbUrunGrubu.Text;
                    urun.AlisFiyat = Convert.ToDouble(tAlisFiyati.Text);
                    urun.SatisFiyat = Convert.ToDouble(tSatisFiyati.Text);
                    urun.KDVOrani = Convert.ToInt32(tKdvOrani.Text);
                    urun.KDVTutar = Math.Round(Islemler.DoubleYap(tSatisFiyati.Text) * Convert.ToInt32(tKdvOrani.Text) / 100, 2);
                    urun.Miktar = Convert.ToDouble(tMiktar.Text);
                    urun.Onay = true;
                    if (chUrunTipi.Checked)
                    {
                        urun.Birim = "Kg";
                    }
                    else
                    {
                        urun.Birim = "Adet";
                    }
                    urun.Tarih = DateTime.Now;
                    urun.Kullanici = lKullanici.Text;
                    db.Urun.Add(urun);
                    db.SaveChanges();
                    if (t.Text.Length == 8)
                    {
                        var ozelbarkod = db.Barkod.First();
                        ozelbarkod.BarkodNo += 1;
                        db.SaveChanges();
                    }                   
                    gridUrunler.DataSource = db.Urun.OrderByDescending(a => a.UrunId).Take(2000000).ToList();
                    Islemler.GridDuzenle(gridUrunler);
                }
                Islemler.StokHareket(t.Text, tUrunAdı.Text, "Adet", Convert.ToDouble(tMiktar.Text), cmbUrunGrubu.Text, lKullanici.Text);
                Temizle();
            }
            else
            {
                MessageBox.Show("Bilgi Girişlerini Kontrol Ediniz ....");
                t.Focus();
            }
        }

        private void fUrunGiris_Load(object sender, EventArgs e)
        {
            t.Focus();
            gridUrunler.DataSource = db.Urun.OrderByDescending(a => a.UrunId).Take(2000000).ToList();
            Islemler.GridDuzenle(gridUrunler);
            tAlisFiyati.Text = 0.ToString("C2");
            tSatisFiyati.Text = 0.ToString("C2");
            tUrunSayisi.Text = db.Urun.Count().ToString();
            GrupDoldur();
        }

        public void GrupDoldur()
        {
            cmbUrunGrubu.DisplayMember = "UrunGrupAd";
            cmbUrunGrubu.ValueMember = "Id";
            cmbUrunGrubu.DataSource = db.UrunGrup.OrderBy(a => a.UrunGrupAd).ToList();
        }

        private void tUrunAra_TextChanged(object sender, EventArgs e)
        {
            string urunad = tUrunAra.Text;
            gridUrunler.DataSource = db.Urun.Where(a=> a.UrunAd.Contains(urunad)).Take(2000000).ToList();
            Islemler.GridDuzenle(gridUrunler);
        }

        private void bIptal_Click(object sender, EventArgs e)
        {
            Temizle();
        }

        private void bUrunGrubuEkle_Click(object sender, EventArgs e)
        {
            fUrunGrubuEkle f = new fUrunGrubuEkle();
            f.ShowDialog();
        }

        private void bBarkodOlustur_Click(object sender, EventArgs e)
        {
            var barkodno = db.Barkod.First();
            int karakter = barkodno.BarkodNo.ToString().Length;
            string sifirlar = string.Empty;
            for (int i = 0; i < 8 - karakter; i++)
            {
                sifirlar = sifirlar + "0";
            }
            string olusanbarkod = sifirlar + barkodno.BarkodNo.ToString();
            t.Text = olusanbarkod;
            tUrunAdı.Focus();
        }

        private void silToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (gridUrunler.Rows.Count > 0)
            {
                int urunid = Convert.ToInt32(gridUrunler.CurrentRow.Cells["UrunId"].Value.ToString());
                string urunad = gridUrunler.CurrentRow.Cells["UrunAd"].Value.ToString();
                string barkod = gridUrunler.CurrentRow.Cells["Barkod"].Value.ToString();
                DialogResult onay = MessageBox.Show(urunad + " İsimli Ürünü Silmek İstiyor musunuz ?", "Ürün Silme İşlemi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (onay == DialogResult.Yes)
                {
                    var urun = db.Urun.Find(urunid);
                    db.Urun.Remove(urun);
                    db.SaveChanges();
                    var hizliurun = db.HizliUrun.Where(x => x.Barkod == barkod).SingleOrDefault();
                    hizliurun.Barkod = "-";
                    hizliurun.UrunAd = "-";
                    hizliurun.Fiyat = 0;
                    db.SaveChanges();
                    MessageBox.Show("Ürün Silinmiştir.");
                    gridUrunler.DataSource = db.Urun.Where(a => a.UrunAd.Contains(urunad)).Take(20).ToList();
                    Islemler.GridDuzenle(gridUrunler);
                    t.Focus();
                } 
            }
        }

        private void chUrunTipi_CheckedChanged(object sender, EventArgs e)
        {
            if (chUrunTipi.Checked)
            {
                chUrunTipi.Text = "Gramajlı Ürün İşlemi";
                bBarkodOlustur.Enabled = false;
            }
            else
            {
                chUrunTipi.Text = "Barkodlu Ürün İşlemi";
                bBarkodOlustur.Enabled = true;
            }
        }

        private void düzenleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (gridUrunler.Rows.Count > 0)
            {
                t.Text = gridUrunler.CurrentRow.Cells["Barkod"].Value.ToString();
                tUrunAdı.Text = gridUrunler.CurrentRow.Cells["UrunAd"].Value.ToString();
                tAciklama.Text = gridUrunler.CurrentRow.Cells["Aciklama"].Value.ToString();
                cmbUrunGrubu.Text = gridUrunler.CurrentRow.Cells["UrunGrup"].Value.ToString();
                tAlisFiyati.Text = gridUrunler.CurrentRow.Cells["AlisFiyat"].Value.ToString();
                tSatisFiyati.Text = gridUrunler.CurrentRow.Cells["SatisFiyat"].Value.ToString();
                tKdvOrani.Text = gridUrunler.CurrentRow.Cells["KDVOrani"].Value.ToString();
                tMiktar.Text = gridUrunler.CurrentRow.Cells["Miktar"].Value.ToString();
                string birim = gridUrunler.CurrentRow.Cells["Birim"].Value.ToString();
                if (birim == "Kg")
                {
                    chUrunTipi.Checked = true;
                }
                else
                {
                    chUrunTipi.Checked = false;
                }
            }
        }

        private void bKullanilmayanSil_Click(object sender, EventArgs e)
        {
            DialogResult onay = MessageBox.Show("Lütfen Dikkat : \n ürün fiyat düzenlemelerinin TAMAMINI yaptıysanız bu işlemi onaylayınız", "DİKKAT - Kullanılmayan Ürün Silme İşlemi", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (onay == DialogResult.Yes)
            {
                Cursor.Current = Cursors.WaitCursor;
                db.Urun.RemoveRange(db.Urun.Where(x => x.Onay == false));
                db.SaveChanges();
                gridUrunler.DataSource = db.Urun.OrderByDescending(a => a.UrunId).Take(10).ToList();
                MessageBox.Show("Kullanılmayan Ürünler Başarıyla Silindi", "Bilgi",MessageBoxButtons.OK,MessageBoxIcon.Information);
                Cursor.Current = Cursors.Default;
            }
        }
    }
}
