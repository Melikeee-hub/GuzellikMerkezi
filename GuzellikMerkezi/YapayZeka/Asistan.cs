using System.Text.Json;

namespace GuzellikMerkezi
{
    public enum AsistanIsi { Randevu, Ozet, Diger }

    // Asistanın cevabı. Randevu doluysa ekran onay düğmesi gösterir.
    public class AsistanCevabi
    {
        public string Yazi { get; init; } = "";
        public RandevuIstegi? Randevu { get; init; }
    }

    // Sohbetin beyni: önce ne istendiğini anlar, sonra işi o konunun sınıfına verir.
    public class Asistan
    {
        public const string Yardim = "Şunları yapabilirim:\n"
            + "• Randevu: Ayşe Örnek yarın saat 3'te lazere gelecek\n"
            + "• Özet: Zeynep'in durumu nedir?";

        private const string Yonerge =
            "Güzellik merkezi çalışanının cümlesini sınıflandır. Sadece JSON döndür.\n"
            + "is değerleri:\n"
            + "Randevu: yeni randevu verilecek (\"Ayşe yarın 3'te gelecek\", \"Elif'e salıya lazer yaz\").\n"
            + "Ozet: bir müşterinin durumu, borcu, seansı veya randevusu soruluyor (\"Zeynep'in borcu var mı\").\n"
            + "Diger: bunların hiçbiri değil.\n"
            + "musteri: cümlede geçen müşteri adı ve varsa soyadı, eksiz (\"Zeynep'in\" -> \"Zeynep\"). Yoksa boş bırak.";

        private static readonly object Bicim = new
        {
            type = "object",
            properties = new Dictionary<string, object>
            {
                ["is"] = new Dictionary<string, object> { ["type"] = "string", ["enum"] = Enum.GetNames<AsistanIsi>() },
                ["musteri"] = new { type = "string" }
            },
            required = new[] { "is", "musteri" }
        };

        private readonly IYapayZeka yapayZeka;
        private readonly RandevuYorumlayici randevular;
        private readonly MusteriOzetleyici ozetler;

        public Asistan(IYapayZeka yapayZeka)
        {
            this.yapayZeka = yapayZeka;
            randevular = new RandevuYorumlayici(yapayZeka);
            ozetler = new MusteriOzetleyici(yapayZeka);
        }

        // secilenIs: kullanıcı hazır düğmelerden birine bastıysa dolu gelir, tahmin gerekmez.
        public async Task<AsistanCevabi> CevaplaAsync(string cumle, AsistanIsi? secilenIs, CancellationToken iptal)
        {
            AsistanIsi yapilacak = secilenIs ?? AsistanIsi.Diger;
            string musteri = "";
            if (secilenIs is null or AsistanIsi.Ozet)
            {
                (AsistanIsi tahmin, musteri) = await AnlaAsync(cumle, iptal);
                yapilacak = secilenIs ?? tahmin;
            }

            return yapilacak switch
            {
                AsistanIsi.Randevu => RandevuCevabi(await randevular.YorumlaAsync(cumle, iptal)),
                AsistanIsi.Ozet => await OzetCevabiAsync(cumle, musteri, iptal),
                _ => new AsistanCevabi { Yazi = Yardim }
            };
        }

        private async Task<(AsistanIsi, string)> AnlaAsync(string cumle, CancellationToken iptal)
        {
            string cevap = await yapayZeka.SorAsync(Yonerge, cumle, Bicim, iptal);
            try
            {
                using JsonDocument belge = JsonDocument.Parse(cevap);
                string Oku(string ad) => belge.RootElement.GetProperty(ad).GetString() ?? "";
                return (Enum.TryParse(Oku("is"), out AsistanIsi bulunan) ? bulunan : AsistanIsi.Diger, Oku("musteri"));
            }
            catch (Exception hata) when (hata is JsonException or KeyNotFoundException or InvalidOperationException)
            {
                throw new KuralHatasi("Cümle anlaşılamadı. Biraz daha açık yazıp yeniden deneyin.");
            }
        }

        private static AsistanCevabi RandevuCevabi(RandevuIstegi istek)
        {
            var satirlar = new List<string> { "Şunu anladım:" };
            if (istek.MusteriAdi != "") satirlar.Add("Müşteri: " + istek.MusteriAdi);
            if (istek.IslemAdi != "") satirlar.Add("İşlem: " + istek.IslemAdi);
            if (istek.Gun is DateTime gun) satirlar.Add("Gün: " + gun.ToString("d MMMM dddd", Tablo.Turkce));
            if (istek.Saat != null) satirlar.Add("Saat: " + istek.Saat);
            if (satirlar.Count == 1) satirlar.Clear();
            if (istek.Eksikler.Count > 0) satirlar.Add("\nEksik: " + string.Join(" ", istek.Eksikler));
            return new AsistanCevabi { Yazi = string.Join("\n", satirlar).Trim(), Randevu = istek };
        }

        // Özetin altına kesin bilgiler de yazılır; özet hatalıysa sadece bilgiler görünür.
        private async Task<AsistanCevabi> OzetCevabiAsync(string cumle, string ad, CancellationToken iptal)
        {
            var (id, eksik) = MusteriBulucu.Bul(cumle, ad);
            if (id == null) throw new KuralHatasi(eksik);

            string bilgiler = ozetler.BilgileriTopla(new MusteriDeposu().Getir(id.Value));
            string ozet;
            try { ozet = await ozetler.OzetleAsync(bilgiler, iptal); }
            catch (KuralHatasi hata) { ozet = hata.Message; }
            return new AsistanCevabi { Yazi = ozet + "\n\nKayıtlardaki bilgiler\n" + bilgiler };
        }
    }
}
