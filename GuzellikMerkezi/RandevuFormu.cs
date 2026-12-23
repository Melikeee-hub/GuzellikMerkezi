using System.ComponentModel;
using System.Data;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace GuzellikMerkezi
{
    // Randevu ekleme penceresi. Ertelemede müşteri belli olduğu için sadece gün ve saat sorar.
    [DesignerCategory("Code")]
    public class RandevuFormu : XtraForm
    {
        private readonly LookUpEdit musteri = new LookUpEdit();
        private readonly LookUpEdit islem = new LookUpEdit();
        private readonly DateEdit tarih = new DateEdit();
        private readonly ComboBoxEdit saat = new ComboBoxEdit();
        private readonly long ertelenenSeans; // yeni randevuda 0

        public DateTime Zaman { get; private set; }

        // Yeni randevu
        public RandevuFormu(DateTime gun) : this(0, "Randevu Ekle", gun) { }

        // Erteleme
        public RandevuFormu(long ertelenenSeans, string baslik) : this(ertelenenSeans, baslik, DateTime.Today) { }

        private RandevuFormu(long ertelenenSeans, string baslik, DateTime gun)
        {
            this.ertelenenSeans = ertelenenSeans;
            bool yeni = ertelenenSeans == 0;
            Text = baslik;
            ClientSize = new Size(480, yeni ? 260 : 172);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            tarih.DateTime = gun < DateTime.Today ? DateTime.Today : gun;
            // 09:00 - 19:30 arası yarım saatlik seçenekler
            for (int dakika = 9 * 60; dakika < 20 * 60; dakika += 30)
                saat.Properties.Items.Add($"{dakika / 60:00}:{dakika % 60:00}");
            saat.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;

            var satirlar = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(16), BackColor = Tema.Zemin };
            satirlar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80F));
            satirlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            if (yeni)
            {
                Tablo.SecimListesiYap(musteri, "Müşteri seçin");
                Tablo.SecimListesiYap(islem, "Önce müşteri seçin");
                musteri.Properties.DataSource = Veritabani.Listele(Sorgular.MusteriSecimi);
                musteri.EditValueChanged += (gonderen, e) => IslemleriYukle();
                Tablo.SatirEkle(satirlar, "Müşteri", musteri);
                Tablo.SatirEkle(satirlar, "İşlem", islem);
            }
            Tablo.SatirEkle(satirlar, "Gün", tarih);
            Tablo.SatirEkle(satirlar, "Saat", saat);
            Tablo.SatirEkle(satirlar, "", Dugme("Kaydet", Kaydet));
            Controls.Add(satirlar);
        }

        // Seçilen müşterinin satın aldığı ve seansı kalan işlemler
        private void IslemleriYukle()
        {
            DataTable liste = Veritabani.Listele(Sorgular.PaketSecimi, ("$musteri", musteri.EditValue));
            islem.Properties.DataSource = liste;
            islem.Properties.NullText = liste.Rows.Count == 0 ? "Kalan seansı yok" : "İşlem seçin";
            islem.EditValue = liste.Rows.Count == 1 ? liste.Rows[0]["Anahtar"] : null; // tek işlem varsa seçili gelsin
        }

        private void Kaydet()
        {
            bool yeni = ertelenenSeans == 0;
            if (yeni && !SecimTamam()) return;
            if (saat.Text == "") { Uyar("Saat seçin."); return; }
            Zaman = tarih.DateTime.Date + TimeSpan.Parse(saat.Text);
            // Bugünün geçmiş saati seçilebilir: habersiz gelen müşteri de böyle kaydedilir
            if (Zaman.Date < DateTime.Today) { Uyar("Geçmiş bir güne randevu verilemez."); return; }
            if (yeni && !BosSeansVar()) return;

            object? dolu = Veritabani.TekDeger(Sorgular.SaatDoluMu, ("$tarih", Zaman.ToString("yyyy-MM-dd")),
                ("$saat", saat.Text), ("$seans", ertelenenSeans));
            if (dolu is string kisi && !Onay($"Bu saatte {kisi} var. Yine de kaydedilsin mi?")) return;

            if (yeni) SeansIslemleri.Ekle(islem.EditValue, Zaman);
            DialogResult = DialogResult.OK;
        }

        private bool SecimTamam()
        {
            if (musteri.EditValue is null or DBNull) { Uyar("Müşteri seçin."); return false; }
            if (islem.EditValue is null or DBNull)
            { Uyar("İşlem seçin.\nKalan seansı yoksa Müşteriler ekranından İşlem Ekle'ye basın."); return false; }
            return true;
        }

        private bool BosSeansVar()
        {
            if (Convert.ToInt64(Veritabani.TekDeger(Sorgular.BosSeans, ("$paket", islem.EditValue))) > 0) return true;
            Uyar("Kalan bütün seansları için zaten randevu verilmiş.");
            return false;
        }

        private void Uyar(string mesaj) =>
            XtraMessageBox.Show(this, mesaj, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        private bool Onay(string soru) =>
            XtraMessageBox.Show(this, soru, "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

        private static SimpleButton Dugme(string yazi, Action tiklaninca)
        {
            var dugme = new SimpleButton { Text = yazi };
            Tema.Boya(dugme, Tema.Gul);
            dugme.Click += (gonderen, e) => tiklaninca();
            return dugme;
        }
    }
}
