using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.IO;

namespace GuzellikMerkezi
{
    // Müşteri kim, telefonu ne, hangi işlemi aldı, kaç seans ve toplam ne kadar ödeyecek?
    [DesignerCategory("Code")]
    public class MusteriEkrani : ListeEkrani
    {
        private readonly MusteriDeposu depo = new MusteriDeposu();

        public MusteriEkrani() : base("Müşteriler")
        {
            AltinCizgiliYap();
            DugmeEkle("Müşteri Ekle", 120, () => FormAc(0));
            DugmeEkle("İşlem Ekle", 110, IslemEkle);
            DugmeEkle("Düzenle", 100, Duzenle);
            DugmeEkle("Sil", 80, Sil);
            DugmeEkle("PDF", 80, PdfYap);
            Yenile();
        }

        protected override DataTable VeriGetir() => Veritabani.Listele(Sorgular.Musteriler);

        private void FormAc(long musteriId)
        {
            using var form = new MusteriFormu(musteriId);
            if (form.ShowDialog(this) == DialogResult.OK) Yenile();
        }

        // Kayıtlı müşteri yeni bir işlem satın alınca
        private void IslemEkle()
        {
            DataRow? musteri = SeciliSatir("müşteri");
            if (musteri == null) return;
            using var form = new SatisFormu(Convert.ToInt64(musteri["MusteriId"]), $"{musteri["Müşteri"]}");
            if (form.ShowDialog(this) == DialogResult.OK) Yenile();
        }

        private void Duzenle()
        {
            DataRow? musteri = SeciliSatir("müşteri");
            if (musteri == null) return;
            FormAc(Convert.ToInt64(musteri["MusteriId"]));
        }

        // Seçili müşterinin ödeme özetini PDF olarak kaydeder ve açar
        private void PdfYap()
        {
            DataRow? secilen = SeciliSatir("müşteri");
            if (secilen == null) return;
            Musteri musteri = depo.Getir(Convert.ToInt64(secilen["MusteriId"]));

            using var pencere = new SaveFileDialog
            {
                Title = "PDF nereye kaydedilsin?",
                Filter = "PDF dosyası|*.pdf",
                FileName = string.Join("", (musteri.TamAd + " Ödeme Özeti").Split(Path.GetInvalidFileNameChars())),
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
            };
            if (pencere.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                using var rapor = new OdemeOzetiRaporu(musteri);
                rapor.ExportToPdf(pencere.FileName);
            }
            catch (Exception hata) when (hata is IOException or UnauthorizedAccessException)
            {
                Uyar("PDF kaydedilemedi.\nAynı dosya açıksa kapatın ya da başka bir ad verin.");
                return;
            }

            try
            {
                Process.Start(new ProcessStartInfo(pencere.FileName) { UseShellExecute = true });
            }
            catch (Win32Exception)
            {
                Uyar("PDF kaydedildi ama açacak program bulunamadı:\n" + pencere.FileName);
            }
        }

        private void Sil()
        {
            DataRow? musteri = SeciliSatir("müşteri");
            if (musteri == null) return;

            // Silmeden önce birlikte nelerin gideceğini göster
            long id = Convert.ToInt64(musteri["MusteriId"]);
            DataRow kayit = Veritabani.Listele(Sorgular.MusteriKayitlari, ("$musteri", id)).Rows[0];
            string soru = $"{musteri["Müşteri"]} silinsin mi?";
            if (Convert.ToInt64(kayit["Islem"]) > 0)
                soru += $"\n\nBunlar da silinecek:\n{kayit["Islem"]} satış, {kayit["Seans"]} seans, {kayit["Odeme"]} ödeme kaydı"
                      + $"\nKalan borcu: {Tablo.Para(Convert.ToDouble(kayit["Borc"]))}";
            if (!Onay(soru + "\n\nBu işlem geri alınamaz.")) return;

            depo.Sil(id);
            Yenile();
        }
    }
}
