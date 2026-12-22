using System;
using System.Data;
using System.IO;
using Microsoft.Data.Sqlite;

namespace GuzellikMerkezi
{
    // Veritabanı ile konuşan tek sınıf. Ekranlar SQL işlerini buradan yapar.
    public static class Veritabani
    {
        private static readonly string Klasor = AppContext.BaseDirectory;
        private static readonly string DosyaYolu = Path.Combine(Klasor, "guzellik_merkezi.db");
        private static readonly string BaglantiMetni =
            new SqliteConnectionStringBuilder { DataSource = DosyaYolu, ForeignKeys = true }.ToString();

        private static readonly (string Ad, object? Deger)[] Bos = Array.Empty<(string, object?)>();

        // Program açılırken çağrılır. Tablolar yoksa SQL dosyasını çalıştırıp oluşturur.
        public static void Hazirla()
        {
            long tabloVarMi = Convert.ToInt64(TekDeger(
                "SELECT COUNT(*) FROM sqlite_master WHERE type = 'table' AND name = 'Musteriler'"));
            if (tabloVarMi == 0)
                TopluCalistir(new[] { (File.ReadAllText(Path.Combine(Klasor, "guzellik_merkezi.sql")), Bos) });

            // user_version: veritabanının sürüm numarası. Yeni hizmetler sadece bir kez eklenir.
            if (Convert.ToInt64(TekDeger("PRAGMA user_version")) < 1)
                TopluCalistir(new[] { (Sorgular.HizmetleriEkle, Bos), ("PRAGMA user_version = 1", Bos) });

            // 2. sürüm: her ödeme hangi taksite ait olduğunu bilir.
            if (Convert.ToInt64(TekDeger("PRAGMA user_version")) < 2)
                TaksitNumarasiEkle();
        }

        // Odemeler tablosuna TaksitNo sütunu ekler ve eski ödemeleri taksitlere dağıtır.
        private static void TaksitNumarasiEkle()
        {
            var komutlar = new List<(string Sql, (string Ad, object? Deger)[] Parametreler)>
            {
                ("ALTER TABLE Odemeler ADD COLUMN TaksitNo INTEGER NOT NULL DEFAULT 1", Bos),
                ("DELETE FROM Odemeler", Bos) // aşağıda taksit numarasıyla yeniden eklenir
            };

            var kalanlar = new Dictionary<long, decimal[]>();
            foreach (DataRow odeme in Listele(Sorgular.EskiOdemeler).Rows)
            {
                long paket = Convert.ToInt64(odeme["PaketId"]);
                if (!kalanlar.ContainsKey(paket))
                    kalanlar[paket] = Taksit.Bol(Convert.ToDecimal(odeme["ToplamUcret"]), Convert.ToInt32(odeme["TaksitSayisi"]));

                foreach (var (no, pay) in Taksit.Paylastir(kalanlar[paket], Convert.ToDecimal(odeme["Tutar"])))
                    komutlar.Add(("INSERT INTO Odemeler (PaketId, Tarih, Tutar, TaksitNo) VALUES ($paket, $tarih, $tutar, $no)",
                        new (string, object?)[] { ("$paket", paket), ("$tarih", odeme["Tarih"]), ("$tutar", (double)pay), ("$no", no) }));
            }
            komutlar.Add(("PRAGMA user_version = 2", Bos));
            TopluCalistir(komutlar);
        }

        // SELECT sorgusu çalıştırır, sonucu tablo olarak verir (listeler için).
        public static DataTable Listele(string sql, params (string Ad, object? Deger)[] parametreler)
        {
            using var baglanti = new SqliteConnection(BaglantiMetni);
            baglanti.Open();
            using var komut = KomutHazirla(sql, baglanti, parametreler);
            using var okuyucu = komut.ExecuteReader();

            var tablo = new DataTable();
            for (int i = 0; i < okuyucu.FieldCount; i++)
                tablo.Columns.Add(okuyucu.GetName(i), typeof(object));

            while (okuyucu.Read())
            {
                var satir = new object[okuyucu.FieldCount];
                okuyucu.GetValues(satir);
                tablo.Rows.Add(satir);
            }
            return tablo;
        }

        // INSERT, UPDATE, DELETE çalıştırır. Etkilenen satır sayısını verir.
        public static int Calistir(string sql, params (string Ad, object? Deger)[] parametreler)
        {
            using var baglanti = new SqliteConnection(BaglantiMetni);
            baglanti.Open();
            using var komut = KomutHazirla(sql, baglanti, parametreler);
            return komut.ExecuteNonQuery();
        }

        // Birbirine bağlı komutları birlikte çalıştırır: biri hata verirse hiçbiri kaydedilmez.
        public static void TopluCalistir(IEnumerable<(string Sql, (string Ad, object? Deger)[] Parametreler)> komutlar)
        {
            using var baglanti = new SqliteConnection(BaglantiMetni);
            baglanti.Open();
            using var islem = baglanti.BeginTransaction();
            foreach (var (sql, parametreler) in komutlar)
            {
                using var komut = KomutHazirla(sql, baglanti, parametreler);
                komut.Transaction = islem;
                komut.ExecuteNonQuery();
            }
            islem.Commit();
        }

        // Tek bir değer getirir (örneğin bir sayı veya toplam).
        public static object? TekDeger(string sql, params (string Ad, object? Deger)[] parametreler)
        {
            using var baglanti = new SqliteConnection(BaglantiMetni);
            baglanti.Open();
            using var komut = KomutHazirla(sql, baglanti, parametreler);
            return komut.ExecuteScalar();
        }

        // Değerleri SQL metnine yapıştırmak yerine parametre olarak ekler (SQL Injection'a karşı).
        private static SqliteCommand KomutHazirla(string sql, SqliteConnection baglanti,
            (string Ad, object? Deger)[] parametreler)
        {
            var komut = new SqliteCommand(sql, baglanti);
            foreach (var (ad, deger) in parametreler)
                komut.Parameters.AddWithValue(ad, deger ?? DBNull.Value);
            return komut;
        }
    }
}
