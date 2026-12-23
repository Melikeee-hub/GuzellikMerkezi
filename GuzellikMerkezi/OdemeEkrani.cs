using System.ComponentModel;
using System.Data;
using System.Globalization;
using DevExpress.Utils;

namespace GuzellikMerkezi
{
    // Her satır bir satış, her taksit ayrı bir kutu. Yeşil: ödendi, sarı: eksik ödendi, turuncu: ödenmedi.
    [DesignerCategory("Code")]
    public class OdemeEkrani : ListeEkrani
    {
        private const string TaksitSonu = ". Taksit";

        public OdemeEkrani() : base("Ödemeler")
        {
            AltinCizgiliYap();
            // Yan yana aynı renkteki taksit kutuları birbirine karışmasın diye aralarında krem çizgi
            gorunum.OptionsView.ShowVerticalLines = DefaultBoolean.True;
            gorunum.Appearance.VertLine.BackColor = Tema.Zemin;
            // Seçili satırın rengi taksit kutularının rengini örtmesin
            gorunum.OptionsSelection.EnableAppearanceFocusedRow = false;
            gorunum.OptionsSelection.EnableAppearanceHideSelection = false;

            gorunum.RowCellStyle += (gonderen, e) =>
            {
                if (!e.Column.FieldName.EndsWith(TaksitSonu)) return;
                string yazi = gorunum.GetRowCellValue(e.RowHandle, e.Column) as string ?? "";
                if (yazi == "") return;
                var renk = yazi.EndsWith("Ödendi") ? Tema.Yesil : yazi.EndsWith("kaldı") ? Tema.Sari : Tema.Seftali;
                e.Appearance.BackColor = renk.Zemin;
                e.Appearance.ForeColor = renk.Yazi;
            };

            gorunum.RowCellClick += (gonderen, e) =>
            {
                if (e.Button != MouseButtons.Left || !e.Column.FieldName.EndsWith(TaksitSonu)) return;
                DataRow? satir = gorunum.GetDataRow(e.RowHandle);
                if (satir == null || satir[e.Column.FieldName] is not string) return;
                int no = int.Parse(e.Column.FieldName.Replace(TaksitSonu, ""));
                // Tablo tıklamayı bitirsin, liste ondan sonra yenilensin
                BeginInvoke(() => TaksitAc(satir, no));
            };

            tablo.DataSource = VeriHazirla();
        }

        // Çok taksit varsa sütunlar sıkışmasın, yana kaydırılsın
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (gorunum.Columns.Count <= 8) return;
            gorunum.OptionsView.ColumnAutoWidth = false;
            gorunum.BestFitColumns();
        }

        // Satışları okur, her taksit için bir sütun ekler. Her ödeme sadece kendi taksitinden düşer.
        private static DataTable VeriHazirla()
        {
            DataTable satislar = Veritabani.Listele(Sorgular.Odemeler);
            int enCok = satislar.Rows.Cast<DataRow>().Select(s => Convert.ToInt32(s["Taksit Sayısı"])).DefaultIfEmpty(1).Max();
            for (int i = 1; i <= enCok; i++)
                satislar.Columns.Add(i + TaksitSonu, typeof(string));

            var odenenler = Veritabani.Listele(Sorgular.TaksitOdemeleri).Rows.Cast<DataRow>().ToDictionary(
                o => (Convert.ToInt64(o["PaketId"]), Convert.ToInt32(o["TaksitNo"])), o => Convert.ToDecimal(o["Odenen"]));

            foreach (DataRow satis in satislar.Rows)
            {
                decimal[] taksitler = Taksitleri(satis);
                DateTime ilkAy = DateTime.ParseExact((string)satis["SatisId"], "yyyy-MM-dd", CultureInfo.InvariantCulture);

                for (int no = 1; no <= taksitler.Length; no++)
                {
                    decimal taksit = taksitler[no - 1];
                    decimal odenen = odenenler.GetValueOrDefault((Convert.ToInt64(satis["PaketId"]), no));
                    string ay = ilkAy.AddMonths(no - 1).ToString("MMMM", Tablo.Turkce);

                    satis[no + TaksitSonu] = ay + ": " + (odenen >= taksit ? "Ödendi"
                        : odenen > 0 ? Tablo.Para((double)(taksit - odenen)) + " kaldı"
                        : Tablo.Para((double)taksit));
                }
            }
            return Tablo.NumaralariGizle(satislar);
        }

        private static decimal[] Taksitleri(DataRow satis) =>
            Taksit.Bol(Convert.ToDecimal(satis["Toplam Ücret"]), Convert.ToInt32(satis["Taksit Sayısı"]));

        // Taksit penceresini açar: ödeme girme ve yanlış ödemeyi silme orada yapılır.
        private void TaksitAc(DataRow satis, int no)
        {
            using var form = new OdemeFormu(satis["PaketId"], no, $"{satis["Müşteri"]}",
                $"{satis["Aldığı İşlem"]}", Taksitleri(satis)[no - 1]);
            form.ShowDialog(this);
            Yenile();
        }

        private void Yenile()
        {
            int satir = gorunum.FocusedRowHandle;
            tablo.DataSource = VeriHazirla();
            gorunum.FocusedRowHandle = satir;
        }
    }
}
