using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace GuzellikMerkezi
{
    // Sohbetteki yuvarlak köşeli konuşma balonu. Boyunu içindeki yazıya göre ayarlar.
    [DesignerCategory("Code")]
    public class Balon : Control
    {
        private const int Kenar = 12;
        private const TextFormatFlags Bicim = TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix | TextFormatFlags.TextBoxControl;
        private readonly Color dolgu;

        // true: kullanıcının yazdığı (sağda), false: asistanın cevabı (solda)
        public bool Kullanicinin { get; }

        public Balon(string yazi, bool kullanicinin)
        {
            Kullanicinin = kullanicinin;
            var renk = kullanicinin ? Tema.Gul : Tema.Pudra;
            dolgu = renk.Zemin;
            ForeColor = renk.Yazi;
            BackColor = Tema.Zemin; // köşelerin dışında kalan yer
            Font = Tema.Yazi(10.5F);
            Text = yazi;
            DoubleBuffered = true;
        }

        public void Sigdir(int enGenis)
        {
            Size yazi = TextRenderer.MeasureText(Text, Font, new Size(enGenis - 2 * Kenar, int.MaxValue), Bicim);
            Size = new Size(yazi.Width + 2 * Kenar + 4, yazi.Height + 2 * Kenar - 4);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            const int cap = 20; // köşe yuvarlaklığı
            int sag = Width - cap - 1, alt = Height - cap - 1;
            using var sekil = new GraphicsPath();
            sekil.AddArc(0, 0, cap, cap, 180, 90);
            sekil.AddArc(sag, 0, cap, cap, 270, 90);
            sekil.AddArc(sag, alt, cap, cap, 0, 90);
            sekil.AddArc(0, alt, cap, cap, 90, 90);
            sekil.CloseFigure();

            using var firca = new SolidBrush(dolgu);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.FillPath(firca, sekil);
            TextRenderer.DrawText(e.Graphics, Text, Font,
                new Rectangle(Kenar, Kenar - 2, Width - 2 * Kenar, Height - Kenar), ForeColor, Bicim);
        }
    }
}
