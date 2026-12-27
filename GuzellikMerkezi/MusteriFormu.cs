using System.ComponentModel;
using DevExpress.XtraEditors;

namespace GuzellikMerkezi
{
    // Müşteri ekleme ve düzenleme penceresi. musteriId 0 ise yeni kayıt, değilse düzenleme.
    [DesignerCategory("Code")]
    public class MusteriFormu : XtraForm
    {
        private readonly MusteriDeposu depo = new MusteriDeposu();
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

            ad.KeyPress += IlkHarfiBuyut;
            soyad.KeyPress += IlkHarfiBuyut;
            telefon.Properties.NullValuePrompt = "0500 000 00 00";
            // BeginInvoke: harf kutuya tam yerleşsin, boşlukları sonra ekle
            telefon.EditValueChanged += (gonderen, e) =>
            {
                if (telefon.IsHandleCreated) telefon.BeginInvoke(TelefonuBicimle);
            };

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

        // Yazılan harf kutuya girmeden önce çalışır: isimlerin ilk harfi kendiliğinden büyür.
        private static void IlkHarfiBuyut(object? gonderen, KeyPressEventArgs e)
        {
            if (gonderen is not TextEdit kutu) return;
            int yer = kutu.SelectionStart;
            e.KeyChar = Musteri.HarfiAyarla(yer == 0 ? ' ' : kutu.Text[yer - 1], e.KeyChar);
        }

        // Numara yazılırken araya boşluk koyar, imleci yerinde tutar.
        private void TelefonuBicimle()
        {
            string eski = telefon.Text;
            string yeni = TelefonNumarasi.Bicimle(eski);
            if (yeni == eski) return;
            int yer = TelefonNumarasi.ImlecYeri(eski, telefon.SelectionStart, yeni);
            telefon.Text = yeni;
            telefon.SelectionStart = yer;
        }

        private void BilgileriDoldur()
        {
            Musteri musteri = depo.Getir(musteriId);
            ad.Text = musteri.Ad;
            soyad.Text = musteri.Soyad;
            telefon.Text = musteri.Telefon;
            notlar.Text = musteri.Notlar ?? "";
        }

        private void Kaydet()
        {
            var musteri = new Musteri
            {
                Id = musteriId, Ad = ad.Text, Soyad = soyad.Text, Telefon = telefon.Text, Notlar = notlar.Text
            };
            try
            {
                if (satis != null) depo.SatislaEkle(musteri, satis.Oku(null));
                else depo.Kaydet(musteri);
                DialogResult = DialogResult.OK;
            }
            catch (KuralHatasi hata)
            {
                XtraMessageBox.Show(this, hata.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
