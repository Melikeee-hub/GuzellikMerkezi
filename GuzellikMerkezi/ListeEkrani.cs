using System.ComponentModel;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace GuzellikMerkezi
{
    // Başlık + arama kutusu + tablo. Bütün liste ekranlarının temeli budur.
    [DesignerCategory("Code")]
    public class ListeEkrani : XtraUserControl
    {
        protected readonly GridControl tablo;
        protected readonly GridView gorunum;
        private readonly Panel ustCubuk = new Panel { Dock = DockStyle.Top, Height = 54, Padding = new Padding(14, 8, 14, 10), BackColor = Tema.Zemin };

        public ListeEkrani(string baslik, string sorgu) : this(baslik)
        {
            tablo.DataSource = Veritabani.Listele(sorgu);
        }

        // Verisini kendisi hazırlayan ekranlar (Müşteriler, Ödemeler gibi) bunu kullanır.
        protected ListeEkrani(string baslik)
        {
            (tablo, gorunum) = Tablo.Olustur(aramaGoster: true);

            var yazi = new LabelControl { Text = baslik, Dock = DockStyle.Fill, AutoSizeMode = LabelAutoSizeMode.None };
            yazi.Appearance.Font = Tema.Baslik(18F);
            yazi.Appearance.ForeColor = Tema.Koyu;
            ustCubuk.Controls.Add(yazi);

            Controls.Add(tablo);
            Controls.Add(Tema.Cizgi());
            Controls.Add(ustCubuk);
        }

        // Başlığın sağına düğme ekler.
        protected void DugmeEkle(string yazi, int genislik, Action islem)
        {
            var dugme = new SimpleButton { Text = yazi, Dock = DockStyle.Right, Width = genislik };
            Tema.Boya(dugme, Tema.Pudra);
            dugme.Click += (gonderen, e) => islem();
            ustCubuk.Controls.Add(dugme);
            ustCubuk.Controls.Add(new Panel { Dock = DockStyle.Right, Width = 8 }); // düğmeler arası boşluk
        }

        protected void Uyar(string mesaj) =>
            XtraMessageBox.Show(this, mesaj, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        protected bool Onay(string soru) =>
            XtraMessageBox.Show(this, soru, "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
    }
}
