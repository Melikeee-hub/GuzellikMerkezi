namespace GuzellikMerkezi
{
    public class SatisDeposu : Depo<Satis>
    {
        // Satışa ait hiç randevu ve ödeme yoksa true.
        public bool HicKullanilmadi(long id) =>
            Convert.ToInt64(Veritabani.TekDeger(Sorgular.PaketKullanimi, ("$paket", id))) == 0;

        public override void Sil(long id) =>
            Veritabani.Calistir("DELETE FROM Paketler WHERE PaketId = $paket", ("$paket", id));

        protected override void Ekle(Satis satis) => Veritabani.TopluCalistir(new[] { EkleKomutu(satis) });

        // Komutu çalıştırmadan verir; müşteriyle birlikte kaydederken de kullanılır.
        public (string Sql, (string Ad, object? Deger)[] Parametreler) EkleKomutu(Satis satis) =>
            (Sorgular.PaketEkle, new (string, object?)[]
            {
                ("$musteri", satis.MusteriId), ("$hizmet", satis.HizmetId),
                ("$tutar", (double)satis.Tutar), ("$taksit", satis.TaksitSayisi)
            });
    }
}
