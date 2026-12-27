namespace GuzellikMerkezi
{
    // Telefon numarasının yazılış kuralları. Türkiye: 0500 000 00 00, yurt dışı: + ve ülke kodu.
    public static class TelefonNumarasi
    {
        // Kaydederken: numarayı tek biçime getirir. Eksik veya hatalıysa null döner.
        public static string? Duzelt(string yazilan)
        {
            string rakamlar = Rakamlar(yazilan);
            if (YurtDisiMi(yazilan) && rakamlar.StartsWith("00")) rakamlar = rakamlar[2..]; // 0049 -> 49
            if (YurtDisiMi(yazilan) && !rakamlar.StartsWith("90"))
                // Dünyada numaralar ülke koduyla birlikte en fazla 15 rakamdır
                return rakamlar.Length is >= 8 and <= 15 && rakamlar[0] != '0' ? Bicimle(yazilan).Trim() : null;

            // "+90 500...", "90500..." ve "500..." yazılışlarının hepsi aynı numaradır
            if (rakamlar.Length == 12 && rakamlar.StartsWith("90")) rakamlar = rakamlar[2..];
            else if (rakamlar.Length == 11 && rakamlar[0] == '0') rakamlar = rakamlar[1..];
            return rakamlar.Length == 10 && rakamlar[0] != '0' ? Bicimle("0" + rakamlar) : null;
        }

        // Yazarken: henüz bitmemiş numarayı da boşluklara ayırır. "052502" -> "0525 02"
        public static string Bicimle(string yazilan)
        {
            string rakamlar = Rakamlar(yazilan);
            if (YurtDisiMi(yazilan))
            {
                // Her ülkenin düzeni farklı olduğu için boşlukları kullanıcı koyar
                string temiz = new string(yazilan.Where(k => char.IsAsciiDigit(k) || k == ' ').ToArray()).TrimStart();
                if (!yazilan.TrimStart().StartsWith('+')) temiz = temiz[2..].TrimStart(); // 0049 -> +49
                while (temiz.Contains("  ")) temiz = temiz.Replace("  ", " ");
                return "+" + temiz;
            }

            if (rakamlar != "" && rakamlar[0] != '0') rakamlar = "0" + rakamlar; // 525 -> 0525
            var parcalar = new List<string>();
            foreach (int uzunluk in new[] { 4, 3, 2 })
            {
                if (rakamlar.Length <= uzunluk) break;
                parcalar.Add(rakamlar[..uzunluk]);
                rakamlar = rakamlar[uzunluk..];
            }
            parcalar.Add(rakamlar);
            return string.Join(" ", parcalar);
        }

        // Boşluklar eklenince imlecin duracağı yer: sağında yine aynı sayıda rakam kalmalı.
        public static int ImlecYeri(string eski, int eskiYer, string yeni)
        {
            int sagdakiler = Rakamlar(eski[Math.Min(eskiYer, eski.Length)..]).Length;
            int yer = yeni.Length;
            while (yer > 0 && sagdakiler > 0)
            {
                yer--;
                if (char.IsAsciiDigit(yeni[yer])) sagdakiler--;
            }
            // Boşluğun soluna geç, yoksa silme tuşu boşlukta takılır
            if (yer > 0 && yer < yeni.Length && yeni[yer - 1] == ' ') yer--;
            return yer;
        }

        // Türkiye'de hiçbir numara 00 ile başlamaz; 00 da + gibi yurt dışı demektir.
        private static bool YurtDisiMi(string yazilan)
        {
            string bas = yazilan.TrimStart();
            return bas.StartsWith('+') || bas.StartsWith("00");
        }

        private static string Rakamlar(string yazi) => new string(yazi.Where(char.IsAsciiDigit).ToArray());
    }
}
