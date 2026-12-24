using DevExpress.XtraEditors;

namespace GuzellikMerkezi
{
    // Randevu ekranındaki düğmelerin yaptığı işler.
    // Her işlem, kayıt değiştiyse true döndürür.
    public static class SeansIslemleri
    {
        private static readonly RandevuDeposu randevular = new RandevuDeposu();
        private static readonly SatisDeposu satislar = new SatisDeposu();

        public static bool Geldi(Control sahip, object seansId)
        {
            Randevu randevu = randevular.Getir(Convert.ToInt64(seansId));
            if (randevu.Durum == RandevuDurumu.Geldi) return false;
            if (randevu.KalanSeans <= 0) { Uyar(sahip, "Bu paketin bütün seansları kullanılmış."); return false; }

            // İleri tarihli randevusu olan müşteri erken geldiyse randevu bugüne alınır
            if (randevu.IleriTarihli)
            {
                if (!Onay(sahip, $"Randevusu {randevu.Zaman:dd.MM.yyyy} gününde.\nBugün mü geldi?")) return false;
                randevu.Zaman = DateTime.Now;
            }
            randevu.Durum = RandevuDurumu.Geldi;

            try
            {
                randevular.Kaydet(randevu);
                return true;
            }
            catch (KuralHatasi hata)
            {
                Uyar(sahip, hata.Message);
                return false;
            }
        }

        // Gün, saat veya durumu değiştirir. Yanlış basılan "Geldi" de buradan düzeltilir.
        public static bool Duzenle(Control sahip, object seansId)
        {
            using var form = new RandevuFormu(randevular.Getir(Convert.ToInt64(seansId)));
            return form.ShowDialog(sahip) == DialogResult.OK;
        }

        public static bool IptalEt(Control sahip, object seansId)
        {
            Randevu randevu = randevular.Getir(Convert.ToInt64(seansId));
            if (randevu.Durum != RandevuDurumu.Bekliyor) { Uyar(sahip, "Sadece bekleyen randevu iptal edilebilir."); return false; }
            if (!Onay(sahip, $"{randevu.Musteri}\n{randevu.Zaman:dd.MM.yyyy} {randevu.Zaman.Hour:00}:{randevu.Zaman.Minute:00}\n\nBu randevu iptal edilsin mi?"))
                return false;
            randevular.Sil(randevu.Id);

            // Pakette başka seans ve ödeme yoksa müşteri satıştan da vazgeçmiş olabilir
            if (satislar.HicKullanilmadi(randevu.PaketId)
                && Onay(sahip, $"Müşteri \"{randevu.Islem}\" almaktan da vazgeçti mi?\n\nEvet derseniz satış ve borcu da silinir."))
                satislar.Sil(randevu.PaketId);
            return true;
        }

        private static void Uyar(Control sahip, string mesaj) =>
            XtraMessageBox.Show(sahip, mesaj, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        private static bool Onay(Control sahip, string soru) =>
            XtraMessageBox.Show(sahip, soru, "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
    }
}
