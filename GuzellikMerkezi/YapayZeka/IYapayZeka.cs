namespace GuzellikMerkezi
{
    // Yapay zekâya soru sormanın ortak biçimi. Ekranlar arkada hangi yapay zekânın olduğunu bilmez;
    // Ollama yerine başka bir servis kullanmak için sadece bu interface'i uygulayan yeni bir sınıf yeter.
    public interface IYapayZeka
    {
        // yonerge: ne yapması gerektiği, metin: kullanıcının yazdığı,
        // bicim: cevabın uyması gereken JSON şeması (null ise düz yazı döner).
        Task<string> SorAsync(string yonerge, string metin, object? bicim, CancellationToken iptal);
    }
}
