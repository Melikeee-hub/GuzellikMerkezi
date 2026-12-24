using System.Data;

namespace GuzellikMerkezi
{
    public class HizmetDeposu : Depo<Hizmet>
    {
        public Hizmet Getir(long id)
        {
            DataRow satir = Veritabani.Listele(
                "SELECT HizmetAdi, SeansSayisi, Fiyat FROM Hizmetler WHERE HizmetId = $hizmet", ("$hizmet", id)).Rows[0];
            return new Hizmet
            {
                Id = id, Ad = $"{satir["HizmetAdi"]}",
                SeansSayisi = Convert.ToDecimal(satir["SeansSayisi"]), Fiyat = Convert.ToDecimal(satir["Fiyat"])
            };
        }

        public override void Denetle(Hizmet hizmet)
        {
            base.Denetle(hizmet);
            long ayniAd = Convert.ToInt64(Veritabani.TekDeger(
                "SELECT COUNT(*) FROM Hizmetler WHERE HizmetAdi = $ad AND HizmetId <> $hizmet",
                ("$ad", hizmet.Ad), ("$hizmet", hizmet.Id)));
            if (ayniAd > 0) throw new KuralHatasi("Bu adda bir hizmet zaten var.");
        }

        // Satılmış hizmet silinirse müşterinin kaydı eksik kalır, o yüzden önce buna bakılır.
        public long KacKezSatildi(long id) => Convert.ToInt64(Veritabani.TekDeger(
            "SELECT COUNT(*) FROM Paketler WHERE HizmetId = $hizmet", ("$hizmet", id)));

        public override void Sil(long id) =>
            Veritabani.Calistir("DELETE FROM Hizmetler WHERE HizmetId = $hizmet", ("$hizmet", id));

        protected override void Ekle(Hizmet hizmet) => Veritabani.Calistir(
            "INSERT INTO Hizmetler (HizmetAdi, SeansSayisi, Fiyat) VALUES ($ad, $seans, $fiyat)", Degerler(hizmet));

        // Eski satışlar kendi seans ve tutarını sakladığı için bu değişiklikten etkilenmez.
        protected override void Guncelle(Hizmet hizmet) => Veritabani.Calistir(
            "UPDATE Hizmetler SET HizmetAdi = $ad, SeansSayisi = $seans, Fiyat = $fiyat WHERE HizmetId = $hizmet",
            Degerler(hizmet).Append(("$hizmet", hizmet.Id)).ToArray());

        private static (string Ad, object? Deger)[] Degerler(Hizmet h) =>
            new (string, object?)[] { ("$ad", h.Ad), ("$seans", (long)h.SeansSayisi), ("$fiyat", (double)h.Fiyat) };
    }
}
