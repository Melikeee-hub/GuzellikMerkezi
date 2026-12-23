using System.ComponentModel;
using System.Data;
using DevExpress.XtraEditors;

namespace GuzellikMerkezi
{
    // Hizmet ekleme ve düzenleme penceresi. hizmetId 0 ise yeni kayıt, değilse düzenleme.
    [DesignerCategory("Code")]
    public class HizmetFormu : XtraForm
    {
        private readonly long hizmetId;
        private readonly TextEdit ad = new TextEdit();
        private readonly SpinEdit seans = new SpinEdit();
        private readonly SpinEdit fiyat = new SpinEdit();

        public HizmetFormu(long hizmetId = 0)
        {
            this.hizmetId = hizmetId;
            Text = hizmetId == 0 ? "Hizmet Ekle" : "Hizmeti Düzenle";
            ClientSize = new Size(460, 216);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            var satirlar = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(16), BackColor = Tema.Zemin };
            satirlar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            satirlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            Tablo.SatirEkle(satirlar, "Hizmet adı", ad);
            Tablo.SatirEkle(satirlar, "Seans sayısı", seans);
            Tablo.SatirEkle(satirlar, "Fiyat (TL)", fiyat);

            var kaydet = new SimpleButton { Text = "Kaydet" };
            Tema.Boya(kaydet, Tema.Gul);
            kaydet.Click += (gonderen, e) => Kaydet();
            Tablo.SatirEkle(satirlar, "", kaydet);
            Controls.Add(satirlar);
            AcceptButton = kaydet; // Enter tuşu da kaydeder

            seans.Value = 1;
            if (hizmetId != 0) BilgileriDoldur();
        }

        private void BilgileriDoldur()
        {
            DataRow hizmet = Veritabani.Listele(
                "SELECT HizmetAdi, SeansSayisi, Fiyat FROM Hizmetler WHERE HizmetId = $hizmet", ("$hizmet", hizmetId)).Rows[0];
            ad.Text = $"{hizmet["HizmetAdi"]}";
            seans.Value = Convert.ToDecimal(hizmet["SeansSayisi"]);
            fiyat.Value = Convert.ToDecimal(hizmet["Fiyat"]);
        }

        private void Kaydet()
        {
            string? hata = HataBul();
            if (hata != null)
            {
                XtraMessageBox.Show(this, hata, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Eski satışlar kendi seans ve tutarını sakladığı için bu değişiklikten etkilenmez
            var bilgiler = new List<(string Ad, object? Deger)>
            {
                ("$ad", ad.Text.Trim()), ("$seans", (long)seans.Value), ("$fiyat", (double)Math.Round(fiyat.Value, 2))
            };
            string sql = "INSERT INTO Hizmetler (HizmetAdi, SeansSayisi, Fiyat) VALUES ($ad, $seans, $fiyat)";
            if (hizmetId != 0)
            {
                sql = "UPDATE Hizmetler SET HizmetAdi = $ad, SeansSayisi = $seans, Fiyat = $fiyat WHERE HizmetId = $hizmet";
                bilgiler.Add(("$hizmet", hizmetId));
            }
            Veritabani.Calistir(sql, bilgiler.ToArray());
            DialogResult = DialogResult.OK;
        }

        private string? HataBul()
        {
            if (ad.Text.Trim() == "") return "Hizmet adını yazın.";
            if (seans.Value < 1 || seans.Value > 100 || seans.Value != Math.Truncate(seans.Value))
                return "Seans sayısı 1 ile 100 arasında tam sayı olmalı.";
            if (fiyat.Value <= 0) return "Fiyat 0'dan büyük olmalı.";

            long ayniAd = Convert.ToInt64(Veritabani.TekDeger(
                "SELECT COUNT(*) FROM Hizmetler WHERE HizmetAdi = $ad AND HizmetId <> $hizmet",
                ("$ad", ad.Text.Trim()), ("$hizmet", hizmetId)));
            return ayniAd > 0 ? "Bu adda bir hizmet zaten var." : null;
        }
    }
}
