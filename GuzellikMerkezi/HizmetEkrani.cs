using System.ComponentModel;
using System.Data;

namespace GuzellikMerkezi
{
    // Merkezin verdiği hizmetler ve fiyatları.
    [DesignerCategory("Code")]
    public class HizmetEkrani : ListeEkrani
    {
        public HizmetEkrani() : base("Hizmetler")
        {
            AltinCizgiliYap();
            DugmeEkle("Hizmet Ekle", 120, () => FormAc(0));
            DugmeEkle("Düzenle", 100, Duzenle);
            DugmeEkle("Sil", 80, Sil);
            Yenile();
        }

        private void Yenile()
        {
            int satir = gorunum.FocusedRowHandle;
            tablo.DataSource = Tablo.NumaralariGizle(Veritabani.Listele(Sorgular.Hizmetler));
            gorunum.FocusedRowHandle = satir;
        }

        private void FormAc(long hizmetId)
        {
            using var form = new HizmetFormu(hizmetId);
            if (form.ShowDialog(this) == DialogResult.OK) Yenile();
        }

        private void Duzenle()
        {
            DataRow? hizmet = gorunum.GetFocusedDataRow();
            if (hizmet == null) { Uyar("Önce listeden bir hizmet seçin."); return; }
            FormAc(Convert.ToInt64(hizmet["HizmetId"]));
        }

        private void Sil()
        {
            DataRow? hizmet = gorunum.GetFocusedDataRow();
            if (hizmet == null) { Uyar("Önce listeden bir hizmet seçin."); return; }

            // Satılmış hizmet silinirse müşterinin kaydı eksik kalır
            long satis = Convert.ToInt64(Veritabani.TekDeger(
                "SELECT COUNT(*) FROM Paketler WHERE HizmetId = $hizmet", ("$hizmet", hizmet["HizmetId"])));
            if (satis > 0) { Uyar($"Bu hizmet {satis} kez satılmış, silinemez."); return; }
            if (!Onay($"{hizmet["Hizmet"]} silinsin mi?")) return;

            Veritabani.Calistir("DELETE FROM Hizmetler WHERE HizmetId = $hizmet", ("$hizmet", hizmet["HizmetId"]));
            Yenile();
        }
    }
}
