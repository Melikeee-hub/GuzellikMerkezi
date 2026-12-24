using DevExpress.XtraEditors;

namespace GuzellikMerkezi
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Hiçbir ekranda yakalanmayan hatalar buraya düşer: program kapanmaz, mesaj gösterir
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (gonderen, e) => HataGoster("Beklenmeyen bir hata oldu.", e.Exception);

            try
            {
                Application.Run(new Form1());
            }
            catch (Exception hata)
            {
                HataGoster("Program açılamadı.", hata);
            }
        }

        private static void HataGoster(string baslik, Exception hata) =>
            XtraMessageBox.Show($"{baslik}\n\nAyrıntı: {hata.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
