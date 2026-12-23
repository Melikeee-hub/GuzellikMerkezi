using System.ComponentModel;
using System.Data;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace GuzellikMerkezi
{
    // Müşteri ekleme ve düzenleme penceresi. musteriId 0 ise yeni kayıt, değilse düzenleme.
    [DesignerCategory("Code")]
    public class MusteriFormu : XtraForm
    {
        private readonly long musteriId;
        private readonly TextEdit ad = new TextEdit();
        private readonly TextEdit soyad = new TextEdit();
        private readonly TextEdit telefon = new TextEdit();
        private readonly TextEdit notlar = new TextEdit();
        // Bu üçü sadece yeni kayıtta görünür
        private readonly LookUpEdit islem = new LookUpEdit();
        private readonly SpinEdit tutar = new SpinEdit();
        private readonly ComboBoxEdit taksit = new ComboBoxEdit();

        public MusteriFormu(long musteriId = 0)
        {
            this.musteriId = musteriId;
            Text = musteriId == 0 ? "Müşteri Ekle" : "Müşteriyi Düzenle";
            ClientSize = new Size(480, musteriId == 0 ? 390 : 260);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            var satirlar = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(16) };
            satirlar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            satirlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            SatirEkle(satirlar, "Ad", ad);
            SatirEkle(satirlar, "Soyad", soyad);
            SatirEkle(satirlar, "Telefon", telefon);
            if (musteriId == 0)
            {
                IslemAlanlariniHazirla();
                SatirEkle(satirlar, "Alacağı işlem", islem);
                SatirEkle(satirlar, "Toplam tutar", tutar);
                SatirEkle(satirlar, "Taksit sayısı", taksit);
            }
            SatirEkle(satirlar, "Not", notlar);

            var kaydet = new SimpleButton { Text = "Kaydet" };
            kaydet.Click += (gonderen, e) => Kaydet();
            SatirEkle(satirlar, "", kaydet);
            Controls.Add(satirlar);
            AcceptButton = kaydet; // Enter tuşu da kaydeder

            if (musteriId != 0) BilgileriDoldur();
        }

        private void IslemAlanlariniHazirla()
        {
            Tablo.SecimListesiYap(islem, "İşlem seçin");
            islem.Properties.DataSource = Veritabani.Listele(Sorgular.IslemSecimi);
            // İşlem seçilince liste fiyatı gelir; indirim yapıldıysa üstüne yazılır
            islem.EditValueChanged += (gonderen, e) => tutar.Value = Convert.ToDecimal(Veritabani.TekDeger(
                "SELECT Fiyat FROM Hizmetler WHERE HizmetId = $hizmet", ("$hizmet", islem.EditValue)) ?? 0);

            for (int i = 1; i <= 12; i++) taksit.Properties.Items.Add(i);
            taksit.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            taksit.EditValue = 1;
        }

        private void BilgileriDoldur()
        {
            DataRow kisi = Veritabani.Listele(
                "SELECT Ad, Soyad, Telefon, Notlar FROM Musteriler WHERE MusteriId = $musteri", ("$musteri", musteriId)).Rows[0];
            ad.Text = $"{kisi["Ad"]}";
            soyad.Text = $"{kisi["Soyad"]}";
            telefon.Text = $"{kisi["Telefon"]}";
            notlar.Text = $"{kisi["Notlar"]}";
        }

        private void Kaydet()
        {
            string? hata = MusteriBilgisi.HataBul(ad.Text, soyad.Text, telefon.Text, musteriId);
            if (hata == null && musteriId == 0)
            {
                if (islem.EditValue is null or DBNull) hata = "Alacağı işlemi seçin.";
                else if (tutar.Value <= 0) hata = "Toplam tutar 0'dan büyük olmalı.";
            }
            if (hata != null)
            {
                XtraMessageBox.Show(this, hata, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var bilgiler = new List<(string Ad, object? Deger)>
            {
                ("$ad", ad.Text.Trim()), ("$soyad", soyad.Text.Trim()),
                ("$telefon", MusteriBilgisi.TelefonDuzelt(telefon.Text)),
                ("$notlar", notlar.Text.Trim() == "" ? null : notlar.Text.Trim())
            };
            if (musteriId == 0)
            {
                // Müşteri ve satış birlikte kaydedilir: biri hata verirse ikisi de kaydedilmez
                Veritabani.TopluCalistir(new[]
                {
                    ("INSERT INTO Musteriler (Ad, Soyad, Telefon, Notlar) VALUES ($ad, $soyad, $telefon, $notlar)",
                        bilgiler.ToArray()),
                    (Sorgular.PaketEkleTutarla, new (string, object?)[]
                    {
                        ("$hizmet", islem.EditValue), ("$tutar", (double)Math.Round(tutar.Value, 2)),
                        ("$taksit", Convert.ToInt32(taksit.EditValue))
                    })
                });
            }
            else
            {
                bilgiler.Add(("$musteri", musteriId));
                Veritabani.Calistir("UPDATE Musteriler SET Ad = $ad, Soyad = $soyad, Telefon = $telefon, Notlar = $notlar "
                    + "WHERE MusteriId = $musteri", bilgiler.ToArray());
            }
            DialogResult = DialogResult.OK;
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
