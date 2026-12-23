using System.ComponentModel;
using System.Data;
using DevExpress.XtraEditors;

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
        private readonly SatisAlanlari? satis; // sadece yeni kayıtta var

        public MusteriFormu(long musteriId = 0)
        {
            this.musteriId = musteriId;
            Text = musteriId == 0 ? "Müşteri Ekle" : "Müşteriyi Düzenle";
            ClientSize = new Size(480, musteriId == 0 ? 390 : 260);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            var satirlar = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(16), BackColor = Tema.Zemin };
            satirlar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            satirlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            Tablo.SatirEkle(satirlar, "Ad", ad);
            Tablo.SatirEkle(satirlar, "Soyad", soyad);
            Tablo.SatirEkle(satirlar, "Telefon", telefon);
            if (musteriId == 0) satis = new SatisAlanlari(satirlar);
            Tablo.SatirEkle(satirlar, "Not", notlar);

            var kaydet = new SimpleButton { Text = "Kaydet" };
            Tema.Boya(kaydet, Tema.Gul);
            kaydet.Click += (gonderen, e) => Kaydet();
            Tablo.SatirEkle(satirlar, "", kaydet);
            Controls.Add(satirlar);
            AcceptButton = kaydet; // Enter tuşu da kaydeder

            if (musteriId != 0) BilgileriDoldur();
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
            hata ??= satis?.HataBul();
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
            if (satis != null)
            {
                // Müşteri ve satış birlikte kaydedilir: biri hata verirse ikisi de kaydedilmez
                Veritabani.TopluCalistir(new[]
                {
                    ("INSERT INTO Musteriler (Ad, Soyad, Telefon, Notlar) VALUES ($ad, $soyad, $telefon, $notlar)",
                        bilgiler.ToArray()),
                    satis.Komut(null)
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
    }
}
