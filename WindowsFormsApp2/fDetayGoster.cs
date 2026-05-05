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
    public partial class fDetayGoster : Form
    {
        public fDetayGoster()
        {
            InitializeComponent();
        }

        private void bStandart4_Click(object sender, EventArgs e)
        {
            Close();
        }

        public int islemno { get; set; }

        private void fDetayGoster_Load(object sender, EventArgs e)
        {
            LIslemNo.Text = "İşlem Numarası : " + islemno.ToString();
            using (var db = new BarkodluSatisEntities())
            {
                gridListe.DataSource = db.Satis.Select(s => new {s.IslemNo, s.UrunAd, s.UrunGrup, s.Miktar, s.Toplam }).Where(x => x.IslemNo == islemno).ToList();
                Islemler.GridDuzenle(gridListe);
            }
        }
    }
}
