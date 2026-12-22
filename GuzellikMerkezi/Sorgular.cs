namespace GuzellikMerkezi
{
    // Liste ekranlarının SQL sorguları. CAST ... AS REAL: tutarlar hep ondalıklı sayı gelsin diye.
    public static class Sorgular
    {
        public const string Musteriler = @"
            SELECT Ad, Soyad, Telefon, KayitTarihi AS [Kayıt Tarihi], Notlar
            FROM Musteriler
            ORDER BY Ad, Soyad";

        public const string Hizmetler = @"
            SELECT HizmetAdi AS [Hizmet], SeansSayisi AS [Seans Sayısı], CAST(Fiyat AS REAL) AS [Fiyat]
            FROM Hizmetler
            ORDER BY HizmetAdi";

        public const string Seanslar = @"
            SELECT s.Tarih, s.Saat, o.Musteri AS [Müşteri], o.HizmetAdi AS [Hizmet],
                   s.Durum, o.KalanSeans AS [Kalan Seans]
            FROM Seanslar s
            JOIN PaketOzeti o ON o.PaketId = s.PaketId
            ORDER BY s.Tarih DESC, s.Saat";

        public const string BugunkuSeanslar = @"
            SELECT s.Saat, o.Musteri AS [Müşteri], o.HizmetAdi AS [Hizmet], s.Durum
            FROM Seanslar s
            JOIN PaketOzeti o ON o.PaketId = s.PaketId
            WHERE s.Tarih = date('now','localtime')
            ORDER BY s.Saat";

        public const string Odemeler = @"
            SELECT Musteri AS [Müşteri], HizmetAdi AS [Hizmet],
                   CAST(ToplamUcret AS REAL) AS [Toplam Ücret], CAST(Odenen AS REAL) AS [Ödenen],
                   CAST(KalanBorc AS REAL) AS [Kalan Borç], TaksitSayisi AS [Taksit], OdemeDurumu AS [Durum]
            FROM PaketOzeti
            ORDER BY KalanBorc DESC";

        // --- Randevu penceresi ---

        public const string MusteriSecimi = @"
            SELECT MusteriId AS Anahtar, Ad || ' ' || Soyad || ' - ' || Telefon AS Aciklama
            FROM Musteriler
            ORDER BY Ad, Soyad";

        // Önce müşterinin boş seansı olan paketleri, sonra yeni satılabilecek hizmetler.
        // Bekleyen randevular da düşülür, yoksa paketteki seanstan fazla randevu verilebilirdi.
        public const string HizmetSecimi = @"
            SELECT 'P' || PaketId AS Anahtar,
                   HizmetAdi || ' - paketinden (' || Bos || ' seans boş)' AS Aciklama
            FROM (SELECT o.PaketId, o.MusteriId, o.HizmetAdi,
                         o.KalanSeans - (SELECT COUNT(*) FROM Seanslar s
                                         WHERE s.PaketId = o.PaketId AND s.Durum = 'Bekliyor') AS Bos
                  FROM PaketOzeti o)
            WHERE MusteriId = $musteri AND Bos > 0
            UNION ALL
            SELECT 'H' || HizmetId,
                   HizmetAdi || ' - yeni satış (' || SeansSayisi || ' seans, ' || Fiyat || ' TL)'
            FROM Hizmetler";

        // last_insert_rowid(): bir önceki komutta eklenen kaydın numarası
        public const string MusteriEkle =
            "INSERT INTO Musteriler (Ad, Soyad, Telefon) VALUES ($ad, $soyad, $telefon)";

        public const string PaketEkle = @"
            INSERT INTO Paketler (MusteriId, HizmetId, ToplamSeans, ToplamUcret)
            SELECT COALESCE($musteri, last_insert_rowid()), HizmetId, SeansSayisi, Fiyat
            FROM Hizmetler WHERE HizmetId = $hizmet";

        public const string SeansEkle = @"
            INSERT INTO Seanslar (PaketId, Tarih, Saat, Durum)
            VALUES (COALESCE($paket, last_insert_rowid()), $tarih, $saat, $durum)";
    }
}
