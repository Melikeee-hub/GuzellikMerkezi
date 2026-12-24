using System.ComponentModel;
using System.Data;
using DevExpress.XtraEditors;

namespace GuzellikMerkezi
{
    // Seçilen günün randevuları kart kart görünür. Karta tıklanır, sağdaki düğmelerle işlem yapılır.
    [DesignerCategory("Code")]
    public class RandevuEkrani : XtraUserControl
    {
        private readonly DateEdit gun = new DateEdit { Width = 150 };
        private readonly LabelControl gunAdi = Yazi(Tema.Yazi(12F));
        private readonly FlowLayoutPanel kartlar = new FlowLayoutPanel
            { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(16), BackColor = Tema.Zemin };
        private readonly LabelControl seciliYazisi = Yazi(Tema.Yazi(11F, FontStyle.Bold));
        private object? seciliSeans;

        public RandevuEkrani()
        {
            gun.DateTime = DateTime.Today;
            gun.EditValueChanged += (gonderen, e) => Yenile();

            // Üst: gün seçimi
            var baslik = Yazi(Tema.Baslik(18F));
            baslik.Text = "Randevular";
            baslik.Size = new Size(150, 34);
            gunAdi.Size = new Size(160, 34);
            var ust = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 56, Padding = new Padding(12, 9, 0, 0), WrapContents = false };
            foreach (Control parca in new Control[]
                     { baslik, Dugme("‹", 40, () => GunDegistir(-1)), gun, Dugme("›", 40, () => GunDegistir(1)), gunAdi })
                ust.Controls.Add(parca);

            // Sağ: işlemler
            var sag = new TableLayoutPanel { Dock = DockStyle.Right, Width = 230, ColumnCount = 1, Padding = new Padding(16) };
            sag.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            SatirEkle(sag, RenkliDugme("+ Randevu Ekle", Tema.Gul, () => Ekle(new RandevuFormu(Gun))), 74F);
            SatirEkle(sag, RenkliDugme("Yazarak Ekle", Tema.Pudra, YazarakEkle), 58F);
            SatirEkle(sag, seciliYazisi, 70F);
            SatirEkle(sag, RenkliDugme("Geldi", Tema.Yesil, () => Yap(SeansIslemleri.Geldi)), 58F);
            SatirEkle(sag, RenkliDugme("Düzenle", Tema.Sari, () => Yap(SeansIslemleri.Duzenle)), 58F);
            SatirEkle(sag, RenkliDugme("İptal Et", Tema.Seftali, () => Yap(SeansIslemleri.IptalEt)), 58F);
            sag.RowCount++;
            sag.RowStyles.Add(new RowStyle(SizeType.Percent, 100F)); // kalan boşluk altta dursun

            Controls.Add(kartlar);
            Controls.Add(sag);
            Controls.Add(Tema.Cizgi());
            Controls.Add(ust);
            Yenile();
        }

        private DateTime Gun => gun.DateTime == DateTime.MinValue ? DateTime.Today : gun.DateTime.Date;

        private void GunDegistir(int fark) => gun.DateTime = Gun.AddDays(fark);

        // Seçilen günün kartlarını yeniden dizer.
        private void Yenile()
        {
            seciliSeans = null;
            seciliYazisi.Text = "İşlem için bir karta tıklayın";
            gunAdi.Text = Gun == DateTime.Today ? "Bugün" : Gun.ToString("dddd", Tablo.Turkce);

            kartlar.SuspendLayout();
            foreach (Control eski in kartlar.Controls.Cast<Control>().ToList()) eski.Dispose();
            foreach (DataRow randevu in Veritabani.Listele(Sorgular.GununRandevulari, ("$gun", Gun.ToString("yyyy-MM-dd"))).Rows)
                kartlar.Controls.Add(Kart(randevu));
            if (kartlar.Controls.Count == 0)
            {
                var bos = Yazi(Tema.Yazi(12F));
                bos.Size = new Size(420, 40);
                bos.Text = "Bu gün boş. Randevu Ekle ile başlayabilirsiniz.";
                kartlar.Controls.Add(bos);
            }
            kartlar.ResumeLayout();
        }

        private Control Kart(DataRow r)
        {
            string durum = (string)r["Durum"];
            string sira = durum switch
            {
                "Geldi" => $"{r["Kacinci"]}. seansına geldi",
                "Gelmedi" => "Gelmedi",
                _ => $"{r["Kacinci"]}. seansına gelecek"
            };

            double odeme = Convert.ToDouble(r["Odeyecegi"]);
            var renk = durum == "Geldi" ? Tema.Yesil : durum == "Gelmedi" ? Tema.Seftali : Tema.Pudra;
            var kart = new Panel { Dock = DockStyle.Fill, BackColor = renk.Zemin, Padding = new Padding(14, 10, 10, 8) };

            // Her bilgi kendi satırında durur. Üste yaslananlarda en son eklenen en üste gelir, bu yüzden sondan başa.
            var satirlar = new[]
            {
                Satir($"{r["Saat"]}", 15F, FontStyle.Bold, 32),
                Satir($"{r["Musteri"]}", 12F, FontStyle.Bold, 28),
                Satir($"{r["HizmetAdi"]}", 10F, FontStyle.Regular, 24),
                Satir($"Toplam {r["ToplamSeans"]} seans", 10F, FontStyle.Regular, 24),
                Satir(sira, 11F, FontStyle.Bold, 28),
                Satir(odeme == 0 ? "Ödemesi güncel" : $"Ödeyeceği: {Tablo.Para(odeme)}", 10F, FontStyle.Regular, 24)
            };
            foreach (Label satir in satirlar.Reverse()) kart.Controls.Add(satir);

            // Dıştaki panel, seçilen kartın çevresinde renkli çerçeve olur
            var cerceve = new Panel { Size = new Size(280, 190), Margin = new Padding(8), Padding = new Padding(3) };
            cerceve.Controls.Add(kart);

            void Sec(object? gonderen, EventArgs e)
            {
                foreach (Control diger in kartlar.Controls) diger.BackColor = Tema.Zemin;
                cerceve.BackColor = Tema.Ana;
                seciliSeans = r["SeansId"];
                seciliYazisi.Text = $"{r["Musteri"]}\n{r["Saat"]}";
            }
            // Kartın neresine tıklanırsa tıklansın seçilsin
            kart.Click += Sec;
            foreach (Label satir in satirlar)
            {
                satir.ForeColor = renk.Yazi;
                satir.Click += Sec;
            }
            return cerceve;
        }

        private static Label Satir(string yazi, float boyut, FontStyle stil, int yukseklik) => new Label
        {
            Text = yazi,
            Font = Tema.Yazi(boyut, stil),
            Dock = DockStyle.Top,
            Height = yukseklik,
            AutoSize = false,
            AutoEllipsis = true, // sığmayan yazının sonuna ... koyar
            UseMnemonic = false,
            TextAlign = ContentAlignment.MiddleLeft
        };

        private void Yap(Func<Control, object, bool> islem)
        {
            if (seciliSeans == null)
            {
                XtraMessageBox.Show(this, "Önce bir karta tıklayın.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (islem(this, seciliSeans)) Yenile();
        }

        // Cümleyi yapay zekâ anlar, dolu gelen pencereyi kullanıcı kontrol edip kaydeder.
        private void YazarakEkle()
        {
            using var yazma = new YazarakFormu();
            if (yazma.ShowDialog(this) != DialogResult.OK) return;
            if (yazma.Istek.Eksikler.Count > 0)
                XtraMessageBox.Show(this, string.Join("\n", yazma.Istek.Eksikler) + "\n\nAçılacak pencerede tamamlayabilirsiniz.",
                    "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Ekle(new RandevuFormu(Gun, yazma.Istek));
        }

        private void Ekle(RandevuFormu yeni)
        {
            using RandevuFormu form = yeni;
            if (form.ShowDialog(this) != DialogResult.OK) return;
            // Eklenen randevunun gününe geç; zaten o gündeysek sadece kartları yenile
            if (form.Zaman.Date == Gun) Yenile();
            else gun.DateTime = form.Zaman.Date;
        }

        // --- Ekran parçaları ---

        private static LabelControl Yazi(Font yaziTipi)
        {
            var yazi = new LabelControl { AutoSizeMode = LabelAutoSizeMode.None };
            yazi.Appearance.Font = yaziTipi;
            yazi.Appearance.ForeColor = Tema.Koyu;
            return yazi;
        }

        private static SimpleButton Dugme(string yazi, int genislik, Action tiklaninca)
        {
            var dugme = new SimpleButton { Text = yazi, Size = new Size(genislik, 34) };
            Tema.Boya(dugme, Tema.Pudra);
            dugme.Click += (gonderen, e) => tiklaninca();
            return dugme;
        }

        private static SimpleButton RenkliDugme(string yazi, (Color Zemin, Color Yazi) renk, Action tiklaninca)
        {
            var dugme = Dugme(yazi, 100, tiklaninca);
            Tema.Boya(dugme, renk);
            dugme.Appearance.Font = Tema.Yazi(12F, FontStyle.Bold);
            return dugme;
        }

        private static void SatirEkle(TableLayoutPanel panel, Control icerik, float yukseklik)
        {
            int satir = panel.RowCount++;
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, yukseklik));
            icerik.Dock = DockStyle.Fill;
            icerik.Margin = new Padding(0, 5, 0, 5);
            panel.Controls.Add(icerik, 0, satir);
        }
    }
}
