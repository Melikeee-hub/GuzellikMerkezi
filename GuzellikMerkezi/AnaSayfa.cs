using System.ComponentModel;
using DevExpress.Utils;
using DevExpress.XtraEditors;

namespace GuzellikMerkezi
{
    // Açılış ekranı: ortada merkezin adı, altında dört eşit düğme.
    [DesignerCategory("Code")]
    public class AnaSayfa : XtraUserControl
    {
        private readonly Action<string> ekranAc;

        public AnaSayfa(Action<string> ekranAc)
        {
            this.ekranAc = ekranAc;

            // İki sütun, iki satır: dört eşit düğme
            var izgara = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 2,
                Padding = new Padding(120, 28, 120, 44),
                BackColor = Tema.Zemin
            };
            for (int i = 0; i < 2; i++)
            {
                izgara.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
                izgara.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            }

            // Sondaki kod, Windows'un simge yazı tipindeki resmin numarasıdır
            izgara.Controls.Add(Dugme("Müşteriler", '\uE716'), 0, 0);
            izgara.Controls.Add(Dugme("Randevu", '\uE787'), 1, 0);
            izgara.Controls.Add(Dugme("Ödemeler", '\uE8C7'), 0, 1);
            izgara.Controls.Add(Dugme("Hizmetler", '\uE734'), 1, 1);

            var baslik = new LabelControl
            {
                Text = "Güzellik Merkezi",
                Dock = DockStyle.Top,
                AutoSizeMode = LabelAutoSizeMode.None,
                Height = 96,
                Padding = new Padding(0, 20, 0, 0)
            };
            baslik.Appearance.Font = Tema.Baslik(28F);
            baslik.Appearance.ForeColor = Tema.Koyu;
            baslik.Appearance.TextOptions.HAlignment = HorzAlignment.Center;

            // Başlığın altında ortada duran kısa altın çizgi
            var cizgi = new TableLayoutPanel { Dock = DockStyle.Top, Height = 1, ColumnCount = 3, RowCount = 1, BackColor = Tema.Zemin };
            cizgi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            cizgi.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
            cizgi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            cizgi.Controls.Add(new Panel { Dock = DockStyle.Fill, BackColor = Tema.Altin, Margin = new Padding(0) }, 1, 0);

            Controls.Add(izgara);
            Controls.Add(cizgi);
            Controls.Add(baslik);
        }

        private SimpleButton Dugme(string ad, char simge)
        {
            var dugme = new SimpleButton { Text = ad, Dock = DockStyle.Fill, Margin = new Padding(10) };
            Tema.Boya(dugme, Tema.Pudra);
            dugme.Appearance.Font = Tema.Baslik(15F);
            dugme.ImageOptions.Image = SimgeCiz(simge, Tema.Simge);
            dugme.ImageOptions.ImageToTextAlignment = ImageAlignToText.TopCenter;
            dugme.ImageOptions.ImageToTextIndent = 12;
            dugme.Click += (gonderen, e) => ekranAc(ad);
            return dugme;
        }

        // Simge yazı tipindeki bir karakteri resme çevirir.
        private static Bitmap SimgeCiz(char simge, Color renk)
        {
            var resim = new Bitmap(64, 64);
            using var cizim = Graphics.FromImage(resim);
            using var yaziTipi = new Font("Segoe MDL2 Assets", 40F, FontStyle.Regular, GraphicsUnit.Pixel);
            using var firca = new SolidBrush(renk);
            using var orta = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };
            cizim.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
            cizim.DrawString(simge.ToString(), yaziTipi, firca, new RectangleF(0, 0, 64, 64), orta);
            return resim;
        }
    }
}
