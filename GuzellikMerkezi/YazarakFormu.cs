using System.ComponentModel;
using DevExpress.XtraEditors;

namespace GuzellikMerkezi
{
    // Randevuyu bir cümleyle yazma penceresi. Yapay zekâ cümleyi anlar, kaydetmeden önce kullanıcı kontrol eder.
    [DesignerCategory("Code")]
    public class YazarakFormu : XtraForm
    {
        private const string DugmeYazisi = "Randevuyu Hazırla";

        private readonly RandevuYorumlayici yorumlayici = new RandevuYorumlayici(new Ollama());
        private readonly CancellationTokenSource iptal = new CancellationTokenSource();
        private readonly TextEdit cumle = new TextEdit { Location = new Point(20, 48), Size = new Size(520, 34) };
        private readonly SimpleButton hazirla = new SimpleButton
            { Text = DugmeYazisi, Location = new Point(340, 128), Size = new Size(200, 38) };

        // Cümleden anlaşılanlar
        public RandevuIstegi Istek { get; private set; } = new RandevuIstegi();

        public YazarakFormu()
        {
            Text = "Yazarak Randevu Ekle";
            ClientSize = new Size(560, 186);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Tema.Zemin;

            Tema.Boya(hazirla, Tema.Gul);
            hazirla.Click += async (gonderen, e) => await HazirlaAsync();
            AcceptButton = hazirla; // Enter tuşu da çalıştırır
            FormClosed += (gonderen, e) => iptal.Cancel(); // pencere kapanırsa cevabı bekleme

            foreach (Control parca in new Control[]
                     {
                         new LabelControl { Text = "Kim, ne zaman, hangi işlem için gelecek?", Location = new Point(20, 20) },
                         cumle,
                         new LabelControl { Text = "Örnek: Ayşe Örnek yarın saat 3'te lazere gelecek", Location = new Point(20, 92) },
                         hazirla
                     })
                Controls.Add(parca);
        }

        // async/await: yapay zekâ düşünürken pencere donmaz.
        private async Task HazirlaAsync()
        {
            if (cumle.Text.Trim() == "") { Uyar("Önce bir cümle yazın."); return; }

            hazirla.Enabled = cumle.Enabled = false;
            hazirla.Text = "Düşünüyor...";
            try
            {
                Istek = await yorumlayici.YorumlaAsync(cumle.Text.Trim(), iptal.Token);
                if (!iptal.IsCancellationRequested) DialogResult = DialogResult.OK;
            }
            catch (OperationCanceledException)
            {
                // Pencere kapatıldı, yapılacak bir şey yok
            }
            catch (KuralHatasi hata)
            {
                if (!iptal.IsCancellationRequested) Uyar(hata.Message);
            }
            finally
            {
                if (!iptal.IsCancellationRequested)
                {
                    hazirla.Text = DugmeYazisi;
                    hazirla.Enabled = cumle.Enabled = true;
                }
            }
        }

        private void Uyar(string mesaj) =>
            XtraMessageBox.Show(this, mesaj, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
