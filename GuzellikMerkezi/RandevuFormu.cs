using System.ComponentModel;
using System.Data;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace GuzellikMerkezi
{
    // Randevu ekleme ve düzenleme penceresi. Düzenlemede müşteri yerine durum sorulur.
    [DesignerCategory("Code")]
    public class RandevuFormu : XtraForm
    {
        private readonly LookUpEdit musteri = new LookUpEdit();
        private readonly LookUpEdit islem = new LookUpEdit();
        private readonly DateEdit tarih = new DateEdit();
        private readonly ComboBoxEdit saat = new ComboBoxEdit();
        private readonly ComboBoxEdit durum = new ComboBoxEdit();
        private readonly RandevuDeposu depo = new RandevuDeposu();
        private readonly Randevu? eski; // yeni randevuda null

        // Kaydedilen gün; Randevu ekranı kayıttan sonra bu güne gider
        public DateTime Zaman { get; private set; }

        // Yeni randevu
        public RandevuFormu(DateTime gun) : this(null, "Randevu Ekle")
        {
            tarih.DateTime = gun < DateTime.Today ? DateTime.Today : gun;
        }

        // Yazarak ekleme: anlaşılan bilgiler dolu gelir, eksikleri kullanıcı tamamlar
        public RandevuFormu(DateTime gun, RandevuIstegi istek) : this(istek.Gun ?? gun)
        {
            if (istek.MusteriId != null)
            {
                musteri.EditValue = istek.MusteriId.Value;
                IslemleriYukle();
                islem.EditValue = istek.PaketId is long paket ? paket : null;
            }
            if (istek.Saat != null) saat.EditValue = istek.Saat;
        }

        // Düzenleme: eski gün, saat ve durum dolu gelir
        public RandevuFormu(Randevu randevu) : this(randevu, randevu.Musteri + " - Düzenle")
        {
            tarih.DateTime = randevu.Zaman.Date;
            string eskiSaat = $"{randevu.Zaman.Hour:00}:{randevu.Zaman.Minute:00}";
            if (!saat.Properties.Items.Contains(eskiSaat)) saat.Properties.Items.Insert(0, eskiSaat);
            saat.EditValue = eskiSaat;
            durum.EditValue = randevu.Durum.ToString();
        }

        private RandevuFormu(Randevu? eski, string baslik)
        {
            this.eski = eski;
            bool yeni = eski == null;
            Text = baslik;
            ClientSize = new Size(480, yeni ? 260 : 216);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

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
            if (!yeni)
            {
                foreach (string secenek in Enum.GetNames<RandevuDurumu>()) durum.Properties.Items.Add(secenek);
                durum.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
                Tablo.SatirEkle(satirlar, "Durum", durum);
            }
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
            if (eski == null && !SecimTamam()) return;
            if (saat.Text == "") { Uyar("Saat seçin."); return; }

            var randevu = new Randevu
            {
                Id = eski?.Id ?? 0,
                PaketId = eski?.PaketId ?? Convert.ToInt64(islem.EditValue),
                Zaman = tarih.DateTime.Date + TimeSpan.Parse(saat.Text),
                Durum = eski == null ? RandevuDurumu.Bekliyor : Enum.Parse<RandevuDurumu>(durum.Text)
            };
            try
            {
                depo.Denetle(randevu); // kural hatası varsa "saat dolu" sorusundan önce söylensin
                if (randevu.Durum == RandevuDurumu.Bekliyor && depo.AyniSaatteKimVar(randevu) is string kisi
                    && !Onay($"Bu saatte {kisi} var. Yine de kaydedilsin mi?")) return;
                depo.Kaydet(randevu);
                Zaman = randevu.Zaman;
                DialogResult = DialogResult.OK;
            }
            catch (KuralHatasi hata)
            {
                Uyar(hata.Message);
            }
        }

        private bool SecimTamam()
        {
            if (musteri.EditValue is null or DBNull) { Uyar("Müşteri seçin."); return false; }
            if (islem.EditValue is null or DBNull)
            { Uyar("İşlem seçin.\nKalan seansı yoksa Müşteriler ekranından İşlem Ekle'ye basın."); return false; }
            return true;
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
