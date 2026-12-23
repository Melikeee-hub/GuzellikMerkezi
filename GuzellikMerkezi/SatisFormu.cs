using System.ComponentModel;
using DevExpress.XtraEditors;

namespace GuzellikMerkezi
{
    // Kayıtlı müşteriye yeni bir işlem satma penceresi.
    [DesignerCategory("Code")]
    public class SatisFormu : XtraForm
    {
        public SatisFormu(object musteriId, string musteri)
        {
            Text = musteri + " - İşlem Ekle";
            ClientSize = new Size(480, 216);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            var satirlar = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(16), BackColor = Tema.Zemin };
            satirlar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            satirlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            var satis = new SatisAlanlari(satirlar);

            var kaydet = new SimpleButton { Text = "Kaydet" };
            Tema.Boya(kaydet, Tema.Gul);
            kaydet.Click += (gonderen, e) =>
            {
                string? hata = satis.HataBul();
                if (hata != null)
                {
                    XtraMessageBox.Show(this, hata, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                Veritabani.TopluCalistir(new[] { satis.Komut(musteriId) });
                DialogResult = DialogResult.OK;
            };
            Tablo.SatirEkle(satirlar, "", kaydet);
            Controls.Add(satirlar);
            AcceptButton = kaydet;
        }
    }
}
