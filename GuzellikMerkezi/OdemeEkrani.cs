using System.ComponentModel;
using System.Data;
using System.Globalization;

namespace GuzellikMerkezi
{
    // Her satır bir satış, her taksit ayrı bir kutu. Yeşil: ödendi, sarı: eksik ödendi, turuncu: ödenmedi.
    [DesignerCategory("Code")]
    public class OdemeEkrani : ListeEkrani
    {
        private const string TaksitSonu = ". Taksit";

        public OdemeEkrani() : base("Ödemeler")
        {
            gorunum.RowHeight = 40;
            // Seçili satırın rengi taksit kutularının rengini örtmesin
            gorunum.OptionsSelection.EnableAppearanceFocusedRow = false;
            gorunum.OptionsSelection.EnableAppearanceFocusedCell = false;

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
                if (satir == null || satir[e.Column.FieldName] is not string yazi || yazi.EndsWith("Ödendi")) return;
                int no = int.Parse(e.Column.FieldName.Replace(TaksitSonu, ""));
                // Tablo tıklamayı bitirsin, liste ondan sonra yenilensin
                BeginInvoke(() => TaksitOde(satir, no));
            };

            DugmeEkle("Son Ödemeyi Geri Al", 170, SonOdemeyiGeriAl);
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

        // Tıklanan taksit için tutar sorar. Eksik getirilirse kalanı aynı taksitte bekler.
        private void TaksitOde(DataRow satis, int no)
        {
            decimal odenen = Convert.ToDecimal(Veritabani.TekDeger(
                "SELECT COALESCE(SUM(Tutar), 0) FROM Odemeler WHERE PaketId = $paket AND TaksitNo = $no",
                ("$paket", satis["PaketId"]), ("$no", no)));
            decimal taksitKalan = Taksitleri(satis)[no - 1] - odenen;
            decimal toplamKalan = Convert.ToDecimal(satis["Toplam Ücret"]) - Convert.ToDecimal(satis["OdenenId"]);

            using var form = new OdemeFormu($"{satis["Müşteri"]}", $"{satis["Aldığı İşlem"]} - {no}. taksit", taksitKalan, toplamKalan);
            if (form.ShowDialog(this) != DialogResult.OK) return;

            Veritabani.Calistir("INSERT INTO Odemeler (PaketId, Tutar, TaksitNo) VALUES ($paket, $tutar, $no)",
                ("$paket", satis["PaketId"]), ("$tutar", (double)form.Tutar), ("$no", no));
            Yenile();
        }

        // Yanlış girilen ödemeyi düzeltmek için: seçili satırın en son ödemesini siler.
        private void SonOdemeyiGeriAl()
        {
            DataRow? satis = gorunum.GetFocusedDataRow();
            if (satis == null) { Uyar("Önce listeden bir müşteri seçin."); return; }

            DataTable son = Veritabani.Listele(Sorgular.SonOdeme, ("$paket", satis["PaketId"]));
            if (son.Rows.Count == 0) { Uyar("Bu satışta alınmış ödeme yok."); return; }

            DataRow odeme = son.Rows[0];
            string tarih = DateTime.Parse((string)odeme["Tarih"]).ToString("dd.MM.yyyy");
            if (!Onay($"{satis["Müşteri"]}\n{satis["Aldığı İşlem"]}\n\n{tarih} tarihli, {odeme["TaksitNo"]}. taksite ait "
                    + $"{Tablo.Para(Convert.ToDouble(odeme["Tutar"]))} ödeme silinsin mi?")) return;

            Veritabani.Calistir("DELETE FROM Odemeler WHERE OdemeId = $odeme", ("$odeme", odeme["OdemeId"]));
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
