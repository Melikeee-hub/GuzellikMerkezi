using System.ComponentModel;
using System.Data;

namespace GuzellikMerkezi
{
    // Bütün randevuların listesi: kim, ne zaman, ne için gelecek, ne kadar ödeyecek?
    [DesignerCategory("Code")]
    public class SeansEkrani : ListeEkrani
    {
        public SeansEkrani() : base("Seanslar")
        {
            DugmeEkle("Geldi", 100, () => Yap(SeansIslemleri.Geldi));
            DugmeEkle("Gelmedi", 100, () => Yap(SeansIslemleri.Gelmedi));
            DugmeEkle("İptal Et", 100, () => Yap(SeansIslemleri.IptalEt));
            Yenile();
        }

        private void Yap(Func<Control, object, bool> islem)
        {
            DataRow? seans = gorunum.GetFocusedDataRow();
            if (seans == null) { Uyar("Önce listeden bir randevu seçin."); return; }
            if (islem(this, seans["SeansId"])) Yenile();
        }

        // Listeyi yeniden okur, seçili satırın yerini korur.
        private void Yenile()
        {
            int satir = gorunum.FocusedRowHandle;
            tablo.DataSource = Tablo.NumaralariGizle(Veritabani.Listele(Sorgular.Seanslar));
            gorunum.FocusedRowHandle = satir;
        }
    }
}
