using System;
using System.Windows.Forms;

namespace ATSProje09
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Application.ThreadException += FormHatasi;
            try
            {
                Veri.Hazirla();
                Application.Run(new GirisForm());
            }
            catch (Exception hata)
            {
                MessageBox.Show("Program açılamadı. Dosyaları kontrol edin.\n" + hata.Message);
            }
        }

        static void FormHatasi(object sender, System.Threading.ThreadExceptionEventArgs e)
        {
            MessageBox.Show("İşlem tamamlanamadı.\n" + e.Exception.Message);
        }
    }
}
