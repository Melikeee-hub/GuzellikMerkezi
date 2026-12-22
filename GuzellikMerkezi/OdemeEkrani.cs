using System.ComponentModel;
using System.Data;
using System.Globalization;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace GuzellikMerkezi
{
    // Her satır bir satış; her taksit ayrı bir kutu. Ödenen kutuda "Ödendi" yazar.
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
                var renk = yazi.EndsWith("Ödendi") ? Tema.Yesil : Tema.Seftali;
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
                int odenen = Taksit.OdenenSayisi(taksitler, Convert.ToDecimal(satis["OdenenId"]));
                DateTime ilkAy = DateTime.ParseExact((string)satis["SatisId"], "yyyy-MM-dd", CultureInfo.InvariantCulture);

                for (int i = 0; i < taksitler.Length; i++)
                {
                    string ay = ilkAy.AddMonths(i).ToString("MMMM", Tablo.Turkce);
                    satis[(i + 1) + TaksitSonu] = ay + ": " + (i < odenen ? "Ödendi" : Tablo.Para((double)taksitler[i]));
                }
            }
            return Tablo.NumaralariGizle(satislar);
        }

        private void TaksitOde(DataRow satis, int no)
        {
            decimal[] taksitler = Taksit.Bol(Convert.ToDecimal(satis["Toplam Ücret"]), Convert.ToInt32(satis["Taksit Sayısı"]));
            decimal odenen = Convert.ToDecimal(satis["OdenenId"]);
            int sira = Taksit.OdenenSayisi(taksitler, odenen) + 1;
            if (no != sira)
            {
                XtraMessageBox.Show(this, $"Önce {sira}. taksit ödenmeli.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal tutar = Taksit.Siradaki(taksitler, odenen);
            if (XtraMessageBox.Show(this, $"{satis["Müşteri"]} {no}. taksiti ödedi mi?\nTutar: {Tablo.Para((double)tutar)}",
                    "Ödeme", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            Veritabani.Calistir("INSERT INTO Odemeler (PaketId, Tutar) VALUES ($paket, $tutar)",
                ("$paket", satis["PaketId"]), ("$tutar", (double)tutar));
            tablo.DataSource = VeriHazirla();
        }
    }
}
