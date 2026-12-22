using DevExpress.XtraBars.Navigation;
using DevExpress.XtraEditors;

namespace GuzellikMerkezi
{
    // Ana pencere: solda menü, sağda seçilen ekran.
    public partial class Form1 : XtraForm
    {
        private readonly PanelControl icerik = new PanelControl { Dock = DockStyle.Fill };
        private readonly AccordionControl menu = new AccordionControl { Dock = DockStyle.Left, Width = 220 };

        public Form1()
        {
            InitializeComponent();
            Text = "Güzellik Merkezi";
            ClientSize = new Size(1100, 650);
            StartPosition = FormStartPosition.CenterScreen;

            // Vurgu rengi: pudra pembesi
            WindowsFormsSettings.SetAccentColor(Color.FromArgb(201, 93, 125));

            // Tabloları ilk açılışta oluşturur
            Veritabani.Hazirla();

            // Önce içerik, sonra menü eklenir; böylece içerik menüden kalan alanı doldurur
            Controls.Add(icerik);
            Controls.Add(menu);

            menu.AllowItemSelection = true;
            foreach (string ad in new[] { "Ana Sayfa", "Müşteriler", "Seanslar", "Ödemeler", "Hizmetler" })
                menu.Elements.Add(new AccordionControlElement(ElementStyle.Item) { Text = ad });

            menu.ElementClick += (gonderen, e) => EkranAc(e.Element.Text);

            menu.SelectedElement = menu.Elements[0];
            EkranAc("Ana Sayfa");
        }

        // Menüde seçilen ekranı sağ tarafa yerleştirir.
        private void EkranAc(string ad)
        {
            Control ekran = ad switch
            {
                "Müşteriler" => new ListeEkrani("Müşteriler", Sorgular.Musteriler),
                "Seanslar" => new ListeEkrani("Seanslar", Sorgular.Seanslar),
                "Ödemeler" => new ListeEkrani("Ödemeler", Sorgular.Odemeler),
                "Hizmetler" => new ListeEkrani("Hizmetler", Sorgular.Hizmetler),
                _ => new ListeEkrani("Bugünkü Seanslar", Sorgular.BugunkuSeanslar)
            };
            ekran.Dock = DockStyle.Fill;

            // Eski ekranı kapatıp bellekten siler
            foreach (Control eski in icerik.Controls.Cast<Control>().ToList())
                eski.Dispose();

            icerik.Controls.Add(ekran);
        }
    }
}
