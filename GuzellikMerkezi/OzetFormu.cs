using System.ComponentModel;
using DevExpress.XtraEditors;

namespace GuzellikMerkezi
{
    // Müşteri özeti: üstte yapay zekânın yazdığı özet, altta veritabanından gelen kesin bilgiler.
    [DesignerCategory("Code")]
    public class OzetFormu : XtraForm
    {
        private readonly MusteriOzetleyici ozetleyici = new MusteriOzetleyici(new Ollama());
        private readonly CancellationTokenSource iptal = new CancellationTokenSource();
        private readonly Label ozet = Yazi("Yapay zekâ özetliyor...", 12F);
        private readonly string bilgiler;

        public OzetFormu(long musteriId)
        {
            Musteri musteri = new MusteriDeposu().Getir(musteriId);
            bilgiler = ozetleyici.BilgileriTopla(musteri);

            Text = musteri.TamAd + " - Özet";
            ClientSize = new Size(560, 480);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Tema.Zemin;

            ozet.Dock = DockStyle.Fill;
            var ozetYeri = new Panel { Dock = DockStyle.Top, Height = 170, Padding = new Padding(20, 16, 20, 12), BackColor = Tema.Pudra.Zemin };
            ozetYeri.Controls.Add(ozet);

            // Bilgiler uzunsa kaydırılabilir
            Label bilgiYazisi = Yazi(bilgiler, 10F);
            bilgiYazisi.Location = new Point(20, 14);
            bilgiYazisi.AutoSize = true;
            bilgiYazisi.MaximumSize = new Size(500, 0);
            var bilgiYeri = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
            bilgiYeri.Controls.Add(bilgiYazisi);

            Controls.Add(bilgiYeri);
            Controls.Add(Tema.Cizgi());
            Controls.Add(ozetYeri);
            FormClosed += (gonderen, e) => iptal.Cancel(); // pencere kapanırsa cevabı bekleme
        }

        // Pencere açılınca özet istenir; beklerken alttaki bilgiler okunabilir.
        protected override async void OnShown(EventArgs e)
        {
            base.OnShown(e);
            string sonuc;
            try
            {
                sonuc = await ozetleyici.OzetleAsync(bilgiler, iptal.Token);
            }
            catch (OperationCanceledException)
            {
                return; // pencere kapatıldı
            }
            catch (KuralHatasi hata)
            {
                sonuc = hata.Message;
            }
            if (!iptal.IsCancellationRequested) ozet.Text = sonuc;
        }

        private static Label Yazi(string yazi, float boyut) => new Label
        {
            Text = yazi, Font = Tema.Yazi(boyut), ForeColor = Tema.Koyu, UseMnemonic = false
        };
    }
}
