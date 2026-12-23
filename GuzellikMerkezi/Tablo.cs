using System.Data;
using System.Globalization;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace GuzellikMerkezi
{
    // Ortak ekran parçaları: tablolar, açılır listeler ve pencere satırları buradan aynı ayarlarla üretilir.
    public static class Tablo
    {
        public static readonly CultureInfo Turkce = new CultureInfo("tr-TR");
        private static readonly string[] ParaSutunlari =
            { "Fiyat", "Toplam Ücret", "Tutar" };

        public static (GridControl Kontrol, GridView Gorunum) Olustur(bool aramaGoster)
        {
            var kontrol = new GridControl { Dock = DockStyle.Fill };
            var gorunum = new GridView(kontrol);
            kontrol.MainView = gorunum;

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
                    e.DisplayText = Para(tutar);
            };
            return (kontrol, gorunum);
        }

        // Lüks menü kartı görünümü: krem zemin, zarif başlıklar, ince altın çizgiler.
        public static void AltinCizgiliYap(GridView gorunum)
        {
            gorunum.OptionsView.ShowIndicator = false; // soldaki boş gri sütun
            gorunum.OptionsView.ShowVerticalLines = DefaultBoolean.False;
            gorunum.OptionsView.ShowHorizontalLines = DefaultBoolean.True;
            gorunum.RowHeight = 40;
            gorunum.ColumnPanelRowHeight = 44;

            Renklendir(gorunum.Appearance.Empty, Tema.Zemin);
            Renklendir(gorunum.Appearance.Row, Tema.Zemin);
            gorunum.Appearance.Row.Font = Tema.Yazi(10F);
            gorunum.Appearance.HorzLine.BackColor = Color.FromArgb(235, 217, 189);

            // Seçili satır, tablo odakta olsun olmasın aynı pudra renginde
            gorunum.OptionsSelection.EnableAppearanceFocusedCell = false;
            gorunum.FocusRectStyle = DrawFocusRectStyle.None;
            foreach (var secili in new[] { gorunum.Appearance.FocusedRow, gorunum.Appearance.SelectedRow, gorunum.Appearance.HideSelectionRow })
                Renklendir(secili, Tema.Pudra.Zemin);

            // Sütun başlıklarını kendimiz çiziyoruz: hazır tema bu renge izin vermiyor
            gorunum.OptionsCustomization.AllowFilter = false;
            gorunum.Appearance.HeaderPanel.Font = Tema.Baslik(11F);
            gorunum.Appearance.HeaderPanel.ForeColor = Tema.Koyu;
            gorunum.CustomDrawColumnHeader += (gonderen, e) =>
            {
                Rectangle alan = e.Bounds;
                e.Cache.FillRectangle(Tema.Zemin, alan);
                e.Cache.FillRectangle(Tema.Altin, new Rectangle(alan.X, alan.Bottom - 2, alan.Width, 2));
                if (e.Column != null)
                {
                    // Başlığa tıklayınca sıralama yönü okla gösterilir
                    string ok = e.Column.SortOrder == DevExpress.Data.ColumnSortOrder.Ascending ? "  ▲"
                        : e.Column.SortOrder == DevExpress.Data.ColumnSortOrder.Descending ? "  ▼" : "";
                    e.Appearance.DrawString(e.Cache, e.Column.GetCaption() + ok,
                        new Rectangle(alan.X + 8, alan.Y, alan.Width - 12, alan.Height - 2));
                }
                e.Handled = true;
            };
        }

        private static void Renklendir(AppearanceObject gorunus, Color zemin)
        {
            gorunus.BackColor = zemin;
            gorunus.ForeColor = Tema.Koyu;
        }

        // Açılır seçim listesi: sorgudaki Aciklama görünür, Anahtar seçilen değer olur.
        public static void SecimListesiYap(LookUpEdit liste, string bosYazi)
        {
            liste.Properties.ValueMember = "Anahtar";
            liste.Properties.DisplayMember = "Aciklama";
            liste.Properties.Columns.Add(new LookUpColumnInfo("Aciklama", ""));
            liste.Properties.ShowHeader = false;
            liste.Properties.ShowFooter = false;
            liste.Properties.NullText = bosYazi;
        }

        // Pencerelerde "etiket: alan" satırı ekler.
        public static void SatirEkle(TableLayoutPanel satirlar, string etiket, Control alan)
        {
            int satir = satirlar.RowCount++;
            satirlar.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            alan.Dock = DockStyle.Fill;
            satirlar.Controls.Add(new LabelControl { Text = etiket, Anchor = AnchorStyles.Left }, 0, satir);
            satirlar.Controls.Add(alan, 1, satir);
        }

        public static string Para(double tutar) => tutar.ToString("N2", Turkce) + " TL";

        // Kayıt numarası sütunlarını (MusteriId gibi) ekranda gizler; kod yine okuyabilir.
        public static DataTable NumaralariGizle(DataTable veri)
        {
            foreach (DataColumn sutun in veri.Columns)
                if (sutun.ColumnName.EndsWith("Id"))
                    sutun.ColumnMapping = MappingType.Hidden;
            return veri;
        }
    }
}
