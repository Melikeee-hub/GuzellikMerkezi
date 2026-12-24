namespace GuzellikMerkezi
{
    // Bütün kayıtların (müşteri, hizmet, randevu...) ortak atası.
    // abstract: tek başına "new Varlik()" yapılamaz, sadece miras alınır.
    public abstract class Varlik
    {
        public long Id { get; set; }

        // Numarası olmayan kayıt henüz veritabanına eklenmemiştir.
        public bool YeniMi => Id == 0;

        // Her sınıf kendi kuralını yazar. Sorun varsa açıklamasını, yoksa null döndürür.
        public abstract string? HataBul();
    }
}
