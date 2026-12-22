namespace GuzellikMerkezi
{
    // Taksit hesabı. Ekrandan ve veritabanından bağımsızdır, sadece matematik yapar.
    public static class Taksit
    {
        // Toplamı taksitlere böler. Kuruş farkı son taksite eklenir: 1000 / 3 = 333,33 + 333,33 + 333,34
        public static decimal[] Bol(decimal toplam, int sayi)
        {
            decimal bir = Math.Round(toplam / sayi, 2);
            var taksitler = Enumerable.Repeat(bir, sayi).ToArray();
            taksitler[sayi - 1] = toplam - bir * (sayi - 1);
            return taksitler;
        }

        // Taksit numarası olmayan eski bir ödemeyi, baştan başlayarak boş taksitlere paylaştırır.
        // kalanlar: her taksitin ödenmemiş kısmı; paylaştırdıkça azalır.
        public static List<(int No, decimal Tutar)> Paylastir(decimal[] kalanlar, decimal odeme)
        {
            var sonuc = new List<(int No, decimal Tutar)>();
            for (int i = 0; i < kalanlar.Length && odeme > 0; i++)
            {
                bool sonTaksit = i == kalanlar.Length - 1;
                decimal pay = sonTaksit ? odeme : Math.Min(kalanlar[i], odeme);
                if (pay <= 0) continue;
                kalanlar[i] -= pay;
                odeme -= pay;
                sonuc.Add((i + 1, pay));
            }
            return sonuc;
        }
    }
}
