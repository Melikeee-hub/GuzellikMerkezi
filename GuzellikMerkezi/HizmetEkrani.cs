using System.ComponentModel;
using System.Data;

namespace GuzellikMerkezi
{
    // Merkezin verdiği hizmetler ve fiyatları.
    [DesignerCategory("Code")]
    public class HizmetEkrani : ListeEkrani
    {
        private readonly HizmetDeposu depo = new HizmetDeposu();

        public HizmetEkrani() : base("Hizmetler")
        {
            AltinCizgiliYap();
            DugmeEkle("Hizmet Ekle", 120, () => FormAc(0));
            DugmeEkle("Düzenle", 100, Duzenle);
            DugmeEkle("Sil", 80, Sil);
            Yenile();
        }

        protected override DataTable VeriGetir() => Veritabani.Listele(Sorgular.Hizmetler);

        private void FormAc(long hizmetId)
        {
            using var form = new HizmetFormu(hizmetId);
            if (form.ShowDialog(this) == DialogResult.OK) Yenile();
        }

        private void Duzenle()
        {
            DataRow? hizmet = SeciliSatir("hizmet");
            if (hizmet == null) return;
            FormAc(Convert.ToInt64(hizmet["HizmetId"]));
        }

        private void Sil()
        {
            DataRow? hizmet = SeciliSatir("hizmet");
            if (hizmet == null) return;

            long id = Convert.ToInt64(hizmet["HizmetId"]);
            long satis = depo.KacKezSatildi(id);
            if (satis > 0) { Uyar($"Bu hizmet {satis} kez satılmış, silinemez."); return; }
            if (!Onay($"{hizmet["Hizmet"]} silinsin mi?")) return;

            depo.Sil(id);
            Yenile();
        }
    }
}
