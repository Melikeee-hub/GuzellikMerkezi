namespace GuzellikMerkezi
{
    // Müşteri bilgilerinin doğruluğunu denetler. Hem müşteri hem randevu penceresi kullanır.
    public static class MusteriBilgisi
    {
        // Telefonu tek biçime getirir: "+90 (500) 000-0001" -> "0500 000 00 01". Geçersizse null döner.
        public static string? TelefonDuzelt(string yazilan)
        {
            string rakamlar = new string(yazilan.Where(char.IsAsciiDigit).ToArray());
            if (rakamlar.Length == 12 && rakamlar.StartsWith("90")) rakamlar = rakamlar.Substring(2);
            else if (rakamlar.Length == 11 && rakamlar[0] == '0') rakamlar = rakamlar.Substring(1);
            if (rakamlar.Length != 10 || rakamlar[0] == '0') return null;
            return $"0{rakamlar[..3]} {rakamlar[3..6]} {rakamlar[6..8]} {rakamlar[8..]}";
        }

        // Sorun varsa açıklamasını, yoksa null döndürür. musteriId: düzenlenen kişi (yeni kayıtta 0).
        public static string? HataBul(string ad, string soyad, string telefon, long musteriId)
        {
            if (ad.Trim() == "" || soyad.Trim() == "") return "Ad ve soyadı doldurun.";
            string? duzgun = TelefonDuzelt(telefon);
            if (duzgun == null) return "Telefon numarası eksik veya hatalı.\nÖrnek: 0500 000 00 00";

            object? sahibi = Veritabani.TekDeger(Sorgular.TelefonSahibi,
                ("$telefon", duzgun.Replace(" ", "")), ("$musteri", musteriId));
            return sahibi is string kisi ? $"Bu telefon {kisi} adına kayıtlı." : null;
        }
    }
}
