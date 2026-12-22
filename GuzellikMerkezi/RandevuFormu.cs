using System.ComponentModel;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace GuzellikMerkezi
{
    // Telefonla alınan randevuyu veya randevusuz gelen müşteriyi kaydeden pencere.
    [DesignerCategory("Code")]
    public class RandevuFormu : XtraForm
    {
        private readonly CheckEdit simdiGeldi = new CheckEdit { Text = "Müşteri şu an burada (randevusuz geldi)" };
        private readonly CheckEdit yeniMusteri = new CheckEdit { Text = "İlk kez geliyor (yeni müşteri)" };
        private readonly LookUpEdit musteri = new LookUpEdit();
        private readonly TextEdit ad = new TextEdit();
        private readonly TextEdit soyad = new TextEdit();
        private readonly TextEdit telefon = new TextEdit();
        private readonly LookUpEdit hizmet = new LookUpEdit();
        private readonly ComboBoxEdit taksit = new ComboBoxEdit();
        private readonly DateEdit tarih = new DateEdit();
        private readonly ComboBoxEdit saat = new ComboBoxEdit();

        public RandevuFormu()
        {
            Text = "Yeni Randevu";
            ClientSize = new Size(560, 530);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            ListeAyarla(musteri, "Müşteri seçin");
            ListeAyarla(hizmet, "Hizmet seçin");
            musteri.Properties.DataSource = Veritabani.Listele(Sorgular.MusteriSecimi);
            tarih.DateTime = DateTime.Today;

            // 09:00 - 19:30 arası yarım saatlik seçenekler
            for (int dakika = 9 * 60; dakika < 20 * 60; dakika += 30)
                saat.Properties.Items.Add($"{dakika / 60:00}:{dakika % 60:00}");
            saat.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;

            for (int i = 1; i <= 12; i++) taksit.Properties.Items.Add(i);
            taksit.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            taksit.EditValue = 1;

            var satirlar = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(16) };
            satirlar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            satirlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            SatirEkle(satirlar, "", simdiGeldi);
            SatirEkle(satirlar, "", yeniMusteri);
            SatirEkle(satirlar, "Müşteri", musteri);
            SatirEkle(satirlar, "Ad", ad);
            SatirEkle(satirlar, "Soyad", soyad);
            SatirEkle(satirlar, "Telefon", telefon);
            SatirEkle(satirlar, "Hizmet", hizmet);
            SatirEkle(satirlar, "Taksit sayısı", taksit);
            SatirEkle(satirlar, "Tarih", tarih);
            SatirEkle(satirlar, "Saat", saat);

            var kaydet = new SimpleButton { Text = "Kaydet", Height = 38 };
            kaydet.Click += (gonderen, e) => Kaydet();
            SatirEkle(satirlar, "", kaydet);
            Controls.Add(satirlar);

            simdiGeldi.CheckedChanged += (gonderen, e) => AlanlariAyarla();
            yeniMusteri.CheckedChanged += (gonderen, e) => { AlanlariAyarla(); HizmetleriYukle(); };
            musteri.EditValueChanged += (gonderen, e) => HizmetleriYukle();

            // Taksit sadece yeni satışta seçilir; paketinden gelen zaten taksitini belirlemiştir
            hizmet.EditValueChanged += (gonderen, e) =>
                taksit.Enabled = hizmet.EditValue is string secim && secim[0] == 'H';

            taksit.Enabled = false;
            AlanlariAyarla();
            HizmetleriYukle();
        }

        // İşaretli kutulara göre gereksiz alanları kapatır.
        private void AlanlariAyarla()
        {
            musteri.Enabled = !yeniMusteri.Checked;
            ad.Enabled = soyad.Enabled = telefon.Enabled = yeniMusteri.Checked;
            tarih.Enabled = saat.Enabled = !simdiGeldi.Checked;
        }

        // Müşterinin kalan paketleri + yeni satılabilecek hizmetler
        private void HizmetleriYukle()
        {
            object? secili = yeniMusteri.Checked ? null : musteri.EditValue;
            hizmet.EditValue = null;
            hizmet.Properties.DataSource = Veritabani.Listele(Sorgular.HizmetSecimi, ("$musteri", secili));
        }

        private void Kaydet()
        {
            string yeniAd = ad.Text.Trim(), yeniSoyad = soyad.Text.Trim(), yeniTelefon = telefon.Text.Trim();

            if (yeniMusteri.Checked)
            {
                if (yeniAd == "" || yeniSoyad == "" || yeniTelefon == "") { Uyar("Ad, soyad ve telefonu doldurun."); return; }
                if (Convert.ToInt64(Veritabani.TekDeger("SELECT COUNT(*) FROM Musteriler WHERE Telefon = $telefon",
                        ("$telefon", yeniTelefon))) > 0)
                { Uyar("Bu telefon zaten kayıtlı. Müşteriyi listeden seçin."); return; }
            }
            else if (musteri.EditValue is null or DBNull) { Uyar("Müşteri seçin."); return; }

            if (hizmet.EditValue is not string secim) { Uyar("Hizmet seçin."); return; }

            // Şu an geldiyse tarih ve saat otomatik, durum "Geldi"; değilse "Bekliyor"
            DateTime zaman = DateTime.Now;
            string durum = "Geldi";
            if (!simdiGeldi.Checked)
            {
                if (saat.Text == "") { Uyar("Saat seçin."); return; }
                zaman = tarih.DateTime.Date + TimeSpan.Parse(saat.Text);
                if (zaman < DateTime.Now) { Uyar("Geçmiş bir zamana randevu verilemez."); return; }
                durum = "Bekliyor";

                long dolu = Convert.ToInt64(Veritabani.TekDeger(
                    "SELECT COUNT(*) FROM Seanslar WHERE Tarih = $tarih AND Saat = $saat AND Durum = 'Bekliyor'",
                    ("$tarih", zaman.ToString("yyyy-MM-dd")), ("$saat", saat.Text)));
                if (dolu > 0 && XtraMessageBox.Show(this, "Bu saatte başka bir randevu var. Yine de kaydedilsin mi?",
                        "Saat dolu", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            }

            // Seçimin ilk harfi: P = var olan paket, H = yeni satılan hizmet. Devamı kayıt numarası.
            bool yeniSatis = secim[0] == 'H';
            long numara = long.Parse(secim.Substring(1));

            var komutlar = new List<(string Sql, (string Ad, object? Deger)[] Parametreler)>();
            if (yeniMusteri.Checked)
                komutlar.Add((Sorgular.MusteriEkle, new (string, object?)[]
                    { ("$ad", yeniAd), ("$soyad", yeniSoyad), ("$telefon", yeniTelefon) }));
            if (yeniSatis)
                komutlar.Add((Sorgular.PaketEkle, new (string, object?)[]
                    { ("$musteri", yeniMusteri.Checked ? null : musteri.EditValue), ("$hizmet", numara),
                      ("$taksit", Convert.ToInt32(taksit.EditValue)) }));
            komutlar.Add((Sorgular.SeansEkle, new (string, object?)[]
                { ("$paket", yeniSatis ? null : numara), ("$tarih", zaman.ToString("yyyy-MM-dd")),
                  ("$saat", $"{zaman.Hour:00}:{zaman.Minute:00}"), ("$durum", durum) }));

            Veritabani.TopluCalistir(komutlar);
            DialogResult = DialogResult.OK;
        }

        private void Uyar(string mesaj) =>
            XtraMessageBox.Show(this, mesaj, "Eksik veya hatalı bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        private static void ListeAyarla(LookUpEdit liste, string bosYazi)
        {
            liste.Properties.ValueMember = "Anahtar";
            liste.Properties.DisplayMember = "Aciklama";
            liste.Properties.Columns.Add(new LookUpColumnInfo("Aciklama", ""));
            liste.Properties.ShowHeader = false;
            liste.Properties.ShowFooter = false;
            liste.Properties.NullText = bosYazi;
        }

        private static void SatirEkle(TableLayoutPanel satirlar, string etiket, Control alan)
        {
            int satir = satirlar.RowCount++;
            satirlar.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            alan.Dock = DockStyle.Fill;
            satirlar.Controls.Add(new LabelControl { Text = etiket, Anchor = AnchorStyles.Left }, 0, satir);
            satirlar.Controls.Add(alan, 1, satir);
        }
    }
}
