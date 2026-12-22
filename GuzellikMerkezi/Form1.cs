using DevExpress.Utils;
using DevExpress.XtraEditors;

namespace GuzellikMerkezi
{
    // Ana pencere: ana sayfadaki düğmelerle ekranlar arasında geçiş yapar.
    public partial class Form1 : XtraForm
    {
        private readonly PanelControl icerik = new PanelControl { Dock = DockStyle.Fill };
        private readonly PanelControl ustCubuk = new PanelControl { Dock = DockStyle.Top, Height = 52 };

        public Form1()
        {
            InitializeComponent();
            Text = "Güzellik Merkezi";
            ClientSize = new Size(1200, 720);
            StartPosition = FormStartPosition.CenterScreen;

            // Vurgu rengi (seçili satır, arama kutusu gibi yerler)
            WindowsFormsSettings.SetAccentColor(Tema.Ana);
            // Düğme yazılarında bizim verdiğimiz renk kullanılsın
            WindowsFormsSettings.AutoCorrectForeColor = DefaultBoolean.False;

            // Tabloları ilk açılışta oluşturur
            Veritabani.Hazirla();

            // Ana sayfa dışındaki ekranlarda görünen geri düğmesi
            var geri = new SimpleButton { Text = "‹  Ana Sayfa", Location = new Point(10, 9), Size = new Size(130, 34) };
            geri.Click += (gonderen, e) => EkranAc("Ana Sayfa");
            ustCubuk.Controls.Add(geri);

            Controls.Add(icerik);
            Controls.Add(ustCubuk);

            EkranAc("Ana Sayfa");
        }

        // İstenen ekranı pencereye yerleştirir.
        private void EkranAc(string ad)
        {
            // Randevu ayrı bir pencerede girilir; kaydedilince seans listesi açılır
            if (ad == "Yeni Randevu")
            {
                using var form = new RandevuFormu();
                if (form.ShowDialog(this) != DialogResult.OK) return;
                ad = "Seanslar";
            }

            Control ekran = ad switch
            {
                "Müşteriler" => new MusteriEkrani(),
                "Seanslar" => new ListeEkrani("Seanslar", Sorgular.Seanslar),
                "Ödemeler" => new OdemeEkrani(),
                "Hizmetler" => new ListeEkrani("Hizmetler", Sorgular.Hizmetler),
                // BeginInvoke: basılan düğme işini bitirsin, ekran ondan sonra değişsin
                _ => new AnaSayfa(secilen => BeginInvoke(() => EkranAc(secilen)))
            };
            ekran.Dock = DockStyle.Fill;
            ustCubuk.Visible = ekran is not AnaSayfa;

            // Eski ekranı kapatıp bellekten siler
            foreach (Control eski in icerik.Controls.Cast<Control>().ToList())
                eski.Dispose();

            icerik.Controls.Add(ekran);
        }
    }
}
