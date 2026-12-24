using System.Data;
using System.Globalization;
using System.Text.Json;

namespace GuzellikMerkezi
{
    // "Ayşe Örnek yarın saat 3'te lazere gelecek" cümlesini randevuya çevirir.
    // Yapay zekâ sadece cümleyi parçalara ayırır; müşteriyi ve işlemi veritabanından biz buluruz.
    public class RandevuYorumlayici
    {
        private const int GunSayisi = 30; // en fazla kaç gün sonrası yazılabilir

        private readonly IYapayZeka yapayZeka;

        public RandevuYorumlayici(IYapayZeka yapayZeka) => this.yapayZeka = yapayZeka;

        public async Task<RandevuIstegi> YorumlaAsync(string cumle, CancellationToken iptal)
        {
            string cevap = await yapayZeka.SorAsync(Yonerge(), cumle, Bicim(), iptal);
            try
            {
                using JsonDocument belge = JsonDocument.Parse(cevap);
                string Oku(string ad) => belge.RootElement.GetProperty(ad).GetString() ?? "";
                return Eslestir(cumle, Oku("musteri"), Oku("islem"), Oku("gun"), Oku("saat"));
            }
            catch (Exception hata) when (hata is JsonException or KeyNotFoundException or InvalidOperationException)
            {
                throw new KuralHatasi("Cümle anlaşılamadı. Biraz daha açık yazıp yeniden deneyin.");
            }
        }

        // --- Yapay zekâya gönderilenler ---

        private static string Yonerge()
        {
            // Küçük modeller tarih hesabında yanılabilir, bu yüzden takvimi hazır veriyoruz
            var takvim = Enumerable.Range(0, GunSayisi).Select(i =>
            {
                DateTime gun = DateTime.Today.AddDays(i);
                string ek = i switch { 0 => " (bugün)", 1 => " (yarın)", 2 => " (öbür gün)", _ => "" };
                return $"{TarihYaz(gun)} = {gun.ToString("d MMMM dddd", Tablo.Turkce)}{ek}";
            });
            return "Bir güzellik merkezinde randevu cümlelerini parçalara ayırıyorsun. Sadece JSON döndür.\n"
                + "musteri: gelecek kişinin adı ve varsa soyadı, eksiz (\"Ayşe'ye\" -> \"Ayşe\").\n"
                + "islem: yapılacak işlem (\"lazere\" -> \"lazer\").\n"
                + "gun: takvimdeki tarih. Sadece gün adı yazıldıysa en yakın olanı.\n"
                + "saat: merkez 09:00 - 19:30 arası açık, \"3\" 15:00 demektir, \"iki buçuk\" 14:30 demektir.\n"
                + "Cümlede yazmayan bilgiyi uydurma, boş yazı (\"\") bırak.\n\n"
                + "Takvim:\n" + string.Join("\n", takvim);
        }

        // Cevabın şablonu: gün ve saat sadece bu listelerden seçilebilir, başka bir şey yazılamaz.
        private static object Bicim()
        {
            var gunler = Enumerable.Range(0, GunSayisi).Select(i => TarihYaz(DateTime.Today.AddDays(i))).Append("").ToArray();
            var saatler = Enumerable.Range(18, 22).Select(i => $"{i / 2:00}:{i % 2 * 30:00}").Append("").ToArray();
            return new
            {
                type = "object",
                properties = new Dictionary<string, object>
                {
                    ["musteri"] = new { type = "string" },
                    ["islem"] = new { type = "string" },
                    ["gun"] = new Dictionary<string, object> { ["type"] = "string", ["enum"] = gunler },
                    ["saat"] = new Dictionary<string, object> { ["type"] = "string", ["enum"] = saatler }
                },
                required = new[] { "musteri", "islem", "gun", "saat" }
            };
        }

        // --- Gelen cevabın kontrolü ---

        private static RandevuIstegi Eslestir(string cumle, string musteri, string islem, string gun, string saat)
        {
            var istek = new RandevuIstegi { Saat = saat == "" ? null : saat };
            if (istek.Saat == null) istek.Eksikler.Add("Saat anlaşılamadı.");

            istek.Gun = GunBul(cumle, gun);
            if (istek.Gun == null) istek.Eksikler.Add("Gün anlaşılamadı.");

            MusteriBul(cumle, musteri, istek);
            if (istek.MusteriId != null) IslemBul(islem, istek);
            return istek;
        }

        // Cümlede bugün, yarın veya öbür gün geçiyorsa yapay zekânın hesabına değil takvime güveniriz.
        private static DateTime? GunBul(string cumle, string gun)
        {
            string sade = Sadelestir(cumle);
            var gecenler = new[] { "bugun", "yarin", "obur gun" }
                .Select((yazi, fark) => (yazi, fark)).Where(g => sade.Contains(g.yazi)).ToList();
            if (gecenler.Count == 1) return DateTime.Today.AddDays(gecenler[0].fark);

            return DateTime.TryParseExact(gun, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime tarih)
                ? tarih : null;
        }

        private static void MusteriBul(string cumle, string ad, RandevuIstegi istek)
        {
            string sadeCumle = Sadelestir(cumle);
            var aranan = Kelimeler(ad).Where(k => k is not ("hanim" or "bey")).ToList();
            // Cümlede hiç geçmeyen bir ad uydurduysa kabul etme
            if (aranan.Count == 0 || !aranan.All(k => sadeCumle.Contains(k)))
            {
                istek.Eksikler.Add("Müşteri adı anlaşılamadı.");
                return;
            }

            // Yazılan her kelime müşterinin adında veya soyadında olmalı
            var bulunanlar = Veritabani.Listele("SELECT MusteriId, Ad || ' ' || Soyad AS TamAd FROM Musteriler")
                .Rows.Cast<DataRow>()
                .Where(m => aranan.All(Kelimeler($"{m["TamAd"]}").Contains)).ToList();

            if (bulunanlar.Count == 1) istek.MusteriId = Convert.ToInt64(bulunanlar[0]["MusteriId"]);
            else istek.Eksikler.Add(bulunanlar.Count == 0
                ? $"\"{ad}\" adında kayıtlı müşteri yok."
                : $"\"{ad}\" adında {bulunanlar.Count} müşteri var, listeden seçin.");
        }

        // Müşterinin seansı kalan işlemleri arasından cümledekine en çok benzeyeni bulur.
        private static void IslemBul(string islem, RandevuIstegi istek)
        {
            var paketler = Veritabani.Listele(Sorgular.PaketSecimi, ("$musteri", istek.MusteriId)).Rows.Cast<DataRow>().ToList();
            if (paketler.Count == 0) { istek.Eksikler.Add("Bu müşterinin kalan seansı yok."); return; }

            var aranan = Kelimeler(islem);
            if (aranan.Count > 0)
            {
                var puanli = paketler.Select(p => (Paket: p, Puan: aranan.Count(a => Kelimeler($"{p["Aciklama"]}").Any(k => Benziyor(a, k)))))
                    .ToList();
                int enYuksek = puanli.Max(p => p.Puan);
                if (enYuksek == 0) { istek.Eksikler.Add($"Müşterinin \"{islem}\" için kalan seansı yok."); return; }
                paketler = puanli.Where(p => p.Puan == enYuksek).Select(p => p.Paket).ToList();
            }

            if (paketler.Count == 1) istek.PaketId = Convert.ToInt64(paketler[0]["Anahtar"]);
            else istek.Eksikler.Add("Birden fazla uygun işlemi var, listeden seçin.");
        }

        // "lazere" ile "lazer" aynı sayılır; kısa kelimeler birebir aynı olmalı.
        private static bool Benziyor(string a, string b) =>
            a == b || (Math.Min(a.Length, b.Length) >= 4 && (a.StartsWith(b) || b.StartsWith(a)));

        private static List<string> Kelimeler(string yazi) =>
            Sadelestir(yazi).Split(new[] { ' ', ',', '.', '(', ')', '-' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(k => k.Split('\'', '’')[0]) // Ayşe'ye -> Ayşe
                .Where(k => k is not ("" or "seans" or "paketi" or "kaldi") && !k.All(char.IsDigit)).ToList();

        // Küçük harfe çevirir ve Türkçe harfleri sadeleştirir: "ayse" yazan "Ayşe"yi bulabilsin.
        private static string Sadelestir(string yazi) =>
            yazi.ToLower(Tablo.Turkce).Replace('ı', 'i').Replace('ş', 's').Replace('ç', 'c')
                .Replace('ğ', 'g').Replace('ö', 'o').Replace('ü', 'u');

        private static string TarihYaz(DateTime gun) => gun.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
    }
}
