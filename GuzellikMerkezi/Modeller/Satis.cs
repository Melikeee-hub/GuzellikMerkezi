namespace GuzellikMerkezi
{
    // Bir müşteriye satılan işlem. Veritabanında Paketler tablosunda durur.
    public class Satis : Varlik
    {
        private decimal tutar;

        public long? MusteriId { get; set; } // null: aynı anda eklenen yeni müşteri
        public long HizmetId { get; set; }
        public decimal Tutar { get => tutar; set => tutar = Math.Round(value, 2); }
        public int TaksitSayisi { get; set; } = 1;

        public override string? HataBul()
        {
            if (HizmetId == 0) return "Alacağı işlemi seçin.";
            return Tutar <= 0 ? "Toplam tutar 0'dan büyük olmalı." : null;
        }
    }
}
