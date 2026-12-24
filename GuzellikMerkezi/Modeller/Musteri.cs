namespace GuzellikMerkezi
{
    public class Musteri : Varlik
    {
        // Kapsülleme: alanlar private, dışarıdan sadece aşağıdaki özelliklerle ulaşılır.
        private string ad = "";
        private string soyad = "";
        private string telefon = "";
        private string? notlar;

        public string Ad { get => ad; set => ad = value.Trim(); }
        public string Soyad { get => soyad; set => soyad = value.Trim(); }

        // Nasıl yazılırsa yazılsın tek biçimde saklanır. Geçersiz numara boş kalır.
        public string Telefon { get => telefon; set => telefon = TelefonDuzelt(value) ?? ""; }

        public string? Notlar
        {
            get => notlar;
            set => notlar = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }

        public string TamAd => $"{Ad} {Soyad}";

        public override string? HataBul()
        {
            if (Ad == "" || Soyad == "") return "Ad ve soyadı doldurun.";
            return Telefon == "" ? "Telefon numarası eksik veya hatalı.\nÖrnek: 0500 000 00 00" : null;
        }

        // "+90 (500) 000-0001" -> "0500 000 00 01". Geçersizse null döner.
        private static string? TelefonDuzelt(string yazilan)
        {
            string rakamlar = new string(yazilan.Where(char.IsAsciiDigit).ToArray());
            if (rakamlar.Length == 12 && rakamlar.StartsWith("90")) rakamlar = rakamlar.Substring(2);
            else if (rakamlar.Length == 11 && rakamlar[0] == '0') rakamlar = rakamlar.Substring(1);
            if (rakamlar.Length != 10 || rakamlar[0] == '0') return null;
            return $"0{rakamlar[..3]} {rakamlar[3..6]} {rakamlar[6..8]} {rakamlar[8..]}";
        }
    }
}
