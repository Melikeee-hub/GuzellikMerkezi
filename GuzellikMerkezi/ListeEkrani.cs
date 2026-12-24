using System.ComponentModel;
using System.Data;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace GuzellikMerkezi
{
    // Başlık + arama kutusu + tablo. Müşteriler, Ödemeler ve Hizmetler ekranları bundan miras alır.
    [DesignerCategory("Code")]
    public abstract class ListeEkrani : XtraUserControl
    {
        protected readonly GridControl tablo;
        protected readonly GridView gorunum;
        private readonly Panel ustCubuk = new Panel { Dock = DockStyle.Top, Height = 54, Padding = new Padding(14, 8, 14, 10), BackColor = Tema.Zemin };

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

        // Her ekran kendi verisini getirir (polimorfizm: Yenile hangisinin geleceğini bilmez).
        protected abstract DataTable VeriGetir();

        // Listeyi yeniden okur, seçili satırı korur.
        protected void Yenile()
        {
            int satir = gorunum.FocusedRowHandle;
            tablo.DataSource = Tablo.NumaralariGizle(VeriGetir());
            gorunum.FocusedRowHandle = satir;
        }

        // Seçili satır yoksa uyarır ve null döndürür.
        protected DataRow? SeciliSatir(string neSecilmeli)
        {
            DataRow? satir = gorunum.GetFocusedDataRow();
            if (satir == null) Uyar($"Önce listeden bir {neSecilmeli} seçin.");
            return satir;
        }

        // Altın çizgili görünüm: gri arama şeridi yerine krem zeminde arama kutusu, kenarlarda boşluk.
        protected void AltinCizgiliYap()
        {
            Tablo.AltinCizgiliYap(gorunum);

            var arama = new SearchControl { Client = tablo, Dock = DockStyle.Left, Width = 360 };
            arama.Properties.NullValuePrompt = "Ara...";
            var aramaYeri = new Panel { Dock = DockStyle.Top, Height = 54, Padding = new Padding(14, 14, 14, 6), BackColor = Tema.Zemin };
            aramaYeri.Controls.Add(arama);

            var tabloYeri = new Panel { Dock = DockStyle.Fill, Padding = new Padding(14, 4, 14, 14), BackColor = Tema.Zemin };
            Controls.Remove(tablo);
            tabloYeri.Controls.Add(tablo);
            Controls.Add(aramaYeri);
            Controls.Add(tabloYeri);
            // Yerleşim sondan başa yapılır: önce başlık ve çizgi, sonra arama, kalan yer tabloya
            Controls.SetChildIndex(aramaYeri, 0);
            Controls.SetChildIndex(tabloYeri, 0);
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
