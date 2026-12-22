namespace GuzellikMerkezi
{
    // Ekranların SQL sorguları. CAST ... AS REAL: tutarlar hep ondalıklı sayı gelsin diye.
    public static class Sorgular
    {
        // Birden çok işlem alan müşteri, her işlem için bir satırda görünür.
        public const string Musteriler = @"
            SELECT m.Ad || ' ' || m.Soyad AS [Müşteri], m.Telefon,
                   o.HizmetAdi AS [Aldığı İşlem], o.ToplamSeans AS [Seans Sayısı],
                   CAST(o.ToplamUcret AS REAL) AS [Toplam Ücret]
            FROM Musteriler m
            LEFT JOIN PaketOzeti o ON o.MusteriId = m.MusteriId
            ORDER BY m.Ad, m.Soyad, o.PaketId";

        public const string Hizmetler = @"
            SELECT HizmetAdi AS [Hizmet], SeansSayisi AS [Seans Sayısı], CAST(Fiyat AS REAL) AS [Fiyat]
            FROM Hizmetler
            ORDER BY HizmetAdi";

        // Ödeyeceği Tutar: sıradaki taksit. Son taksitse kalan borcun tamamı.
        public const string Seanslar = @"
            SELECT s.Tarih, s.Saat, o.Musteri AS [Müşteri], o.HizmetAdi AS [Ne İçin Geliyor],
                   CAST(CASE
                       WHEN o.KalanBorc <= 0 THEN 0
                       WHEN CAST((o.Odenen + 0.001) / o.Taksit AS INTEGER) + 1 >= o.TaksitSayisi THEN o.KalanBorc
                       ELSE ROUND((CAST((o.Odenen + 0.001) / o.Taksit AS INTEGER) + 1) * o.Taksit - o.Odenen, 2)
                   END AS REAL) AS [Ödeyeceği Tutar],
                   s.Durum
            FROM Seanslar s
            JOIN (SELECT *, ROUND(ToplamUcret * 1.0 / TaksitSayisi, 2) AS Taksit FROM PaketOzeti) o
                 ON o.PaketId = s.PaketId
            ORDER BY s.Tarih DESC, s.Saat";

        // Adı Id ile biten sütunlar ekranda gizlenir, taksit hesabında kullanılır.
        public const string Odemeler = @"
            SELECT PaketId, SatisTarihi AS SatisId, Odenen AS OdenenId,
                   Musteri AS [Müşteri], HizmetAdi AS [Aldığı İşlem],
                   CAST(ToplamUcret AS REAL) AS [Toplam Ücret], TaksitSayisi AS [Taksit Sayısı]
            FROM PaketOzeti
            ORDER BY Musteri, PaketId";

        // Fiyatlar örnektir. INSERT OR IGNORE: aynı adlı hizmet varsa ikinci kez eklenmez.
        public const string HizmetleriEkle = @"
            UPDATE Hizmetler SET HizmetAdi = '8 Seans Lazer Epilasyon Paketi' WHERE HizmetAdi = 'Lazer Epilasyon';
            UPDATE Hizmetler SET HizmetAdi = '4 Seans Cilt Bakımı Paketi' WHERE HizmetAdi = 'Cilt Bakımı';
            INSERT OR IGNORE INTO Hizmetler (HizmetAdi, SeansSayisi, Fiyat) VALUES
                ('10 Seans Lazer Epilasyon Paketi', 10, 7500),
                ('20 Seans Lazer Epilasyon Paketi', 20, 13000),
                ('Tek Bölge Lazer', 1, 400),
                ('Tüm Vücut Lazer (Tek Seans)', 1, 1000),
                ('6 Seans Yüz Lazer Paketi', 6, 1800),
                ('Yüz Lifting', 1, 2500),
                ('Kaş Lifting', 1, 600),
                ('Kirpik Lifting', 1, 700),
                ('Cilt Bakımı (Tek Seans)', 1, 900),
                ('Hydrafacial', 1, 1200),
                ('4 Seans Leke Bakımı Paketi', 4, 4000),
                ('10 Seans Bölgesel İncelme Paketi', 10, 8000),
                ('10 Seans G5 Masajı Paketi', 10, 4500),
                ('İpek Kirpik', 1, 900),
                ('Protez Tırnak', 1, 1000),
                ('Kalıcı Oje', 1, 400),
                ('Manikür', 1, 300),
                ('Pedikür', 1, 400);";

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
            INSERT INTO Paketler (MusteriId, HizmetId, ToplamSeans, ToplamUcret, TaksitSayisi)
            SELECT COALESCE($musteri, last_insert_rowid()), HizmetId, SeansSayisi, Fiyat, $taksit
            FROM Hizmetler WHERE HizmetId = $hizmet";

        public const string SeansEkle = @"
            INSERT INTO Seanslar (PaketId, Tarih, Saat, Durum)
            VALUES (COALESCE($paket, last_insert_rowid()), $tarih, $saat, $durum)";
    }
}
