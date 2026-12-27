using System.Globalization;

namespace GuzellikMerkezi
{
    public class Musteri : Varlik
    {
        // Türkçe kültür şart: "ipek" -> "İpek" (İngilizcede "Ipek" olurdu)
        private static readonly CultureInfo Turkce = new CultureInfo("tr-TR");

        // Kapsülleme: alanlar private, dışarıdan sadece aşağıdaki özelliklerle ulaşılır.
        private string ad = "";
        private string soyad = "";
        private string telefon = "";
        private string? notlar;

        public string Ad { get => ad; set => ad = IlkHarfleriBuyut(value.Trim()); }
        public string Soyad { get => soyad; set => soyad = IlkHarfleriBuyut(value.Trim()); }

        // Nasıl yazılırsa yazılsın tek biçimde saklanır. Geçersiz numara boş kalır.
        public string Telefon { get => telefon; set => telefon = TelefonNumarasi.Duzelt(value) ?? ""; }

        public string? Notlar
        {
            get => notlar;
            set => notlar = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }

        public string TamAd => $"{Ad} {Soyad}";

        public override string? HataBul()
        {
            if (Ad == "" || Soyad == "") return "Ad ve soyadı doldurun.";
            return Telefon == "" ? "Telefon numarası eksik veya hatalı.\nÖrnek: 0500 000 00 00\nYurt dışı: +49 gibi ülke koduyla başlayın." : null;
        }

        // Her kelimenin ilk harfini büyütür, kalan harflere dokunmaz: "ayşe nur" -> "Ayşe Nur"
        private static string IlkHarfleriBuyut(string yazi) =>
            string.Concat(yazi.Select((harf, i) => HarfiAyarla(i == 0 ? ' ' : yazi[i - 1], harf)));

        // Boşluktan veya tireden sonra gelen harf büyük olur. Yazarken ekran da bunu kullanır.
        public static char HarfiAyarla(char onceki, char harf) =>
            onceki is ' ' or '-' ? char.ToUpper(harf, Turkce) : harf;
    }
}
