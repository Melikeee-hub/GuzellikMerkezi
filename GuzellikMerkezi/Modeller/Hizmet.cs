namespace GuzellikMerkezi
{
    // Merkezin verdiği bir hizmet veya paket (örnek: 8 seans lazer, 6000 TL).
    public class Hizmet : Varlik
    {
        private string ad = "";
        private decimal fiyat;

        public string Ad { get => ad; set => ad = value.Trim(); }
        public decimal SeansSayisi { get; set; } = 1;
        public decimal Fiyat { get => fiyat; set => fiyat = Math.Round(value, 2); }

        public override string? HataBul()
        {
            if (Ad == "") return "Hizmet adını yazın.";
            if (SeansSayisi < 1 || SeansSayisi > 100 || !decimal.IsInteger(SeansSayisi))
                return "Seans sayısı 1 ile 100 arasında tam sayı olmalı.";
            return Fiyat <= 0 ? "Fiyat 0'dan büyük olmalı." : null;
        }
    }
}
