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

        private static readonly string[] IslemOlmayanlar =
            { "randevu", "randevusu", "gelecek", "gelsin", "gelir", "geliyor", "saat", "bugun", "yarin", "hanim", "bey", "islem" };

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
                + "islem: yapılacak işlem (\"lazere\" -> \"lazer\"). Cümlede işlem yazmıyorsa boş bırak, kişinin adını yazma.\n"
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

            (istek.MusteriId, string eksik) = MusteriBulucu.Bul(cumle, musteri);
            if (istek.MusteriId is not long id) { istek.Eksikler.Add(eksik); return istek; }

            istek.MusteriAdi = new MusteriDeposu().Getir(id).TamAd;
            IslemBul(cumle, islem, istek);
            return istek;
        }

        // Cümlede bugün, yarın veya öbür gün geçiyorsa yapay zekânın hesabına değil takvime güveniriz.
        private static DateTime? GunBul(string cumle, string gun)
        {
            string sade = Metin.Sadelestir(cumle);
            var gecenler = new[] { "bugun", "yarin", "obur gun" }
                .Select((yazi, fark) => (yazi, fark)).Where(g => sade.Contains(g.yazi)).ToList();
            if (gecenler.Count == 1) return DateTime.Today.AddDays(gecenler[0].fark);

            return DateTime.TryParseExact(gun, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime tarih)
                ? tarih : null;
        }

        // Müşterinin seansı kalan işlemleri arasından cümledekine en çok benzeyeni bulur.
        private static void IslemBul(string cumle, string islem, RandevuIstegi istek)
        {
            var paketler = Veritabani.Listele(Sorgular.PaketSecimi, ("$musteri", istek.MusteriId)).Rows.Cast<DataRow>().ToList();
            if (paketler.Count == 0) { istek.Eksikler.Add("Bu müşterinin kalan seansı yok."); return; }

            // Cümlede işlem yazmıyorsa yapay zekâ boş bırakmak yerine müşterinin adını veya "randevu" gibi
            // bir kelimeyi yazabiliyor. Bunları ve cümlede hiç geçmeyen kelimeleri dikkate alma.
            string sadeCumle = Metin.Sadelestir(cumle);
            var sayilmayan = Metin.Kelimeler(istek.MusteriAdi).Concat(IslemOlmayanlar).ToList();
            var aranan = Metin.Kelimeler(islem).Where(k => sadeCumle.Contains(k) && !sayilmayan.Contains(k)).ToList();
            if (aranan.Count > 0)
            {
                var puanli = paketler.Select(p => (Paket: p, Puan: Metin.BenzerlikPuani(aranan, $"{p["Aciklama"]}"))).ToList();
                int enYuksek = puanli.Max(p => p.Puan);
                if (enYuksek == 0) { istek.Eksikler.Add($"Müşterinin \"{islem}\" için kalan seansı yok."); return; }
                paketler = puanli.Where(p => p.Puan == enYuksek).Select(p => p.Paket).ToList();
            }

            if (paketler.Count == 1)
            {
                istek.PaketId = Convert.ToInt64(paketler[0]["Anahtar"]);
                istek.IslemAdi = $"{paketler[0]["Aciklama"]}";
            }
            else istek.Eksikler.Add("Birden fazla uygun işlemi var, listeden seçin.");
        }

        private static string TarihYaz(DateTime gun) => gun.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
    }
}
