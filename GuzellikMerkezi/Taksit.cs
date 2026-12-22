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

        // Ödenen para baştan kaç taksiti tamamen kapatıyor?
        public static int OdenenSayisi(decimal[] taksitler, decimal odenen)
        {
            int sayi = 0;
            decimal birikim = 0;
            foreach (decimal taksit in taksitler)
            {
                birikim += taksit;
                if (odenen < birikim) break;
                sayi++;
            }
            return sayi;
        }

        // Sıradaki taksiti kapatmak için ödenmesi gereken tutar (yarım ödeme varsa kalanı).
        public static decimal Siradaki(decimal[] taksitler, decimal odenen)
        {
            int sira = OdenenSayisi(taksitler, odenen);
            return sira == taksitler.Length ? 0 : taksitler.Take(sira + 1).Sum() - odenen;
        }
    }
}
