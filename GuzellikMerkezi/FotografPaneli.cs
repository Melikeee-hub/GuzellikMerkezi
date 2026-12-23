using System.ComponentModel;
using System.IO;
using System.IO.Compression;

namespace GuzellikMerkezi
{
    // Resmi bozmadan alanın tamamını kaplayacak şekilde çizer, taşan kenarları kırpar.
    // Animasyon dosyası verilirse içindeki kareleri sırayla göstererek resmi hareket ettirir.
    [DesignerCategory("Code")]
    public class FotografPaneli : Panel
    {
        private const int KareSuresi = 66; // milisaniye: saniyede yaklaşık 15 kare

        private Image? gorunen;
        private readonly List<byte[]> kareler = new List<byte[]>();
        private readonly System.Windows.Forms.Timer sayac = new System.Windows.Forms.Timer { Interval = KareSuresi };
        private int sira;

        public FotografPaneli(string resimDosyasi, string animasyonDosyasi)
        {
            DoubleBuffered = true;
            ResizeRedraw = true; // pencere büyüyünce yeniden çizilsin
            gorunen = Oku(resimDosyasi);

            KareleriOku(animasyonDosyasi);
            sayac.Tick += (gonderen, e) => SonrakiKare();
            if (kareler.Count > 0) sayac.Start(); // animasyon yoksa duran resim kalır
        }

        // Programın klasöründeki resmi okur. Dosya yoksa veya bozuksa null döner, program yine açılır.
        public static Image? Oku(string dosyaAdi)
        {
            try
            {
                using var dosya = Image.FromFile(Path.Combine(AppContext.BaseDirectory, dosyaAdi));
                return new Bitmap(dosya); // kopyası alınır, dosya kilitli kalmaz
            }
            catch (Exception)
            {
                return null;
            }
        }

        // Kareler zip içinde 000.jpg, 001.jpg... diye durur. Bellekte sıkıştırılmış tutulur, az yer kaplar.
        private void KareleriOku(string dosyaAdi)
        {
            try
            {
                using ZipArchive arsiv = ZipFile.OpenRead(Path.Combine(AppContext.BaseDirectory, dosyaAdi));
                foreach (ZipArchiveEntry kare in arsiv.Entries.OrderBy(k => k.Name))
                {
                    using Stream akis = kare.Open();
                    using var bellek = new MemoryStream();
                    akis.CopyTo(bellek);
                    kareler.Add(bellek.ToArray());
                }
            }
            catch (Exception)
            {
                kareler.Clear();
            }
        }

        private void SonrakiKare()
        {
            if (FindForm()?.WindowState == FormWindowState.Minimized) return; // simge durumundayken boşuna çalışmasın
            try
            {
                Image yeni = Image.FromStream(new MemoryStream(kareler[sira]));
                gorunen?.Dispose();
                gorunen = yeni;
                sira = (sira + 1) % kareler.Count; // son kareden sonra başa döner
                Invalidate();
            }
            catch (Exception)
            {
                sayac.Stop(); // bozuk kare varsa son görünen resimde kalır
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (gorunen == null || Width == 0 || Height == 0) return;

            float oran = Math.Max((float)Width / gorunen.Width, (float)Height / gorunen.Height);
            float genislik = gorunen.Width * oran, yukseklik = gorunen.Height * oran;
            e.Graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBilinear;
            e.Graphics.DrawImage(gorunen, (Width - genislik) / 2, (Height - yukseklik) / 2, genislik, yukseklik);
        }

        // Başka ekrana geçince ana sayfa kapanır, animasyon da burada durur.
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                sayac.Dispose();
                gorunen?.Dispose();
                gorunen = null;
            }
            base.Dispose(disposing);
        }
    }
}
