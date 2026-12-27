using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using DevExpress.Drawing;
using DevExpress.Drawing.Printing;
using DevExpress.XtraPrinting;
using DevExpress.XtraPrinting.Drawing;
using DevExpress.XtraReports.UI;

namespace GuzellikMerkezi
{
    // Müşteriye verilebilecek ödeme özeti (A4). DevExpress'in rapor sınıfından miras alır.
    // Ölçü birimi inçin yüzde biri: 100 = 2,54 cm.
    [DesignerCategory("Code")]
    public class OdemeOzetiRaporu : XtraReport
    {
        private const float Genislik = 667F;     // A4 (827) eksi iki yandan 80'er boşluk
        private const float SatirYuksekligi = 28F;

        private readonly DetailBand sayfa = new DetailBand();
        private float y; // sıradaki parçanın yukarıdan uzaklığı

        public OdemeOzetiRaporu(Musteri musteri)
        {
            PaperKind = DXPaperKind.A4;
            // Üst boşluk geniş: DevExpress deneme sürümü sayfanın başına kendi uyarısını yazıyor
            Margins = new DXMargins(80, 80, 150, 60);
            DisplayName = musteri.TamAd + " - Ödeme Özeti";
            Bands.Add(sayfa);

            BaslikEkle();
            Yaz("Müşteri: " + musteri.TamAd, 12F, DXFontStyle.Bold);
            Yaz("Telefon: " + musteri.Telefon, 10F);
            Yaz("Tarih: " + DateTime.Today.ToString("d MMMM yyyy", Tablo.Turkce), 10F);

            DataRowCollection satislar = Veritabani.Listele(Sorgular.MusteriDurumu, ("$musteri", musteri.Id)).Rows;
            var odemeler = Veritabani.Listele(Sorgular.TaksitOdemeleri).Rows.Cast<DataRow>().ToList();
            foreach (DataRow satis in satislar) SatisEkle(satis, odemeler);
            if (satislar.Count > 1) ToplamEkle(satislar);

            y += 16;
            Yaz("Bu belge bilgi amaçlıdır, fatura yerine geçmez.", 8F);
            sayfa.HeightF = y;
        }

        private void BaslikEkle()
        {
            string amblem = Path.Combine(AppContext.BaseDirectory, "amblem.png");
            if (File.Exists(amblem))
                sayfa.Controls.Add(new XRPictureBox
                {
                    ImageSource = new ImageSource(false, File.ReadAllBytes(amblem)),
                    Sizing = ImageSizeMode.ZoomImage,
                    BoundsF = new RectangleF(0, 0, 86, 86)
                });

            Yerlestir("Işıltı Güzellik Merkezi", new RectangleF(100, 12, Genislik - 100, 36), 20F, DXFontStyle.Regular, "Georgia");
            Yerlestir("Ödeme Özeti", new RectangleF(100, 50, Genislik - 100, 24), 12F);
            sayfa.Controls.Add(new XRLine { BoundsF = new RectangleF(0, 92, Genislik, 4), ForeColor = Tema.Altin });
            y = 108;
        }

        // Bir satışın adı, taksit tablosu ve kalan borcu
        private void SatisEkle(DataRow satis, List<DataRow> odemeler)
        {
            y += 16;
            Yaz($"{satis["HizmetAdi"]}", 13F, DXFontStyle.Bold);
            Yaz($"Seans: toplam {satis["ToplamSeans"]}, kalan {satis["KalanSeans"]}", 10F);
            y += 4;

            DateTime satisTarihi = DateTime.ParseExact($"{satis["SatisTarihi"]}", "yyyy-MM-dd", CultureInfo.InvariantCulture);
            var odenenler = odemeler.Where(o => Convert.ToInt64(o["PaketId"]) == Convert.ToInt64(satis["PaketId"]))
                .ToDictionary(o => Convert.ToInt32(o["TaksitNo"]), o => Convert.ToDecimal(o["Odenen"]));
            decimal[] taksitler = Taksit.Bol(Convert.ToDecimal(satis["ToplamUcret"]), Convert.ToInt32(satis["TaksitSayisi"]));

            float yukseklik = SatirYuksekligi * (taksitler.Length + 1);
            var cizelge = new XRTable
            {
                BoundsF = new RectangleF(0, y, Genislik, yukseklik),
                Font = new DXFont("Segoe UI", 10F), ForeColor = Tema.Koyu, BorderColor = Tema.Altin, Borders = BorderSide.Bottom
            };
            cizelge.BeginInit();
            cizelge.Rows.Add(SatirYap(true, "Taksit", "Ay", "Tutar", "Ödenen", "Kalan"));
            for (int i = 0; i < taksitler.Length; i++)
            {
                decimal odenen = odenenler.GetValueOrDefault(i + 1);
                cizelge.Rows.Add(SatirYap(false, $"{i + 1}", satisTarihi.AddMonths(i).ToString("MMMM yyyy", Tablo.Turkce),
                    Para(taksitler[i]), Para(odenen), Para(Math.Max(0, taksitler[i] - odenen))));
            }
            cizelge.EndInit();
            sayfa.Controls.Add(cizelge);
            y += yukseklik + 10;

            Yaz($"Toplam: {Para(satis["ToplamUcret"])}     Ödenen: {Para(satis["Odenen"])}     Kalan borç: {Para(satis["KalanBorc"])}",
                11F, DXFontStyle.Bold);
        }

        // Birden fazla işlemi olan müşteride hepsinin toplamı
        private void ToplamEkle(DataRowCollection satislar)
        {
            y += 12;
            decimal borc = satislar.Cast<DataRow>().Sum(s => Convert.ToDecimal(s["KalanBorc"]));
            Yaz("Bütün işlemlerin kalan borcu: " + Para(borc), 13F, DXFontStyle.Bold);
        }

        private static XRTableRow SatirYap(bool baslik, params string[] yazilar)
        {
            var satir = new XRTableRow { HeightF = SatirYuksekligi };
            for (int i = 0; i < yazilar.Length; i++)
            {
                var hucre = new XRTableCell
                {
                    Text = yazilar[i],
                    Weight = i == 0 ? 0.6 : 1.1,
                    Padding = new PaddingInfo(4, 4, 0, 0),
                    TextAlignment = i < 2 ? TextAlignment.MiddleLeft : TextAlignment.MiddleRight // para sağa yaslı
                };
                if (baslik) { hucre.BackColor = Tema.Pudra.Zemin; hucre.Font = new DXFont("Segoe UI", 10F, DXFontStyle.Bold); }
                satir.Cells.Add(hucre);
            }
            return satir;
        }

        // Yazıyı alt alta ekler.
        private void Yaz(string yazi, float boyut, DXFontStyle stil = DXFontStyle.Regular)
        {
            float yukseklik = boyut * 2.2F;
            Yerlestir(yazi, new RectangleF(0, y, Genislik, yukseklik), boyut, stil);
            y += yukseklik;
        }

        private void Yerlestir(string yazi, RectangleF yer, float boyut, DXFontStyle stil = DXFontStyle.Regular, string yaziTipi = "Segoe UI") =>
            sayfa.Controls.Add(new XRLabel
            {
                Text = yazi, BoundsF = yer, Font = new DXFont(yaziTipi, boyut, stil), ForeColor = Tema.Koyu, CanGrow = true
            });

        private static string Para(object? tutar) => Tablo.Para(Convert.ToDouble(tutar));
    }
}
