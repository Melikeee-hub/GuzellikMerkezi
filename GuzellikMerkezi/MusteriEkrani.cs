using System.ComponentModel;
using System.Data;

namespace GuzellikMerkezi
{
    // Müşteri kim, telefonu ne, hangi işlemi aldı, kaç seans ve toplam ne kadar ödeyecek?
    [DesignerCategory("Code")]
    public class MusteriEkrani : ListeEkrani
    {
        public MusteriEkrani() : base("Müşteriler")
        {
            AltinCizgiliYap();
            DugmeEkle("Müşteri Ekle", 120, () => FormAc(0));
            DugmeEkle("İşlem Ekle", 110, IslemEkle);
            DugmeEkle("Düzenle", 100, Duzenle);
            DugmeEkle("Sil", 80, Sil);
            Yenile();
        }

        private void Yenile()
        {
            int satir = gorunum.FocusedRowHandle;
            tablo.DataSource = Tablo.NumaralariGizle(Veritabani.Listele(Sorgular.Musteriler));
            gorunum.FocusedRowHandle = satir;
        }

        private void FormAc(long musteriId)
        {
            using var form = new MusteriFormu(musteriId);
            if (form.ShowDialog(this) == DialogResult.OK) Yenile();
        }

        // Kayıtlı müşteri yeni bir işlem satın alınca
        private void IslemEkle()
        {
            DataRow? musteri = gorunum.GetFocusedDataRow();
            if (musteri == null) { Uyar("Önce listeden bir müşteri seçin."); return; }
            using var form = new SatisFormu(musteri["MusteriId"], $"{musteri["Müşteri"]}");
            if (form.ShowDialog(this) == DialogResult.OK) Yenile();
        }

        private void Duzenle()
        {
            DataRow? musteri = gorunum.GetFocusedDataRow();
            if (musteri == null) { Uyar("Önce listeden bir müşteri seçin."); return; }
            FormAc(Convert.ToInt64(musteri["MusteriId"]));
        }

        private void Sil()
        {
            DataRow? musteri = gorunum.GetFocusedDataRow();
            if (musteri == null) { Uyar("Önce listeden bir müşteri seçin."); return; }

            // Silmeden önce birlikte nelerin gideceğini göster
            var kisi = ("$musteri", (object?)musteri["MusteriId"]);
            DataRow kayit = Veritabani.Listele(Sorgular.MusteriKayitlari, kisi).Rows[0];
            string soru = $"{musteri["Müşteri"]} silinsin mi?";
            if (Convert.ToInt64(kayit["Islem"]) > 0)
                soru += $"\n\nBunlar da silinecek:\n{kayit["Islem"]} satış, {kayit["Seans"]} seans, {kayit["Odeme"]} ödeme kaydı"
                      + $"\nKalan borcu: {Tablo.Para(Convert.ToDouble(kayit["Borc"]))}";
            if (!Onay(soru + "\n\nBu işlem geri alınamaz.")) return;

            // Önce müşteriye bağlı kayıtlar, en son müşteri. Hepsi birlikte silinir veya hiçbiri silinmez.
            const string paketleri = "(SELECT PaketId FROM Paketler WHERE MusteriId = $musteri)";
            var p = new[] { kisi };
            Veritabani.TopluCalistir(new[]
            {
                ("DELETE FROM Odemeler WHERE PaketId IN " + paketleri, p),
                ("DELETE FROM Seanslar WHERE PaketId IN " + paketleri, p),
                ("DELETE FROM Paketler WHERE MusteriId = $musteri", p),
                ("DELETE FROM Musteriler WHERE MusteriId = $musteri", p)
            });
            Yenile();
        }
    }
}
