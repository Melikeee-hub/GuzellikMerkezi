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
            SELECT s.Saat, o.Musteri AS [Müşteri], o.Telefon, o.HizmetAdi AS [Hizmet], s.Durum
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
    }
}
