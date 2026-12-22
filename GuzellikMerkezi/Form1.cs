using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace GuzellikMerkezi
{
    public partial class Form1 : XtraForm
    {
        public Form1()
        {
            InitializeComponent();
            Text = "Güzellik Merkezi";

            // Tabloları ilk açılışta oluşturur
            Veritabani.Hazirla();

            // Müşterileri gösteren DevExpress tablosu
            var tablo = new GridControl { Dock = DockStyle.Fill };
            var gorunum = new GridView(tablo);
            tablo.MainView = gorunum;
            gorunum.OptionsBehavior.Editable = false;
            gorunum.OptionsView.ShowGroupPanel = false;
            Controls.Add(tablo);

            tablo.DataSource = Veritabani.Listele(
                "SELECT Ad, Soyad, Telefon, KayitTarihi AS [Kayıt Tarihi], Notlar FROM Musteriler ORDER BY Ad");
        }
    }
}
