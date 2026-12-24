using System.Data;
using System.Globalization;

namespace GuzellikMerkezi
{
    public class RandevuDeposu : Depo<Randevu>
    {
        public Randevu Getir(long id)
        {
            DataRow satir = Veritabani.Listele(Sorgular.SeansBilgisi, ("$seans", id)).Rows[0];
            return new Randevu
            {
                Id = id,
                PaketId = Convert.ToInt64(satir["PaketId"]),
                Zaman = DateTime.ParseExact($"{satir["Tarih"]} {satir["Saat"]}", "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture),
                Durum = Enum.Parse<RandevuDurumu>($"{satir["Durum"]}"),
                Musteri = $"{satir["Musteri"]}",
                Islem = $"{satir["HizmetAdi"]}",
                KalanSeans = Convert.ToInt32(satir["KalanSeans"])
            };
        }

        // Satın alınandan fazla randevu verilemez.
        public override void Denetle(Randevu randevu)
        {
            base.Denetle(randevu);
            if (randevu.YeniMi && BosSeans(randevu) <= 0)
                throw new KuralHatasi("Kalan bütün seansları için zaten randevu verilmiş.");

            // Gelmedi olan randevu geri alınırsa yeniden bir seans kullanır
            if (!randevu.YeniMi && randevu.Durum != RandevuDurumu.Gelmedi
                && Getir(randevu.Id).Durum == RandevuDurumu.Gelmedi && BosSeans(randevu) <= 0)
                throw new KuralHatasi("Bu paketin boş seansı kalmamış.");
        }

        // Aynı gün ve saatte bekleyen başka müşteri varsa adını verir.
        public string? AyniSaatteKimVar(Randevu randevu) =>
            Veritabani.TekDeger(Sorgular.SaatDoluMu, ("$tarih", Tarih(randevu)), ("$saat", Saat(randevu)),
                ("$seans", randevu.Id)) as string;

        public override void Sil(long id) =>
            Veritabani.Calistir("DELETE FROM Seanslar WHERE SeansId = $seans", ("$seans", id));

        protected override void Ekle(Randevu randevu) => Veritabani.Calistir(
            "INSERT INTO Seanslar (PaketId, Tarih, Saat, Durum) VALUES ($paket, $tarih, $saat, $durum)",
            Degerler(randevu).Append(("$paket", randevu.PaketId)).ToArray());

        protected override void Guncelle(Randevu randevu) => Veritabani.Calistir(
            "UPDATE Seanslar SET Tarih = $tarih, Saat = $saat, Durum = $durum WHERE SeansId = $seans",
            Degerler(randevu).Append(("$seans", randevu.Id)).ToArray());

        private static long BosSeans(Randevu randevu) =>
            Convert.ToInt64(Veritabani.TekDeger(Sorgular.BosSeans, ("$paket", randevu.PaketId)));

        private static (string Ad, object? Deger)[] Degerler(Randevu r) =>
            new (string, object?)[] { ("$tarih", Tarih(r)), ("$saat", Saat(r)), ("$durum", r.Durum.ToString()) };

        private static string Tarih(Randevu r) => r.Zaman.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        private static string Saat(Randevu r) => r.Zaman.ToString("HH:mm", CultureInfo.InvariantCulture);
    }
}
