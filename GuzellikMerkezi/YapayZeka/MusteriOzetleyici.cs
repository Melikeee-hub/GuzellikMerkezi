using System.Data;
using System.Globalization;

namespace GuzellikMerkezi
{
    // Müşterinin seans, randevu ve ödeme durumunu cümlelerle anlatır.
    // Hangi müşterinin sorulduğunu yapay zekâ anlar; cümleleri ise uygulama kayıtlardan kurar.
    // Küçük modeller "20 seans kaldı" yerine "20 seans tamamlandı" yazabildiği için bu iş ona bırakılmaz.
    public class MusteriOzetleyici
    {
        public string Ozetle(Musteri musteri)
        {
            var satirlar = new List<string> { musteri.TamAd };
            if (musteri.Notlar != null) satirlar.Add($"Not: {musteri.Notlar}");

            DataRowCollection paketler = Veritabani.Listele(Sorgular.MusteriDurumu, ("$musteri", musteri.Id)).Rows;
            if (paketler.Count == 0) satirlar.Add("Henüz aldığı bir işlem yok.");
            foreach (DataRow paket in paketler)
            {
                satirlar.Add("");
                satirlar.Add($"{paket["HizmetAdi"]}");
                satirlar.Add("• " + SeansCumlesi(paket));
                if (RandevuCumlesi(paket) is string randevu) satirlar.Add("• " + randevu);
                satirlar.Add("• " + OdemeCumlesi(paket));
            }
            return string.Join("\n", satirlar);
        }

        private static string SeansCumlesi(DataRow p)
        {
            int toplam = Convert.ToInt32(p["ToplamSeans"]), geldigi = Convert.ToInt32(p["GelinenSeans"]);
            int kalan = Convert.ToInt32(p["KalanSeans"]), gelmedigi = Convert.ToInt32(p["Gelmedigi"]);

            string cumle = kalan <= 0 ? $"{toplam} seansın tamamını kullandı."
                : geldigi == 0 ? $"Henüz hiç gelmedi, {kalan} seansı duruyor."
                : $"{toplam} seanstan {geldigi} tanesine geldi, {kalan} seansı kaldı.";
            return gelmedigi > 0 ? cumle + $" {gelmedigi} randevusuna gelmedi." : cumle;
        }

        // Seansı bitmiş ve randevusu olmayan işlem için söylenecek bir şey yoktur (null).
        private static string? RandevuCumlesi(DataRow p)
        {
            if (p["Siradaki"] is string siradaki)
                return "Sıradaki randevusu: " + DateTime.ParseExact(siradaki, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture)
                    .ToString("d MMMM dddd, HH:mm", Tablo.Turkce);
            return Convert.ToInt32(p["KalanSeans"]) > 0 ? "Verilmiş randevusu yok." : null;
        }

        private static string OdemeCumlesi(DataRow p)
        {
            decimal borc = Convert.ToDecimal(p["KalanBorc"]);
            if (borc <= 0) return "Borcu yok, tamamını ödedi.";

            decimal beklenen = BuAyaKadarBeklenen(p);
            return $"Kalan borcu {Tablo.Para((double)borc)}. "
                + (beklenen > 0 ? $"Bu ay dahil ödemesi gereken {Tablo.Para((double)beklenen)}." : "Bu ay ödemesi gereken yok.");
        }

        // Satış ayından bu aya kadarki taksitlerin ödenmemiş kısmı
        private static decimal BuAyaKadarBeklenen(DataRow p)
        {
            DateTime satis = DateTime.ParseExact($"{p["SatisTarihi"]}", "yyyy-MM-dd", CultureInfo.InvariantCulture);
            int sira = (DateTime.Today.Year - satis.Year) * 12 + DateTime.Today.Month - satis.Month + 1;

            decimal[] taksitler = Taksit.Bol(Convert.ToDecimal(p["ToplamUcret"]), Convert.ToInt32(p["TaksitSayisi"]));
            var odenenler = Veritabani.Listele(Sorgular.TaksitOdemeleri).Rows.Cast<DataRow>()
                .Where(o => Convert.ToInt64(o["PaketId"]) == Convert.ToInt64(p["PaketId"]))
                .ToDictionary(o => Convert.ToInt32(o["TaksitNo"]), o => Convert.ToDecimal(o["Odenen"]));
            return taksitler.Take(sira).Select((tutar, i) => Math.Max(0, tutar - odenenler.GetValueOrDefault(i + 1))).Sum();
        }
    }
}
