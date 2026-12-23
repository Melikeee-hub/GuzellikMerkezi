using System.ComponentModel;
using System.Data;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace GuzellikMerkezi
{
    // Bir taksitin penceresi: üstte yeni ödeme girilir, altta o taksite yapılmış ödemeler durur.
    [DesignerCategory("Code")]
    public class OdemeFormu : XtraForm
    {
        private readonly object paketId;
        private readonly int taksitNo;
        private readonly decimal taksitTutari;
        private decimal kalan;

        private readonly LabelControl kalanYazisi = new LabelControl { Location = new Point(20, 76) };
        private readonly SpinEdit tutar = new SpinEdit { Location = new Point(20, 104), Size = new Size(220, 34) };
        private readonly SimpleButton kaydet = new SimpleButton
            { Text = "Ödemeyi Kaydet", Location = new Point(256, 104), Size = new Size(164, 34) };
        private readonly SimpleButton sil = new SimpleButton
            { Text = "Seçili Ödemeyi Sil", Location = new Point(256, 156), Size = new Size(164, 32) };
        private readonly GridControl odemeler;
        private readonly GridView gorunum;

        public OdemeFormu(object paketId, int taksitNo, string musteri, string islem, decimal taksitTutari)
        {
            this.paketId = paketId;
            this.taksitNo = taksitNo;
            this.taksitTutari = taksitTutari;

            Text = $"{taksitNo}. Taksit";
            ClientSize = new Size(440, 370);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            var baslik = new LabelControl { Text = musteri, Location = new Point(20, 14) };
            baslik.Appearance.Font = Tema.Baslik(14F);
            baslik.Appearance.ForeColor = Tema.Koyu;
            BackColor = Tema.Zemin;
            Tema.Boya(kaydet, Tema.Gul);
            Tema.Boya(sil, Tema.Seftali);
            var islemYazisi = new LabelControl { Text = islem, Location = new Point(20, 46) };
            var gecmisYazisi = new LabelControl { Text = "Bu taksite yapılan ödemeler", Location = new Point(20, 164) };

            (odemeler, gorunum) = Tablo.Olustur(aramaGoster: false);
            var tabloYeri = new Panel { Location = new Point(20, 196), Size = new Size(400, 154) };
            tabloYeri.Controls.Add(odemeler);

            kaydet.Click += (gonderen, e) => Kaydet();
            sil.Click += (gonderen, e) => Sil();
            foreach (Control parca in new Control[]
                     { baslik, islemYazisi, kalanYazisi, tutar, kaydet, gecmisYazisi, sil, tabloYeri })
                Controls.Add(parca);
            Yenile();
        }

        // Ödemeleri okur, kalanı yeniden hesaplar.
        private void Yenile()
        {
            DataTable liste = Veritabani.Listele(Sorgular.TaksitGecmisi, ("$paket", paketId), ("$no", taksitNo));
            decimal odenen = liste.Rows.Cast<DataRow>().Sum(o => Convert.ToDecimal(o["Tutar"]));
            odemeler.DataSource = Tablo.NumaralariGizle(liste);

            kalan = Math.Max(0, taksitTutari - odenen);
            kalanYazisi.Text = kalan == 0 ? "Bu taksit tamamen ödendi."
                : $"Taksit: {Tablo.Para((double)taksitTutari)}     Kalan: {Tablo.Para((double)kalan)}";
            tutar.Value = kalan;
            tutar.Enabled = kaydet.Enabled = kalan > 0;
            sil.Enabled = liste.Rows.Count > 0;
        }

        private void Kaydet()
        {
            decimal girilen = Math.Round(tutar.Value, 2);
            if (girilen <= 0 || girilen > kalan)
            {
                XtraMessageBox.Show(this, "Tutar 0'dan büyük olmalı ve bu taksitin kalanını geçmemeli.\n"
                    + "Fazla getirdiyse artanı diğer ayın kutusuna tıklayıp girin.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Veritabani.Calistir("INSERT INTO Odemeler (PaketId, Tutar, TaksitNo) VALUES ($paket, $tutar, $no)",
                ("$paket", paketId), ("$tutar", (double)girilen), ("$no", taksitNo));
            DialogResult = DialogResult.OK;
        }

        private void Sil()
        {
            DataRow? odeme = gorunum.GetFocusedDataRow();
            if (odeme == null) return;

            string tarih = DateTime.Parse((string)odeme["Tarih"]).ToString("dd.MM.yyyy");
            if (XtraMessageBox.Show(this, $"{tarih} tarihli {Tablo.Para(Convert.ToDouble(odeme["Tutar"]))} ödeme silinsin mi?",
                    "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            Veritabani.Calistir("DELETE FROM Odemeler WHERE OdemeId = $odeme", ("$odeme", odeme["OdemeId"]));
            Yenile(); // pencere açık kalır, doğru tutar hemen girilebilir
        }
    }
}
