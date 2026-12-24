namespace GuzellikMerkezi
{
    public enum RandevuDurumu { Bekliyor, Geldi, Gelmedi }

    // Müşterinin geldiği veya geleceği gün. Veritabanında Seanslar tablosunda durur.
    public class Randevu : Varlik
    {
        public long PaketId { get; set; }
        public DateTime Zaman { get; set; }
        public RandevuDurumu Durum { get; set; } = RandevuDurumu.Bekliyor;

        // Ekranda göstermek için; başka tablolardan okunur, kaydedilmez.
        public string Musteri { get; init; } = "";
        public string Islem { get; init; } = "";
        public int KalanSeans { get; init; }

        public bool IleriTarihli => Zaman.Date > DateTime.Today;

        public override string? HataBul()
        {
            if (PaketId == 0) return "İşlem seçin.";
            // Bugünün geçmiş saati seçilebilir: habersiz gelen müşteri de böyle kaydedilir
            if (Durum == RandevuDurumu.Bekliyor && Zaman.Date < DateTime.Today) return "Geçmiş bir güne randevu verilemez.";
            if (Durum != RandevuDurumu.Bekliyor && IleriTarihli) return "Günü gelmemiş randevunun durumu Bekliyor olmalı.";
            return null;
        }
    }
}
