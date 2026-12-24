namespace GuzellikMerkezi
{
    // Bütün depoların ortak kısmı: önce kuralları denetler, sonra ekler veya günceller.
    // SQL'i her depo kendisi yazar.
    public abstract class Depo<T> : IDepo<T> where T : Varlik
    {
        public void Kaydet(T kayit)
        {
            Denetle(kayit);
            if (kayit.YeniMi) Ekle(kayit);
            else Guncelle(kayit);
        }

        // Kurala uymayan kayıtta KuralHatasi fırlatır.
        // virtual: veritabanına da bakması gereken depolar (telefon tekrarı gibi) buraya ekleme yapar.
        public virtual void Denetle(T kayit)
        {
            string? hata = kayit.HataBul();
            if (hata != null) throw new KuralHatasi(hata);
        }

        public abstract void Sil(long id);

        protected abstract void Ekle(T kayit);

        // Satış ve ödeme sonradan değiştirilmez; değiştirilebilen depolar bunu override eder.
        protected virtual void Guncelle(T kayit) =>
            throw new KuralHatasi("Bu kayıt değiştirilemez. Silip yeniden ekleyin.");
    }
}
