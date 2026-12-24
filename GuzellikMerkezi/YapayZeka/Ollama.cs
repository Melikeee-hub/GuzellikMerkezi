using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace GuzellikMerkezi
{
    // Bilgisayarda çalışan yapay zekâ. İnternet ve anahtar istemez, müşteri bilgisi dışarı çıkmaz.
    public class Ollama : IYapayZeka
    {
        private const string Adres = "http://127.0.0.1:11434/api/chat"; // 127.0.0.1: bu bilgisayarın kendisi
        private const string Model = "gemma3:4b";

        private static readonly HttpClient istemci =
            new HttpClient(new HttpClientHandler { UseProxy = false }) { Timeout = TimeSpan.FromMinutes(2) };

        public async Task<string> SorAsync(string yonerge, string metin, object? bicim, CancellationToken iptal)
        {
            var istek = new Dictionary<string, object>
            {
                ["model"] = Model,
                ["stream"] = false,                 // cevap parça parça değil, tek seferde gelsin
                ["keep_alive"] = "30m",             // model 30 dakika hazır beklesin, sonraki sorular hızlı olsun
                ["options"] = new { temperature = 0 }, // aynı cümleye hep aynı cevap
                ["messages"] = new[]
                {
                    new { role = "system", content = yonerge },
                    new { role = "user", content = metin }
                }
            };
            if (bicim != null) istek["format"] = bicim;

            try
            {
                using var govde = new StringContent(JsonSerializer.Serialize(istek), Encoding.UTF8, "application/json");
                using HttpResponseMessage cevap = await istemci.PostAsync(Adres, govde, iptal);
                string yazi = await cevap.Content.ReadAsStringAsync(iptal);

                if (cevap.StatusCode == HttpStatusCode.NotFound)
                    throw new KuralHatasi($"Yapay zekâ modeli yüklü değil.\nKomut satırına şunu yazın: ollama pull {Model}");
                if (!cevap.IsSuccessStatusCode)
                    throw new KuralHatasi("Yapay zekâ cevap veremedi. Birazdan yeniden deneyin.");

                using JsonDocument belge = JsonDocument.Parse(yazi);
                return belge.RootElement.GetProperty("message").GetProperty("content").GetString() ?? "";
            }
            catch (HttpRequestException)
            {
                throw new KuralHatasi("Yapay zekâ şu an kapalı.\nBaşlat menüsünden Ollama'yı açıp yeniden deneyin.");
            }
            catch (TaskCanceledException) when (!iptal.IsCancellationRequested)
            {
                throw new KuralHatasi("Yapay zekâ çok uzun sürede cevap veremedi. Yeniden deneyin.");
            }
        }
    }
}
