using System.Data;
using System.Globalization;
using System.Text.RegularExpressions;

namespace GuzellikMerkezi
{
    // Müşterinin durumunu birkaç cümleyle özetler.
    // Bütün sayıları uygulama hesaplar, yapay zekâ sadece bunları okunur cümlelere çevirir.
    public class MusteriOzetleyici
    {
        private const string Yonerge =
            "Güzellik merkezi çalışanına bir müşterinin durumunu Türkçe olarak 2-3 kısa cümleyle anlat.\n"
            + "Sadece verilen bilgileri kullan. Sayıları ve tarihleri rakamla, aynen yaz; hesap yapma.\n"
            + "Yorum, öneri veya yeni bilgi ekleme. Düz yazı yaz; başlık, liste ve işaret kullanma.";

        private readonly IYapayZeka yapayZeka;

        public MusteriOzetleyici(IYapayZeka yapayZeka) => this.yapayZeka = yapayZeka;

        public async Task<string> OzetleAsync(string bilgiler, CancellationToken iptal)
        {
            string ozet = (await yapayZeka.SorAsync(Yonerge, bilgiler, null, iptal)).Trim();
            // Bilgilerde olmayan bir sayı yazdıysa özete güvenilmez
            if (ozet == "" || Sayilar(ozet).Except(Sayilar(bilgiler)).Any())
                throw new KuralHatasi("Yapay zekâ bu özette hata yaptı, o yüzden gösterilmiyor. Doğru bilgiler aşağıda.");
            return ozet;
        }

        // Veritabanındaki kayıtlardan bilgi satırlarını hazırlar.
        public string BilgileriTopla(Musteri musteri)
        {
            var satirlar = new List<string> { $"Müşteri: {musteri.TamAd}" };
            if (musteri.Notlar != null) satirlar.Add($"Not: {musteri.Notlar}");

            DataRowCollection paketler = Veritabani.Listele(Sorgular.MusteriDurumu, ("$musteri", musteri.Id)).Rows;
            if (paketler.Count == 0) satirlar.Add("Henüz aldığı bir işlem yok.");
            foreach (DataRow paket in paketler) satirlar.AddRange(PaketSatirlari(paket));
            return string.Join("\n", satirlar);
        }

        private static IEnumerable<string> PaketSatirlari(DataRow p)
        {
            yield return "";
            yield return $"Aldığı işlem: {p["HizmetAdi"]}";
            yield return $"Seans: toplam {p["ToplamSeans"]}, geldiği {p["GelinenSeans"]}, kalan {p["KalanSeans"]}";
            if (Convert.ToInt32(p["Gelmedigi"]) > 0) yield return $"Gelmediği randevu sayısı: {p["Gelmedigi"]}";
            if (p["Siradaki"] is string siradaki)
                yield return "Sıradaki randevusu: " + DateTime.ParseExact(siradaki, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture)
                    .ToString("d MMMM dddd, HH:mm", Tablo.Turkce);
            else if (Convert.ToInt32(p["KalanSeans"]) > 0) yield return "Sıradaki randevusu: yok";

            decimal borc = Convert.ToDecimal(p["KalanBorc"]);
            if (borc <= 0) { yield return "Ödeme: tamamı ödendi"; yield break; }
            yield return $"Kalan borcu: {Tablo.Para((double)borc)}";
            decimal beklenen = BuAyaKadarBeklenen(p);
            yield return beklenen > 0 ? $"Bu ay dahil ödemesi gereken: {Tablo.Para((double)beklenen)}" : "Bu ayın ödemesi: tamam";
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

        // Yazıdaki sayılar: "4.000,00 TL, 25 Aralık 15:00" -> 4000, 25, 15, 0
        private static HashSet<decimal> Sayilar(string yazi) =>
            Regex.Matches(yazi, @"\d+(\.\d{3})*(,\d+)?")
                .Select(s => decimal.Parse(s.Value, NumberStyles.Number, Tablo.Turkce)).ToHashSet();
    }
}
