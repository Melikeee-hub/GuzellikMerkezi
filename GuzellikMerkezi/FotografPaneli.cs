using System.ComponentModel;
using System.IO;

namespace GuzellikMerkezi
{
    // Fotoğrafı bozmadan alanın tamamını kaplayacak şekilde çizer, taşan kenarları kırpar.
    [DesignerCategory("Code")]
    public class FotografPaneli : Panel
    {
        private readonly Image? fotograf;

        public FotografPaneli(string dosyaAdi)
        {
            DoubleBuffered = true;
            ResizeRedraw = true; // pencere büyüyünce yeniden çizilsin
            fotograf = Oku(dosyaAdi);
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

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (fotograf == null || Width == 0 || Height == 0) return;

            float oran = Math.Max((float)Width / fotograf.Width, (float)Height / fotograf.Height);
            float genislik = fotograf.Width * oran, yukseklik = fotograf.Height * oran;
            e.Graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            e.Graphics.DrawImage(fotograf, (Width - genislik) / 2, (Height - yukseklik) / 2, genislik, yukseklik);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) fotograf?.Dispose();
            base.Dispose(disposing);
        }
    }
}
