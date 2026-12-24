using System.Data;

namespace GuzellikMerkezi
{
    public class MusteriDeposu : Depo<Musteri>
    {
        private const string EkleSql = "INSERT INTO Musteriler (Ad, Soyad, Telefon, Notlar) VALUES ($ad, $soyad, $telefon, $notlar)";

        public Musteri Getir(long id)
        {
            DataRow satir = Veritabani.Listele(
                "SELECT Ad, Soyad, Telefon, Notlar FROM Musteriler WHERE MusteriId = $musteri", ("$musteri", id)).Rows[0];
            return new Musteri
            {
                Id = id, Ad = $"{satir["Ad"]}", Soyad = $"{satir["Soyad"]}",
                Telefon = $"{satir["Telefon"]}", Notlar = $"{satir["Notlar"]}"
            };
        }

        // Aynı telefon iki kişiye yazılamaz.
        public override void Denetle(Musteri musteri)
        {
            base.Denetle(musteri);
            object? sahibi = Veritabani.TekDeger(Sorgular.TelefonSahibi,
                ("$telefon", musteri.Telefon.Replace(" ", "")), ("$musteri", musteri.Id));
            if (sahibi is string kisi) throw new KuralHatasi($"Bu telefon {kisi} adına kayıtlı.");
        }

        // Müşteri ve ilk satışı birlikte kaydedilir: biri hata verirse ikisi de kaydedilmez.
        public void SatislaEkle(Musteri musteri, Satis satis)
        {
            Denetle(musteri);
            var satislar = new SatisDeposu();
            satislar.Denetle(satis);
            Veritabani.TopluCalistir(new[] { (EkleSql, Degerler(musteri)), satislar.EkleKomutu(satis) });
        }

        // Önce müşteriye bağlı kayıtlar, en son müşteri. Hepsi birlikte silinir veya hiçbiri silinmez.
        public override void Sil(long id)
        {
            const string paketleri = "(SELECT PaketId FROM Paketler WHERE MusteriId = $musteri)";
            var p = new (string, object?)[] { ("$musteri", id) };
            Veritabani.TopluCalistir(new[]
            {
                ("DELETE FROM Odemeler WHERE PaketId IN " + paketleri, p),
                ("DELETE FROM Seanslar WHERE PaketId IN " + paketleri, p),
                ("DELETE FROM Paketler WHERE MusteriId = $musteri", p),
                ("DELETE FROM Musteriler WHERE MusteriId = $musteri", p)
            });
        }

        protected override void Ekle(Musteri musteri) => Veritabani.Calistir(EkleSql, Degerler(musteri));

        protected override void Guncelle(Musteri musteri) =>
            Veritabani.Calistir("UPDATE Musteriler SET Ad = $ad, Soyad = $soyad, Telefon = $telefon, Notlar = $notlar "
                + "WHERE MusteriId = $musteri", Degerler(musteri).Append(("$musteri", musteri.Id)).ToArray());

        private static (string Ad, object? Deger)[] Degerler(Musteri m) =>
            new (string, object?)[] { ("$ad", m.Ad), ("$soyad", m.Soyad), ("$telefon", m.Telefon), ("$notlar", m.Notlar) };
    }
}
