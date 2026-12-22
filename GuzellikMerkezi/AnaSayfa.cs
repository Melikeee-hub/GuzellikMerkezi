using System.ComponentModel;
using System.Data;
using DevExpress.XtraEditors;

namespace GuzellikMerkezi
{
    // Açılış ekranı: altı büyük düğme. Düğmeye basınca ilgili ekran açılır.
    [DesignerCategory("Code")]
    public class AnaSayfa : XtraUserControl
    {
        private readonly Action<string> ekranAc;

        public AnaSayfa(Action<string> ekranAc)
        {
            this.ekranAc = ekranAc;

            // AnaEkran görünümü tek satır döndürür: özet değerler
            DataRow ozet = Veritabani.Listele("SELECT * FROM AnaEkran").Rows[0];

            // 3 sütun x 2 satır; pencere büyüyünce düğmeler de büyür
            var izgara = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 2,
                Padding = new Padding(16),
                BackColor = Tema.Zemin
            };
            for (int i = 0; i < 3; i++)
                izgara.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            for (int i = 0; i < 2; i++)
                izgara.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

            // Sondaki kod, Windows'un simge yazı tipindeki resmin numarasıdır
            izgara.Controls.Add(Dugme("Müşteriler", "Müşteriler", Tema.Seftali, '\uE716'), 0, 0);
            izgara.Controls.Add(Dugme("Seanslar", "Seanslar", Tema.Lila, '\uE787'), 1, 0);
            izgara.Controls.Add(Dugme("Ödemeler", "Ödemeler", Tema.Yesil, '\uE8C7'), 2, 0);
            izgara.Controls.Add(Dugme("Hizmetler", "Hizmetler", Tema.Sari, '\uE734'), 0, 1);
            izgara.Controls.Add(Dugme($"Bugün: {ozet["BugunkuSeans"]} seans", "Bugünkü Seanslar", Tema.Mavi, '\uE823'), 1, 1);
            izgara.Controls.Add(Dugme("Yeni Randevu", "Yeni Randevu", Tema.Pembe, '\uE710'), 2, 1);

            var baslik = new LabelControl
            {
                Text = "Hoş geldiniz",
                Dock = DockStyle.Top,
                AutoSizeMode = LabelAutoSizeMode.None,
                Height = 70,
                Padding = new Padding(24, 0, 0, 0)
            };
            baslik.Appearance.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            baslik.Appearance.BackColor = Tema.Zemin;
            baslik.Appearance.ForeColor = Tema.Koyu;

            Controls.Add(izgara);
            Controls.Add(baslik);
        }

        private SimpleButton Dugme(string yazi, string acilacakEkran, (Color Zemin, Color Yazi) renk, char simge)
        {
            var dugme = new SimpleButton { Text = yazi, Dock = DockStyle.Fill, Margin = new Padding(8) };
            dugme.Appearance.BackColor = renk.Zemin;
            dugme.Appearance.ForeColor = renk.Yazi;
            dugme.Appearance.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            dugme.ImageOptions.Image = SimgeCiz(simge, renk.Yazi);
            dugme.ImageOptions.ImageToTextAlignment = ImageAlignToText.TopCenter;
            dugme.ImageOptions.ImageToTextIndent = 12;
            dugme.Click += (gonderen, e) => ekranAc(acilacakEkran);
            return dugme;
        }

        // Simge yazı tipindeki bir karakteri resme çevirir.
        private static Bitmap SimgeCiz(char simge, Color renk)
        {
            var resim = new Bitmap(64, 64);
            using var cizim = Graphics.FromImage(resim);
            using var yaziTipi = new Font("Segoe MDL2 Assets", 44F, FontStyle.Regular, GraphicsUnit.Pixel);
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
