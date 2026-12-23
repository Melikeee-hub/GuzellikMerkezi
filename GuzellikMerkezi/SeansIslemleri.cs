using System.Data;
using DevExpress.XtraEditors;

namespace GuzellikMerkezi
{
    // Randevu ekranındaki düğmelerin yaptığı işler.
    // Her işlem, kayıt değiştiyse true döndürür.
    public static class SeansIslemleri
    {
        public static bool Geldi(Control sahip, object seansId)
        {
            DataRow s = Oku(seansId);
            if ((string)s["Durum"] == "Geldi") return false;
            if (Convert.ToInt64(s["KalanSeans"]) <= 0) { Uyar(sahip, "Bu paketin bütün seansları kullanılmış."); return false; }

            // İleri tarihli randevusu olan müşteri erken geldiyse randevu bugüne alınır
            if (IleriTarihli(s))
            {
                if (!Onay(sahip, $"Randevusu {GunYaz(s)} gününde.\nBugün mü geldi?")) return false;
                Zamanla(seansId, DateTime.Now, "Geldi");
            }
            else DurumYaz(seansId, "Geldi");
            return true;
        }

        // Gün, saat veya durumu değiştirir. Yanlış basılan "Geldi" de buradan düzeltilir.
        public static bool Duzenle(Control sahip, object seansId)
        {
            DataRow s = Oku(seansId);
            string eskiDurum = (string)s["Durum"];
            using var form = new RandevuFormu(Convert.ToInt64(seansId), $"{s["Musteri"]}",
                DateTime.Parse($"{s["Tarih"]} {s["Saat"]}"), eskiDurum);
            if (form.ShowDialog(sahip) != DialogResult.OK) return false;

            // Gelmedi olan randevu geri alınırsa yeniden bir seans kullanır
            if (eskiDurum == "Gelmedi" && form.Durum != "Gelmedi" && Convert.ToInt64(
                    Veritabani.TekDeger(Sorgular.BosSeans, ("$paket", s["PaketId"]))) <= 0)
            { Uyar(sahip, "Bu paketin boş seansı kalmamış."); return false; }

            Zamanla(seansId, form.Zaman, form.Durum);
            return true;
        }

        public static bool IptalEt(Control sahip, object seansId)
        {
            DataRow s = Oku(seansId);
            if ((string)s["Durum"] != "Bekliyor") { Uyar(sahip, "Sadece bekleyen randevu iptal edilebilir."); return false; }
            if (!Onay(sahip, $"{s["Musteri"]}\n{GunYaz(s)} {s["Saat"]}\n\nBu randevu iptal edilsin mi?")) return false;
            Veritabani.Calistir("DELETE FROM Seanslar WHERE SeansId = $seans", ("$seans", seansId));

            // Pakette başka seans ve ödeme yoksa müşteri satıştan da vazgeçmiş olabilir
            long kullanim = Convert.ToInt64(Veritabani.TekDeger(Sorgular.PaketKullanimi, ("$paket", s["PaketId"])));
            if (kullanim == 0 && Onay(sahip, $"Müşteri \"{s["HizmetAdi"]}\" almaktan da vazgeçti mi?\n\nEvet derseniz satış ve borcu da silinir."))
                Veritabani.Calistir("DELETE FROM Paketler WHERE PaketId = $paket", ("$paket", s["PaketId"]));
            return true;
        }

        public static void Ekle(object paketId, DateTime zaman) =>
            Veritabani.Calistir("INSERT INTO Seanslar (PaketId, Tarih, Saat) VALUES ($paket, $tarih, $saat)",
                ("$paket", paketId), ("$tarih", zaman.ToString("yyyy-MM-dd")), ("$saat", SaatYaz(zaman)));

        private static DataRow Oku(object seansId) =>
            Veritabani.Listele(Sorgular.SeansBilgisi, ("$seans", seansId)).Rows[0];

        private static bool IleriTarihli(DataRow s) =>
            string.CompareOrdinal((string)s["Tarih"], DateTime.Today.ToString("yyyy-MM-dd")) > 0;

        private static string GunYaz(DataRow s) => DateTime.Parse((string)s["Tarih"]).ToString("dd.MM.yyyy");

        private static string SaatYaz(DateTime zaman) => $"{zaman.Hour:00}:{zaman.Minute:00}";

        private static void DurumYaz(object seansId, string durum) =>
            Veritabani.Calistir("UPDATE Seanslar SET Durum = $durum WHERE SeansId = $seans", ("$durum", durum), ("$seans", seansId));

        private static void Zamanla(object seansId, DateTime zaman, string durum) =>
            Veritabani.Calistir("UPDATE Seanslar SET Tarih = $tarih, Saat = $saat, Durum = $durum WHERE SeansId = $seans",
                ("$tarih", zaman.ToString("yyyy-MM-dd")), ("$saat", SaatYaz(zaman)), ("$durum", durum), ("$seans", seansId));

        private static void Uyar(Control sahip, string mesaj) =>
            XtraMessageBox.Show(sahip, mesaj, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        private static bool Onay(Control sahip, string soru) =>
            XtraMessageBox.Show(sahip, soru, "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
    }
}
