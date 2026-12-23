using DevExpress.XtraEditors;

namespace GuzellikMerkezi
{
    // Uygulamanın bütün renkleri ve başlık yazı tipi burada. Görünüm sadece bu dosyadan değişir.
    public static class Tema
    {
        public static readonly Color Ana = Color.FromArgb(168, 96, 107);    // gül kurusu: ana düğmeler, vurgular
        public static readonly Color Zemin = Color.FromArgb(252, 247, 243); // krem: ekranların arkası
        public static readonly Color Koyu = Color.FromArgb(92, 48, 54);     // başlık ve yazılar
        public static readonly Color Altin = Color.FromArgb(201, 164, 92);  // ince çizgiler ve çerçeve
        public static readonly Color Simge = Color.FromArgb(176, 138, 69);  // koyu altın: simgeler

        // Zemin rengi ve üstündeki yazı rengi
        public static readonly (Color Zemin, Color Yazi) Pudra = (Color.FromArgb(246, 230, 227), Koyu);
        public static readonly (Color Zemin, Color Yazi) Gul = (Ana, Color.White);
        public static readonly (Color Zemin, Color Yazi) Yesil = (Color.FromArgb(217, 232, 217), Color.FromArgb(43, 80, 52));    // ödendi, geldi
        public static readonly (Color Zemin, Color Yazi) Sari = (Color.FromArgb(247, 230, 190), Color.FromArgb(99, 68, 14));     // eksik ödendi, ertele
        public static readonly (Color Zemin, Color Yazi) Seftali = (Color.FromArgb(243, 207, 198), Color.FromArgb(118, 42, 36)); // ödenmedi, gelmedi, iptal

        // Başlıklar zarif yazı tipiyle, tablolar ve rakamlar okunaklı olsun diye sade yazı tipiyle
        public static Font Baslik(float boyut) => new Font("Georgia", boyut, FontStyle.Regular);
        public static Font Yazi(float boyut, FontStyle stil = FontStyle.Regular) => new Font("Segoe UI", boyut, stil);

        public static void Boya(SimpleButton dugme, (Color Zemin, Color Yazi) renk)
        {
            dugme.Appearance.BackColor = renk.Zemin;
            dugme.Appearance.ForeColor = renk.Yazi;
        }

        // Başlıkların altındaki ince altın çizgi
        public static Panel Cizgi() => new Panel { Dock = DockStyle.Top, Height = 1, BackColor = Altin };
    }
}
