using System.ComponentModel;
using DevExpress.XtraEditors;

namespace GuzellikMerkezi
{
    // Başlık + arama kutusu + tablo. Basit liste ekranları bu sınıfı kullanır.
    [DesignerCategory("Code")]
    public class ListeEkrani : XtraUserControl
    {
        public ListeEkrani(string baslik, string sorgu)
        {
            var (tablo, _) = Tablo.Olustur(aramaGoster: true);

            var ustBaslik = new LabelControl
            {
                Text = baslik,
                Dock = DockStyle.Top,
                AutoSizeMode = LabelAutoSizeMode.None,
                Height = 50,
                Padding = new Padding(12, 0, 0, 0)
            };
            ustBaslik.Appearance.Font = new Font("Segoe UI", 16F, FontStyle.Bold);

            Controls.Add(tablo);
            Controls.Add(ustBaslik);

            tablo.DataSource = Veritabani.Listele(sorgu);
        }
    }
}
