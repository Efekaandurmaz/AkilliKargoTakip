using AkilliKargoTakip.Data;
using AkilliKargoTakip.UI;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;

namespace AkilliKargoTakip
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            UserLookAndFeel.Default.SetSkinStyle("WXI");

            try
            {
                DatabaseInitializer.Initialize();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(
                    $"Veritabanı başlatılırken hata oluştu:\n{ex.Message}",
                    "Başlatma Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            Application.Run(new AnaForm());
        }
    }
}
