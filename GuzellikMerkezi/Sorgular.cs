namespace GuzellikMerkezi
{
    // Ekranların SQL sorguları. CAST ... AS REAL: tutarlar hep ondalıklı sayı gelsin diye.
    public static class Sorgular
    {
        // Birden çok işlem alan müşteri, her işlem için bir satırda görünür.
        public const string Musteriler = @"
            SELECT m.MusteriId, m.Ad || ' ' || m.Soyad AS [Müşteri], m.Telefon,
                   o.HizmetAdi AS [Aldığı İşlem], o.ToplamSeans AS [Seans Sayısı],
                   CAST(o.ToplamUcret AS REAL) AS [Toplam Ücret]
            FROM Musteriler m
            LEFT JOIN PaketOzeti o ON o.MusteriId = m.MusteriId
            ORDER BY m.Ad, m.Soyad, o.PaketId";

        // Boşluk, tire ve başındaki 0 / +90 farkı önemsenmesin diye son 10 rakam karşılaştırılır.
        public const string TelefonSahibi = @"
            SELECT Ad || ' ' || Soyad
            FROM Musteriler
            WHERE substr(replace(replace(replace(replace(Telefon, ' ', ''), '-', ''), '(', ''), ')', ''), -10)
                  = substr($telefon, -10)
              AND MusteriId <> $musteri
            LIMIT 1";

        public const string MusteriKayitlari = @"
            SELECT (SELECT COUNT(*) FROM PaketOzeti WHERE MusteriId = $musteri) AS Islem,
                   (SELECT COUNT(*) FROM Seanslar s JOIN Paketler p ON p.PaketId = s.PaketId
                     WHERE p.MusteriId = $musteri) AS Seans,
                   (SELECT COUNT(*) FROM Odemeler o JOIN Paketler p ON p.PaketId = o.PaketId
                     WHERE p.MusteriId = $musteri) AS Odeme,
                   (SELECT COALESCE(SUM(KalanBorc), 0) FROM PaketOzeti WHERE MusteriId = $musteri) AS Borc";

        // Müşteri özeti için: her satışın seans, randevu ve ödeme durumu
        public const string MusteriDurumu = @"
            SELECT o.*,
                   (SELECT COUNT(*) FROM Seanslar s
                     WHERE s.PaketId = o.PaketId AND s.Durum = 'Gelmedi') AS Gelmedigi,
                   (SELECT MIN(s.Tarih || ' ' || s.Saat) FROM Seanslar s
                     WHERE s.PaketId = o.PaketId AND s.Durum = 'Bekliyor') AS Siradaki
            FROM PaketOzeti o
            WHERE o.MusteriId = $musteri
            ORDER BY o.PaketId";

        public const string Hizmetler = @"
            SELECT HizmetId, HizmetAdi AS [Hizmet], SeansSayisi AS [Seans Sayısı], CAST(Fiyat AS REAL) AS [Fiyat]
            FROM Hizmetler
            ORDER BY HizmetAdi";

        // Hangi paketin hangi taksitine toplam ne kadar ödendi?
        public const string TaksitOdemeleri = @"
            SELECT PaketId, TaksitNo, SUM(Tutar) AS Odenen
            FROM Odemeler
            GROUP BY PaketId, TaksitNo";

        public const string EskiOdemeler = @"
            SELECT d.PaketId, d.Tarih, d.Tutar, p.ToplamUcret, p.TaksitSayisi
            FROM Odemeler d
            JOIN Paketler p ON p.PaketId = d.PaketId
            ORDER BY d.OdemeId";

        // Paketteki seans + ödeme sayısı. 0 ise paket hiç kullanılmamıştır.
        public const string PaketKullanimi = @"
            SELECT (SELECT COUNT(*) FROM Seanslar WHERE PaketId = $paket)
                 + (SELECT COUNT(*) FROM Odemeler WHERE PaketId = $paket)";

        public const string TaksitGecmisi = @"
            SELECT OdemeId, Tarih, CAST(Tutar AS REAL) AS [Tutar]
            FROM Odemeler
            WHERE PaketId = $paket AND TaksitNo = $no
            ORDER BY OdemeId";

        // Adı Id ile biten sütunlar ekranda gizlenir, taksit hesabında kullanılır.
        public const string Odemeler = @"
            SELECT PaketId, SatisTarihi AS SatisId,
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

        // --- Randevu ve satış pencereleri ---

        public const string MusteriSecimi = @"
            SELECT MusteriId AS Anahtar, Ad || ' ' || Soyad || ' - ' || Telefon AS Aciklama
            FROM Musteriler
            ORDER BY Ad, Soyad";

        // Kacinci: aynı paketin daha önceki seansları + 1. Gelmediği günler sayılmaz.
        // Odeyecegi: randevu ayına kadarki taksitlerin toplamı - o taksitlere yapılan ödemeler.
        // Sira: randevu ayı, satıştan itibaren kaçıncı taksit ayı? (satış ayı = 1)
        public const string GununRandevulari = @"
            SELECT SeansId, Saat, Durum, Musteri, HizmetAdi, ToplamSeans,
                   1 + (SELECT COUNT(*) FROM Seanslar x
                        WHERE x.PaketId = r.PaketId AND x.Durum <> 'Gelmedi'
                          AND x.Tarih || x.Saat < r.Tarih || r.Saat) AS Kacinci,
                   MAX(0, ROUND(CASE WHEN Sira >= TaksitSayisi THEN ToplamUcret
                                     ELSE Sira * ROUND(ToplamUcret * 1.0 / TaksitSayisi, 2)
                                END - (SELECT COALESCE(SUM(d.Tutar), 0) FROM Odemeler d
                                       WHERE d.PaketId = r.PaketId AND d.TaksitNo <= r.Sira), 2)) AS Odeyecegi
            FROM (SELECT s.SeansId, s.Tarih, s.Saat, s.Durum, o.*,
                         MAX(1, (strftime('%Y', s.Tarih) - strftime('%Y', o.SatisTarihi)) * 12
                              + strftime('%m', s.Tarih) - strftime('%m', o.SatisTarihi) + 1) AS Sira
                  FROM Seanslar s
                  JOIN PaketOzeti o ON o.PaketId = s.PaketId
                  WHERE s.Tarih = $gun) r
            ORDER BY Saat, SeansId";

        public const string SeansBilgisi = @"
            SELECT s.PaketId, s.Tarih, s.Saat, s.Durum, o.Musteri, o.HizmetAdi, o.KalanSeans
            FROM Seanslar s
            JOIN PaketOzeti o ON o.PaketId = s.PaketId
            WHERE s.SeansId = $seans";

        public const string PaketSecimi = @"
            SELECT PaketId AS Anahtar, HizmetAdi || ' (' || KalanSeans || ' seans kaldı)' AS Aciklama
            FROM PaketOzeti
            WHERE MusteriId = $musteri AND KalanSeans > 0
            ORDER BY PaketId";

        // Kalan seanslardan bekleyen randevular da düşülür, yoksa fazla randevu verilebilirdi.
        public const string BosSeans = @"
            SELECT KalanSeans - (SELECT COUNT(*) FROM Seanslar WHERE PaketId = $paket AND Durum = 'Bekliyor')
            FROM PaketOzeti
            WHERE PaketId = $paket";

        public const string SaatDoluMu = @"
            SELECT o.Musteri
            FROM Seanslar s
            JOIN PaketOzeti o ON o.PaketId = s.PaketId
            WHERE s.Tarih = $tarih AND s.Saat = $saat AND s.Durum = 'Bekliyor' AND s.SeansId <> $seans
            LIMIT 1";

        // Günü geçtiği hâlde gelmeyenler kendiliğinden Gelmedi olur.
        public const string GelmeyenleriIsaretle = @"
            UPDATE Seanslar SET Durum = 'Gelmedi'
            WHERE Durum = 'Bekliyor' AND Tarih < date('now','localtime')";

        // Tutarı kullanıcı girer (indirim yapılmış olabilir).
        // last_insert_rowid(): aynı anda eklenen yeni müşterinin numarası
        public const string PaketEkle = @"
            INSERT INTO Paketler (MusteriId, HizmetId, ToplamSeans, ToplamUcret, TaksitSayisi)
            SELECT COALESCE($musteri, last_insert_rowid()), HizmetId, SeansSayisi, $tutar, $taksit
            FROM Hizmetler WHERE HizmetId = $hizmet";

        public const string IslemSecimi = @"
            SELECT HizmetId AS Anahtar, HizmetAdi || ' (' || SeansSayisi || ' seans)' AS Aciklama
            FROM Hizmetler
            ORDER BY HizmetAdi";
    }
}
