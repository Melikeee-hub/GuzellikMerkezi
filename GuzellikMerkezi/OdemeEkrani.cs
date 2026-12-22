using System.ComponentModel;
using System.Data;
using System.Globalization;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace GuzellikMerkezi
{
    // Her satır bir satış, her taksit ayrı bir kutu. Yeşil: ödendi, sarı: eksik ödendi, turuncu: ödenmedi.
    [DesignerCategory("Code")]
    public class OdemeEkrani : XtraUserControl
    {
        private const string TaksitSonu = ". Taksit";
        private readonly GridControl tablo;
        private readonly GridView gorunum;

        public OdemeEkrani()
        {
            (tablo, gorunum) = Tablo.Olustur(aramaGoster: true);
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

            var baslik = new LabelControl
            {
                Text = "Ödemeler",
                Dock = DockStyle.Top,
                AutoSizeMode = LabelAutoSizeMode.None,
                Height = 50,
                Padding = new Padding(12, 0, 0, 0)
            };
            baslik.Appearance.Font = new Font("Segoe UI", 16F, FontStyle.Bold);

            Controls.Add(tablo);
            Controls.Add(baslik);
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

        // Satışları okur, her taksit için bir sütun ekler.
        private static DataTable VeriHazirla()
        {
            DataTable satislar = Veritabani.Listele(Sorgular.Odemeler);
            int enCok = satislar.Rows.Cast<DataRow>().Select(s => Convert.ToInt32(s["Taksit Sayısı"])).DefaultIfEmpty(1).Max();
            for (int i = 1; i <= enCok; i++)
                satislar.Columns.Add(i + TaksitSonu, typeof(string));

            foreach (DataRow satis in satislar.Rows)
            {
                decimal[] taksitler = Taksit.Bol(Convert.ToDecimal(satis["Toplam Ücret"]), Convert.ToInt32(satis["Taksit Sayısı"]));
                decimal odenen = Convert.ToDecimal(satis["OdenenId"]);
                DateTime ilkAy = DateTime.ParseExact((string)satis["SatisId"], "yyyy-MM-dd", CultureInfo.InvariantCulture);

                for (int i = 0; i < taksitler.Length; i++)
                {
                    string ay = ilkAy.AddMonths(i).ToString("MMMM", Tablo.Turkce);
                    decimal kalan = Taksit.Kalan(taksitler, odenen, i + 1);
                    satis[(i + 1) + TaksitSonu] = ay + ": " + (kalan == 0 ? "Ödendi"
                        : Tablo.Para((double)kalan) + (kalan < taksitler[i] ? " kaldı" : ""));
                }
            }
            return Tablo.NumaralariGizle(satislar);
        }

        // Tıklanan taksit için tutar sorar. Getirilen para eksik de olabilir, fazla da.
        private void TaksitOde(DataRow satis, int no)
        {
            decimal toplam = Convert.ToDecimal(satis["Toplam Ücret"]);
            decimal odenen = Convert.ToDecimal(satis["OdenenId"]);
            decimal[] taksitler = Taksit.Bol(toplam, Convert.ToInt32(satis["Taksit Sayısı"]));

            using var form = new OdemeFormu($"{satis["Müşteri"]}", $"{satis["Aldığı İşlem"]}",
                Taksit.Borc(taksitler, odenen, no), toplam - odenen);
            if (form.ShowDialog(this) != DialogResult.OK) return;

            Veritabani.Calistir("INSERT INTO Odemeler (PaketId, Tutar) VALUES ($paket, $tutar)",
                ("$paket", satis["PaketId"]), ("$tutar", (double)form.Tutar));
            tablo.DataSource = VeriHazirla();
        }
    }
}
