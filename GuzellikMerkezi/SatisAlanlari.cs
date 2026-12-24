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
            islem.EditValueChanged += (gonderen, e) =>
                tutar.Value = SecilenHizmet == 0 ? 0 : new HizmetDeposu().Getir(SecilenHizmet).Fiyat;

            for (int i = 1; i <= 12; i++) taksit.Properties.Items.Add(i);
            taksit.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            taksit.EditValue = 1;

            Tablo.SatirEkle(satirlar, "Alacağı işlem", islem);
            Tablo.SatirEkle(satirlar, "Toplam tutar", tutar);
            Tablo.SatirEkle(satirlar, "Taksit sayısı", taksit);
        }

        private long SecilenHizmet => islem.EditValue is null or DBNull ? 0 : Convert.ToInt64(islem.EditValue);

        // Yazılanlardan satış nesnesi oluşturur. musteriId null ise satış, aynı anda eklenen yeni müşteriye yazılır.
        public Satis Oku(long? musteriId) => new Satis
        {
            MusteriId = musteriId, HizmetId = SecilenHizmet,
            Tutar = tutar.Value, TaksitSayisi = Convert.ToInt32(taksit.EditValue)
        };
    }
}
