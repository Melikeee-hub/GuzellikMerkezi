namespace GuzellikMerkezi
{
    // Kayıt saklayan her sınıfın uyması gereken sözleşme.
    // T: hangi kayıt türü (Musteri, Hizmet, Randevu...). Sadece Varlik'tan türeyenler olabilir.
    public interface IDepo<T> where T : Varlik
    {
        void Kaydet(T kayit);
        void Sil(long id);
    }
}
