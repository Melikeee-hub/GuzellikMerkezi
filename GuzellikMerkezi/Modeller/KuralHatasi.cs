namespace GuzellikMerkezi
{
    // Kullanıcının düzeltebileceği hatalar (eksik telefon, dolu seans gibi).
    // Ekranlar bunu catch ile yakalayıp mesajını uyarı olarak gösterir.
    public class KuralHatasi : Exception
    {
        public KuralHatasi(string mesaj) : base(mesaj) { }
    }
}
