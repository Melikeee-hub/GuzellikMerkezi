using System.ComponentModel;
using System.Globalization;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace GuzellikMerkezi
{
    // Başlık + arama kutusu + tablo. Bütün liste ekranları bu sınıfı kullanır.
    [DesignerCategory("Code")]
    public class ListeEkrani : XtraUserControl
    {
        private static readonly CultureInfo Turkce = new CultureInfo("tr-TR");
        private static readonly string[] ParaSutunlari = { "Fiyat", "Toplam Ücret", "Ödenen", "Kalan Borç" };

        public ListeEkrani(string baslik, string sorgu, bool aramaGoster = true)
        {
            var tablo = new GridControl { Dock = DockStyle.Fill };
            var gorunum = new GridView(tablo);
            tablo.MainView = gorunum;

            gorunum.OptionsBehavior.Editable = false;
            gorunum.OptionsView.ShowGroupPanel = false;
            gorunum.OptionsFind.AlwaysVisible = aramaGoster;
            gorunum.OptionsFind.ShowFindButton = false;
            gorunum.OptionsFind.FindNullPrompt = "Ara...";

            // Kayıt değişmez, sadece ekrandaki görünüşü değişir
            gorunum.CustomColumnDisplayText += (gonderen, e) =>
            {
                if (e.Value is string metin && DateTime.TryParseExact(metin, "yyyy-MM-dd",
                        CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime tarih))
                    e.DisplayText = tarih.ToString("dd.MM.yyyy");
                else if (e.Value is double tutar && ParaSutunlari.Contains(e.Column.FieldName))
                    e.DisplayText = tutar.ToString("N2", Turkce) + " TL";
            };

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
