using System.ComponentModel;
using DevExpress.XtraEditors;

namespace GuzellikMerkezi
{
    // Yapay zekâ asistanıyla sohbet. Ana sayfanın sağ yarısında açılır.
    [DesignerCategory("Code")]
    public class SohbetEkrani : XtraUserControl
    {
        private readonly Asistan asistan = new Asistan(new Ollama());
        private readonly CancellationTokenSource iptal = new CancellationTokenSource();
        private readonly Panel akis = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = Tema.Zemin };
        private readonly TextEdit yazi = new TextEdit { Dock = DockStyle.Fill };
        private readonly SimpleButton gonder = new SimpleButton { Text = "Gönder", Dock = DockStyle.Right, Width = 90 };
        private AsistanIsi? secilenIs; // hazır düğmelerden birine basıldıysa
        private bool mesgul;

        public SohbetEkrani(Action kapat)
        {
            BackColor = Tema.Zemin;

            var geri = Dugme("‹  Işıltı Asistan", 170, kapat);
            geri.Location = new Point(12, 10);
            var ust = new Panel { Dock = DockStyle.Top, Height = 54, BackColor = Tema.Zemin };
            ust.Controls.Add(geri);

            // Hazır düğmeler: ne istendiği baştan belli olur
            var hazirlar = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 46, Padding = new Padding(9, 4, 0, 0), WrapContents = false };
            hazirlar.Controls.Add(Dugme("Randevu yaz", 120, () =>
                IsSec(AsistanIsi.Randevu, "Kim, ne zaman, hangi işlem için gelecek?\nÖrnek: Ayşe Örnek yarın saat 3'te lazere gelecek")));
            hazirlar.Controls.Add(Dugme("Müşteri özetle", 130, () =>
                IsSec(AsistanIsi.Ozet, "Hangi müşteriyi özetleyeyim? Adını ve soyadını yazın.")));

            Tema.Boya(gonder, Tema.Gul);
            gonder.Click += async (gonderen, e) => await GonderAsync();
            yazi.Properties.NullValuePrompt = "Yazın...";
            yazi.KeyDown += async (gonderen, e) =>
            {
                if (e.KeyCode != Keys.Enter) return;
                e.SuppressKeyPress = true;
                await GonderAsync();
            };
            var alt = new Panel { Dock = DockStyle.Bottom, Height = 52, Padding = new Padding(12, 4, 12, 14), BackColor = Tema.Zemin };
            alt.Controls.Add(yazi);
            alt.Controls.Add(new Panel { Dock = DockStyle.Right, Width = 8 });
            alt.Controls.Add(gonder);

            Controls.Add(akis);
            Controls.Add(hazirlar);
            Controls.Add(alt);
            Controls.Add(Tema.Cizgi());
            Controls.Add(ust);

            akis.SizeChanged += (gonderen, e) => Diz();
            Ekle(new Balon("Merhaba, nasıl yardımcı olayım?\n\n" + Asistan.Yardim, false));
        }

        private void IsSec(AsistanIsi secilen, string soru)
        {
            if (mesgul) return;
            secilenIs = secilen;
            Ekle(new Balon(soru, false));
            yazi.Focus();
        }

        // async/await: yapay zekâ düşünürken pencere donmaz.
        private async Task GonderAsync()
        {
            string cumle = yazi.Text.Trim();
            if (mesgul || cumle == "") return;

            mesgul = true;
            gonder.Enabled = false;
            yazi.Text = "";
            Ekle(new Balon(cumle, true));
            var bekleme = new Balon("Düşünüyor...", false);
            Ekle(bekleme);

            AsistanCevabi cevap;
            try
            {
                cevap = await asistan.CevaplaAsync(cumle, secilenIs, iptal.Token);
                secilenIs = null; // hata olursa seçim kalır, kullanıcı cümleyi düzeltip yeniden yazabilir
            }
            catch (OperationCanceledException)
            {
                return; // ekran kapatıldı
            }
            catch (KuralHatasi hata)
            {
                cevap = new AsistanCevabi { Yazi = hata.Message };
            }
            if (iptal.IsCancellationRequested) return;

            bekleme.Dispose();
            Ekle(new Balon(cevap.Yazi, false));
            if (cevap.Randevu != null) Ekle(Dugme("Kontrol Et ve Kaydet", 190, () => RandevuKaydet(cevap.Randevu)));
            mesgul = false;
            gonder.Enabled = true;
            yazi.Focus();
        }

        // Randevuyu yapay zekâ kaydetmez: pencere dolu açılır, son kararı kullanıcı verir.
        private void RandevuKaydet(RandevuIstegi istek)
        {
            using var form = new RandevuFormu(DateTime.Today, istek);
            if (form.ShowDialog(this) == DialogResult.OK)
                Ekle(new Balon("Randevu kaydedildi: " + form.Zaman.ToString("d MMMM dddd, HH:mm", Tablo.Turkce), false));
        }

        private void Ekle(Control parca)
        {
            akis.Controls.Add(parca);
            Diz();
            akis.ScrollControlIntoView(parca); // en son yazılan görünsün
        }

        // Balonları alt alta dizer: kullanıcının yazdıkları sağda, asistanınkiler solda.
        private void Diz()
        {
            int genislik = akis.Width - SystemInformation.VerticalScrollBarWidth;
            if (genislik < 200) return; // ekran henüz yerleşmedi

            akis.SuspendLayout();
            akis.AutoScrollPosition = new Point(0, 0);
            int y = 14;
            foreach (Control parca in akis.Controls)
            {
                if (parca is Balon balon) balon.Sigdir(genislik * 85 / 100);
                bool sagda = parca is Balon { Kullanicinin: true };
                parca.Location = new Point(sagda ? genislik - parca.Width - 14 : 14, y);
                y += parca.Height + 10;
            }
            akis.ResumeLayout();
        }

        private static SimpleButton Dugme(string yazi, int genislik, Action tiklaninca)
        {
            var dugme = new SimpleButton { Text = yazi, Size = new Size(genislik, 34) };
            Tema.Boya(dugme, Tema.Pudra);
            dugme.Click += (gonderen, e) => tiklaninca();
            return dugme;
        }

        // Başka ekrana geçilirse yarım kalan soruyu iptal eder.
        protected override void Dispose(bool disposing)
        {
            if (disposing) iptal.Cancel();
            base.Dispose(disposing);
        }
    }
}
