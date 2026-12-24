namespace GuzellikMerkezi
{
    // Bir taksite yapılan ödeme.
    public class Odeme : Varlik
    {
        private decimal tutar;

        public long PaketId { get; set; }
        public int TaksitNo { get; set; }
        public decimal Tutar { get => tutar; set => tutar = Math.Round(value, 2); }
        public decimal TaksitKalani { get; set; } // bu taksitin henüz ödenmemiş kısmı

        public override string? HataBul() =>
            Tutar <= 0 || Tutar > TaksitKalani
                ? "Tutar 0'dan büyük olmalı ve bu taksitin kalanını geçmemeli.\n"
                  + "Fazla getirdiyse artanı diğer ayın kutusuna tıklayıp girin."
                : null;
    }
}
