using System.ComponentModel;
using DevExpress.XtraEditors;

namespace GuzellikMerkezi
{
    // Müşterinin getirdiği tutarın yazıldığı küçük pencere.
    [DesignerCategory("Code")]
    public class OdemeFormu : XtraForm
    {
        private readonly SpinEdit tutar = new SpinEdit { Location = new Point(20, 130), Size = new Size(200, 34) };
        private readonly decimal taksitKalan;

        public decimal Tutar => Math.Round(tutar.Value, 2);

        public OdemeFormu(string musteri, string islem, decimal taksitKalan, decimal toplamKalan)
        {
            this.taksitKalan = taksitKalan;
            Text = "Ödeme Al";
            ClientSize = new Size(420, 190);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            var bilgi = new LabelControl
            {
                AutoSizeMode = LabelAutoSizeMode.None,
                Location = new Point(20, 14),
                Size = new Size(380, 110),
                Text = $"{musteri}\n{islem}\n\nBu taksitten kalan: {Tablo.Para((double)taksitKalan)}"
                     + $"\nToplam kalan borç: {Tablo.Para((double)toplamKalan)}\nGetirdiği tutar:"
            };

            tutar.Value = taksitKalan;
            var kaydet = new SimpleButton { Text = "Kaydet", Location = new Point(240, 130), Size = new Size(160, 34) };
            kaydet.Click += (gonderen, e) => Kaydet();

            Controls.Add(bilgi);
            Controls.Add(tutar);
            Controls.Add(kaydet);
            AcceptButton = kaydet; // Enter tuşu da kaydeder
        }

        private void Kaydet()
        {
            if (Tutar <= 0 || Tutar > taksitKalan)
            {
                XtraMessageBox.Show(this, "Tutar 0'dan büyük olmalı ve bu taksitin kalanını geçmemeli.\nFazla getirdiyse artanı diğer ayın kutusuna tıklayıp girin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult = DialogResult.OK;
        }
    }
}
