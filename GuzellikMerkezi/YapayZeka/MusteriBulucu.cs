using System.Data;

namespace GuzellikMerkezi
{
    // Yapay zekânın cümleden çıkardığı adı kayıtlı müşterilerle eşleştirir.
    public static class MusteriBulucu
    {
        // Tek kişi bulunursa Id dolu gelir, bulunamazsa Eksik nedenini söyler.
        public static (long? Id, string Eksik) Bul(string cumle, string ad)
        {
            string sadeCumle = Metin.Sadelestir(cumle);
            var aranan = Metin.Kelimeler(ad).Where(k => k is not ("hanim" or "bey")).ToList();
            // Cümlede hiç geçmeyen bir ad uydurduysa kabul etme
            if (aranan.Count == 0 || !aranan.All(k => sadeCumle.Contains(k))) return (null, "Müşteri adı anlaşılamadı.");

            // Yazılan her kelime müşterinin adında veya soyadında olmalı
            var bulunanlar = Veritabani.Listele("SELECT MusteriId, Ad || ' ' || Soyad AS TamAd FROM Musteriler")
                .Rows.Cast<DataRow>()
                .Where(m => aranan.All(Metin.Kelimeler($"{m["TamAd"]}").Contains)).ToList();

            return bulunanlar.Count switch
            {
                1 => (Convert.ToInt64(bulunanlar[0]["MusteriId"]), ""),
                0 => (null, $"\"{ad}\" adında kayıtlı müşteri yok."),
                _ => (null, $"\"{ad}\" adında {bulunanlar.Count} müşteri var, soyadını da yazın.")
            };
        }
    }
}
