using System.Globalization;
using System.Text.RegularExpressions;

namespace GuzellikMerkezi
{
    // Yapay zekâ sınıflarının ortak yazı işleri: sadeleştirme, benzerlik ve sayı kontrolü.
    public static class Metin
    {
        // Küçük harfe çevirir ve Türkçe harfleri sadeleştirir: "ayse" yazan "Ayşe"yi bulabilsin.
        public static string Sadelestir(string yazi) =>
            yazi.ToLower(Tablo.Turkce).Replace('ı', 'i').Replace('ş', 's').Replace('ç', 'c')
                .Replace('ğ', 'g').Replace('ö', 'o').Replace('ü', 'u');

        // Yazıyı aranabilir kelimelere böler. Sayıları ve her pakette geçen kelimeleri atar.
        public static List<string> Kelimeler(string yazi) =>
            Sadelestir(yazi).Split(new[] { ' ', ',', '.', '(', ')', '-', '?' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(k => k.Split('\'', '’')[0]) // Ayşe'ye -> Ayşe
                .Where(k => k is not ("" or "seans" or "tek" or "paketi" or "kaldi") && !k.All(char.IsDigit)).ToList();

        // Aranan kelimelerden kaçı bu yazıda geçiyor?
        public static int BenzerlikPuani(List<string> aranan, string yazi)
        {
            var kelimeler = Kelimeler(yazi);
            return aranan.Count(a => kelimeler.Any(k => Benziyor(a, k)));
        }

        // Yapay zekâ, kendisine verilmeyen bir sayı yazmış mı?
        public static bool UydurmaSayiVar(string cevap, string verilenler) =>
            Sayilar(cevap).Except(Sayilar(verilenler)).Any();

        // "lazere" ile "lazer" aynı sayılır; kısa kelimeler birebir aynı olmalı.
        private static bool Benziyor(string a, string b) =>
            a == b || (Math.Min(a.Length, b.Length) >= 4 && (a.StartsWith(b) || b.StartsWith(a)));

        // Yazıdaki sayılar: "4.000,00 TL, 25 Aralık 15:00" -> 4000, 25, 15, 0
        private static HashSet<decimal> Sayilar(string yazi) =>
            Regex.Matches(yazi, @"\d+(\.\d{3})*(,\d+)?")
                .Select(s => decimal.Parse(s.Value, NumberStyles.Number, Tablo.Turkce)).ToHashSet();
    }
}
