namespace GuzellikMerkezi
{
    // Uygulamanın bütün renkleri burada. Rengi değiştirmek için sadece bu dosya yeterli.
    public static class Tema
    {
        public static readonly Color Ana = Color.FromArgb(153, 60, 29);     // vurgu rengi
        public static readonly Color Zemin = Color.FromArgb(255, 249, 246); // ana sayfa zemini
        public static readonly Color Koyu = Color.FromArgb(74, 27, 12);     // başlık yazıları

        public static readonly Color AcikLila = Color.FromArgb(247, 245, 252); // randevu kartlarının arkası

        // Ana sayfa düğmeleri: zemin rengi ve üstündeki yazı rengi
        public static readonly (Color Zemin, Color Yazi) Seftali = (Color.FromArgb(245, 196, 179), Color.FromArgb(74, 27, 12));
        public static readonly (Color Zemin, Color Yazi) Lila = (Color.FromArgb(206, 203, 246), Color.FromArgb(38, 33, 92));
        public static readonly (Color Zemin, Color Yazi) Yesil = (Color.FromArgb(159, 225, 203), Color.FromArgb(4, 52, 44));
        public static readonly (Color Zemin, Color Yazi) Sari = (Color.FromArgb(250, 199, 117), Color.FromArgb(65, 36, 2));
        public static readonly (Color Zemin, Color Yazi) Mavi = (Color.FromArgb(181, 212, 244), Color.FromArgb(4, 44, 83));
        public static readonly (Color Zemin, Color Yazi) Pembe = (Color.FromArgb(244, 192, 209), Color.FromArgb(75, 21, 40));
    }
}
