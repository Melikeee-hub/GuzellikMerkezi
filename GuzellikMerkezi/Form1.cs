using DevExpress.Utils;
using DevExpress.XtraEditors;

namespace GuzellikMerkezi
{
    // Ana pencere: ince altın çerçevenin içinde ekranlar arasında geçiş yapar.
    public partial class Form1 : XtraForm
    {
        private readonly Panel icerik = new Panel { Dock = DockStyle.Fill, BackColor = Tema.Zemin };
        private readonly Panel ustCubuk = new Panel { Dock = DockStyle.Top, Height = 48, BackColor = Tema.Zemin };

        public Form1()
        {
            InitializeComponent();
            Text = "Işıltı Güzellik Merkezi";
            // Pencerenin köşesindeki ve görev çubuğundaki amblem
            if (FotografPaneli.Oku("amblem.png") is Bitmap amblem) Icon = Icon.FromHandle(amblem.GetHicon());
            ClientSize = new Size(1200, 720);
            StartPosition = FormStartPosition.CenterScreen;

            // Vurgu rengi (seçili satır, arama kutusu gibi yerler)
            WindowsFormsSettings.SetAccentColor(Tema.Ana);
            // Düğme yazılarında bizim verdiğimiz renk kullanılsın
            WindowsFormsSettings.AutoCorrectForeColor = DefaultBoolean.False;

            // Tabloları ilk açılışta oluşturur
            Veritabani.Hazirla();

            // Ana sayfa dışındaki ekranlarda görünen geri düğmesi
            var geri = new SimpleButton { Text = "‹  Ana Sayfa", Location = new Point(12, 10), Size = new Size(130, 34) };
            Tema.Boya(geri, Tema.Pudra);
            geri.Click += (gonderen, e) => EkranAc("Ana Sayfa");
            ustCubuk.Controls.Add(geri);

            // Çerçeve: krem boşluk > 1 piksel altın > krem iç alan
            var ic = new Panel { Dock = DockStyle.Fill, BackColor = Tema.Zemin };
            ic.Controls.Add(icerik);
            ic.Controls.Add(ustCubuk);
            var altin = new Panel { Dock = DockStyle.Fill, BackColor = Tema.Altin, Padding = new Padding(1) };
            altin.Controls.Add(ic);
            var dis = new Panel { Dock = DockStyle.Fill, BackColor = Tema.Zemin, Padding = new Padding(12) };
            dis.Controls.Add(altin);
            Controls.Add(dis);

            EkranAc("Ana Sayfa");
        }

        // İstenen ekranı pencereye yerleştirir.
        private void EkranAc(string ad)
        {
            Veritabani.Calistir(Sorgular.GelmeyenleriIsaretle);

            Control ekran = ad switch
            {
                "Müşteriler" => new MusteriEkrani(),
                "Randevu" => new RandevuEkrani(),
                "Ödemeler" => new OdemeEkrani(),
                "Hizmetler" => new HizmetEkrani(),
                // BeginInvoke: basılan düğme işini bitirsin, ekran ondan sonra değişsin
                _ => new AnaSayfa(secilen => BeginInvoke(() => EkranAc(secilen)))
            };
            ekran.Dock = DockStyle.Fill;
            ekran.BackColor = Tema.Zemin;
            ustCubuk.Visible = ekran is not AnaSayfa;

            // Eski ekranı kapatıp bellekten siler
            foreach (Control eski in icerik.Controls.Cast<Control>().ToList())
                eski.Dispose();

            icerik.Controls.Add(ekran);
        }
    }
}
