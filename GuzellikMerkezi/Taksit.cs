namespace GuzellikMerkezi
{
    // Taksit hesabı. Ekrandan ve veritabanından bağımsızdır, sadece matematik yapar.
    // Gelen para taksitleri baştan sırayla kapatır; eksik kalan kısım sonraki aya devreder.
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

        // no'lu taksite kadar (o da dahil) ödenmesi gereken tutar. Önceki aylardan kalan borç da içindedir.
        public static decimal Borc(decimal[] taksitler, decimal odenen, int no) =>
            Math.Max(0, taksitler.Take(no).Sum() - odenen);

        // Sadece no'lu taksitin ödenmemiş kısmı.
        public static decimal Kalan(decimal[] taksitler, decimal odenen, int no) =>
            Math.Min(taksitler[no - 1], Borc(taksitler, odenen, no));
    }
}
