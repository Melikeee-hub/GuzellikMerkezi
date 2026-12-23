using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace GuzellikMerkezi
{
    // İşlem, tutar ve taksit alanları. Müşteri Ekle ve İşlem Ekle pencereleri ortak kullanır.
    public class SatisAlanlari
    {
        private readonly LookUpEdit islem = new LookUpEdit();
        private readonly SpinEdit tutar = new SpinEdit();
        private readonly ComboBoxEdit taksit = new ComboBoxEdit();

        public SatisAlanlari(TableLayoutPanel satirlar)
        {
            Tablo.SecimListesiYap(islem, "İşlem seçin");
            islem.Properties.DataSource = Veritabani.Listele(Sorgular.IslemSecimi);
            // İşlem seçilince liste fiyatı gelir; indirim yapıldıysa üstüne yazılır
            islem.EditValueChanged += (gonderen, e) => tutar.Value = Convert.ToDecimal(Veritabani.TekDeger(
                "SELECT Fiyat FROM Hizmetler WHERE HizmetId = $hizmet", ("$hizmet", islem.EditValue)) ?? 0);

            for (int i = 1; i <= 12; i++) taksit.Properties.Items.Add(i);
            taksit.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            taksit.EditValue = 1;

            Tablo.SatirEkle(satirlar, "Alacağı işlem", islem);
            Tablo.SatirEkle(satirlar, "Toplam tutar", tutar);
            Tablo.SatirEkle(satirlar, "Taksit sayısı", taksit);
        }

        public string? HataBul()
        {
            if (islem.EditValue is null or DBNull) return "Alacağı işlemi seçin.";
            return tutar.Value <= 0 ? "Toplam tutar 0'dan büyük olmalı." : null;
        }

        // musteriId null ise satış, aynı anda eklenen yeni müşteriye yazılır.
        public (string Sql, (string Ad, object? Deger)[] Parametreler) Komut(object? musteriId) =>
            (Sorgular.PaketEkle, new (string, object?)[]
            {
                ("$musteri", musteriId), ("$hizmet", islem.EditValue),
                ("$tutar", (double)Math.Round(tutar.Value, 2)), ("$taksit", Convert.ToInt32(taksit.EditValue))
            });
    }
}
