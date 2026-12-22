using System.ComponentModel;

namespace GuzellikMerkezi
{
    // Müşteri kim, telefonu ne, hangi işlemi aldı, kaç seans ve toplam ne kadar ödeyecek?
    [DesignerCategory("Code")]
    public class MusteriEkrani : ListeEkrani
    {
        public MusteriEkrani() : base("Müşteriler", Sorgular.Musteriler) { }
    }
}
