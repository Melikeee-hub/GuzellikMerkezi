using System.ComponentModel;
using DevExpress.Utils;
using DevExpress.XtraEditors;

namespace GuzellikMerkezi
{
    // Açılış ekranı: solda hareketli amblem, sağda merkezin adı ve dört düğme.
    // Köşedeki yuvarlak düğme sağ yarıda yapay zekâ asistanını açar.
    [DesignerCategory("Code")]
    public class AnaSayfa : XtraUserControl
    {
        private readonly Action<string> ekranAc;
        private readonly Panel sagYari = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0), BackColor = Tema.Zemin };
        private readonly TableLayoutPanel dugmeler;
        private readonly PictureBox asistanDugmesi = new PictureBox
        {
            Image = FotografPaneli.Oku("asistan.png"), SizeMode = PictureBoxSizeMode.Zoom,
            Size = new Size(56, 56), BackColor = Tema.Zemin, Cursor = Cursors.Hand
        };
        private SohbetEkrani? sohbet; // ilk açılışta oluşturulur, geri dönülünce yazışma kaybolmaz

        public AnaSayfa(Action<string> ekranAc)
        {
            this.ekranAc = ekranAc;

            // Sol yarı görsel, ortada ince altın çizgi, sağ yarı düğmeler
            var bolumler = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1, BackColor = Tema.Zemin };
            bolumler.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            bolumler.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 1F));
            bolumler.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            bolumler.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            bolumler.Controls.Add(new FotografPaneli("ana_sayfa.jpg", "animasyon.zip")
                { Dock = DockStyle.Fill, Margin = new Padding(0), BackColor = Tema.Pudra.Zemin }, 0, 0);
            bolumler.Controls.Add(new Panel { Dock = DockStyle.Fill, Margin = new Padding(0), BackColor = Tema.Altin }, 1, 0);
            dugmeler = SagBolum();
            sagYari.Controls.Add(asistanDugmesi); // önce eklenen önde durur
            sagYari.Controls.Add(dugmeler);
            sagYari.SizeChanged += (gonderen, e) =>
                asistanDugmesi.Location = new Point(sagYari.Width - 56 - 10, sagYari.Height - 56 - 10);
            asistanDugmesi.Click += (gonderen, e) => SohbetGoster(true);
            bolumler.Controls.Add(sagYari, 2, 0);
            Controls.Add(bolumler);
        }

        // Sağ yarıda ya düğmeler ya da sohbet görünür.
        private void SohbetGoster(bool ac)
        {
            if (sohbet == null)
            {
                sohbet = new SohbetEkrani(() => SohbetGoster(false)) { Dock = DockStyle.Fill };
                sagYari.Controls.Add(sohbet);
            }
            sohbet.Visible = ac;
            dugmeler.Visible = asistanDugmesi.Visible = !ac;
        }

        private TableLayoutPanel SagBolum()
        {
            var sag = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 1, Margin = new Padding(0), Padding = new Padding(70, 0, 70, 0), BackColor = Tema.Zemin
            };
            sag.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            Bosluk(sag);
            SatirEkle(sag, new PictureBox { Image = FotografPaneli.Oku("amblem.png"), SizeMode = PictureBoxSizeMode.Zoom }, 116F, 4);
            SatirEkle(sag, OrtaYazi("Işıltı", Tema.Baslik(30F)), 58F, 0);
            SatirEkle(sag, OrtaYazi("Güzellik Merkezi", Tema.Baslik(14F)), 34F, 0);
            SatirEkle(sag, new Panel { BackColor = Tema.Altin }, 27F, 13); // 27 - 13 - 13 = 1 piksellik çizgi

            // Sondaki kod, Windows'un simge yazı tipindeki resmin numarasıdır
            SatirEkle(sag, Dugme("Müşteriler", '\uE716'), 74F, 6);
            SatirEkle(sag, Dugme("Randevu", '\uE787'), 74F, 6);
            SatirEkle(sag, Dugme("Ödemeler", '\uE8C7'), 74F, 6);
            SatirEkle(sag, Dugme("Hizmetler", '\uE734'), 74F, 6);
            Bosluk(sag);
            return sag;
        }

        private static void SatirEkle(TableLayoutPanel panel, Control icerik, float yukseklik, int dikeyBosluk)
        {
            int satir = panel.RowCount++;
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, yukseklik));
            icerik.Dock = DockStyle.Fill;
            icerik.Margin = new Padding(0, dikeyBosluk, 0, dikeyBosluk);
            panel.Controls.Add(icerik, 0, satir);
        }

        // Üstte ve altta eşit boşluk bırakır, içerik dikeyde ortada durur.
        private static void Bosluk(TableLayoutPanel panel)
        {
            panel.RowCount++;
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        }

        private static LabelControl OrtaYazi(string yazi, Font yaziTipi)
        {
            var etiket = new LabelControl { Text = yazi, AutoSizeMode = LabelAutoSizeMode.None };
            etiket.Appearance.Font = yaziTipi;
            etiket.Appearance.ForeColor = Tema.Koyu;
            etiket.Appearance.TextOptions.HAlignment = HorzAlignment.Center;
            return etiket;
        }

        private SimpleButton Dugme(string ad, char simge)
        {
            var dugme = new SimpleButton { Text = ad };
            Tema.Boya(dugme, Tema.Pudra);
            dugme.Appearance.Font = Tema.Baslik(15F);
            dugme.ImageOptions.Image = SimgeCiz(simge, Tema.Simge);
            dugme.ImageOptions.ImageToTextAlignment = ImageAlignToText.LeftCenter;
            dugme.ImageOptions.ImageToTextIndent = 14;
            dugme.Click += (gonderen, e) => ekranAc(ad);
            return dugme;
        }

        // Simge yazı tipindeki bir karakteri resme çevirir.
        private static Bitmap SimgeCiz(char simge, Color renk)
        {
            var resim = new Bitmap(32, 32);
            using var cizim = Graphics.FromImage(resim);
            using var yaziTipi = new Font("Segoe MDL2 Assets", 25F, FontStyle.Regular, GraphicsUnit.Pixel);
            using var firca = new SolidBrush(renk);
            using var orta = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };
            cizim.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
            cizim.DrawString(simge.ToString(), yaziTipi, firca, new RectangleF(0, 0, 32, 32), orta);
            return resim;
        }
    }
}
