namespace GuzellikMerkezi
{
    // Cümleden anlaşılan randevu. Anlaşılamayan bilgi null kalır, kullanıcı pencerede kendisi seçer.
    public class RandevuIstegi
    {
        public long? MusteriId { get; set; }
        public long? PaketId { get; set; }
        public string MusteriAdi { get; set; } = "";
        public string IslemAdi { get; set; } = "";
        public DateTime? Gun { get; set; }
        public string? Saat { get; set; }

        // Kullanıcıya söylenecek eksikler ("Ayşe adında 2 müşteri var" gibi)
        public List<string> Eksikler { get; } = new List<string>();
    }
}
