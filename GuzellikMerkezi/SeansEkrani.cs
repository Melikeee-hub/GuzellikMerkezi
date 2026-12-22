using System.ComponentModel;
using System.Data;

namespace GuzellikMerkezi
{
    // Randevu listesi. Satır seçilip Geldi, Gelmedi veya İptal Et düğmesine basılır.
    [DesignerCategory("Code")]
    public class SeansEkrani : ListeEkrani
    {
        public SeansEkrani() : base("Seanslar")
        {
            DugmeEkle("Geldi", 100, () => DurumDegistir("Geldi"));
            DugmeEkle("Gelmedi", 100, () => DurumDegistir("Gelmedi"));
            DugmeEkle("İptal Et", 100, IptalEt);
            Yenile();
        }

        // Listeyi yeniden okur, seçili satırın yerini korur.
        private void Yenile()
        {
            int satir = gorunum.FocusedRowHandle;
            tablo.DataSource = Tablo.NumaralariGizle(Veritabani.Listele(Sorgular.Seanslar));
            gorunum.FocusedRowHandle = satir;
        }

        private void DurumDegistir(string yeniDurum)
        {
            DataRow? seans = gorunum.GetFocusedDataRow();
            if (seans == null) { Uyar("Önce listeden bir randevu seçin."); return; }
            if ((string)seans["Durum"] == yeniDurum) return;
            if (string.CompareOrdinal((string)seans["Tarih"], DateTime.Today.ToString("yyyy-MM-dd")) > 0)
            { Uyar("Bu randevunun günü henüz gelmedi."); return; }

            if (yeniDurum == "Geldi" && Convert.ToInt64(Veritabani.TekDeger(
                    "SELECT KalanSeans FROM PaketOzeti WHERE PaketId = $paket", ("$paket", seans["PaketId"]))) <= 0)
            { Uyar("Bu paketin bütün seansları kullanılmış."); return; }

            Veritabani.Calistir("UPDATE Seanslar SET Durum = $durum WHERE SeansId = $seans",
                ("$durum", yeniDurum), ("$seans", seans["SeansId"]));
            Yenile();
        }

        private void IptalEt()
        {
            DataRow? seans = gorunum.GetFocusedDataRow();
            if (seans == null) { Uyar("Önce listeden bir randevu seçin."); return; }
            if ((string)seans["Durum"] != "Bekliyor") { Uyar("Sadece bekleyen randevu iptal edilebilir."); return; }

            string tarih = DateTime.Parse((string)seans["Tarih"]).ToString("dd.MM.yyyy");
            if (!Onay($"{seans["Müşteri"]}\n{tarih} {seans["Saat"]}\n\nBu randevu iptal edilsin mi?")) return;

            Veritabani.Calistir("DELETE FROM Seanslar WHERE SeansId = $seans", ("$seans", seans["SeansId"]));

            // Pakette başka seans ve ödeme yoksa müşteri satıştan da vazgeçmiş olabilir
            long kullanim = Convert.ToInt64(Veritabani.TekDeger(Sorgular.PaketKullanimi, ("$paket", seans["PaketId"])));
            if (kullanim == 0 && Onay($"Müşteri \"{seans["Ne İçin Geliyor"]}\" almaktan da vazgeçti mi?\n\nEvet derseniz satış ve borcu da silinir."))
                Veritabani.Calistir("DELETE FROM Paketler WHERE PaketId = $paket", ("$paket", seans["PaketId"]));
            Yenile();
        }
    }
}
