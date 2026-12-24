using System.ComponentModel;
using DevExpress.XtraEditors;

namespace GuzellikMerkezi
{
    // Hizmet ekleme ve düzenleme penceresi. hizmetId 0 ise yeni kayıt, değilse düzenleme.
    [DesignerCategory("Code")]
    public class HizmetFormu : XtraForm
    {
        private readonly HizmetDeposu depo = new HizmetDeposu();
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
            Hizmet hizmet = depo.Getir(hizmetId);
            ad.Text = hizmet.Ad;
            seans.Value = hizmet.SeansSayisi;
            fiyat.Value = hizmet.Fiyat;
        }

        private void Kaydet()
        {
            try
            {
                depo.Kaydet(new Hizmet { Id = hizmetId, Ad = ad.Text, SeansSayisi = seans.Value, Fiyat = fiyat.Value });
                DialogResult = DialogResult.OK;
            }
            catch (KuralHatasi hata)
            {
                XtraMessageBox.Show(this, hata.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
