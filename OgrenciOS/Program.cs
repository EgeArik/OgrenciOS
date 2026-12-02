using System;
using System.IO;
using System.Threading;
using System.Windows.Forms;

namespace OgrenciOS
{
    static class Program
    {
        private static Mutex tekKopya;

        [STAThread]
        static void Main(string[] args)
        {
            // program zaten açıksa ikincisini açma
            bool ilkKopya;
            tekKopya = new Mutex(true, "OgrenciOS_TekKopya", out ilkKopya);
            if (!ilkKopya)
            {
                return;
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += Program_ThreadException;
            AppDomain.CurrentDomain.UnhandledException += Program_UnhandledException;

            Veritabani.Hazirla();
            Tema.Koyu = Veritabani.AyarGetir("Tema", "Acik") == "Koyu";

            bool tepsideBasla = Array.IndexOf(args, "--tepsi") >= 0;
            if (!tepsideBasla)
            {
                using (AcilisForm acilis = new AcilisForm())
                {
                    acilis.ShowDialog();
                }
            }

            MasaustuForm masaustu = new MasaustuForm();
            masaustu.GizliBasla = tepsideBasla;
            Application.Run(masaustu);
            GC.KeepAlive(tekKopya);
        }

        private static void Program_ThreadException(object sender, ThreadExceptionEventArgs e)
        {
            HataKaydet(e.Exception);
            MessageBox.Show("Bir şeyler ters gitti 😅 Program çalışmaya devam ediyor.", "ÖğrenciOS",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private static void Program_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            HataKaydet(e.ExceptionObject as Exception);
        }

        // hatanın ayrıntısı ekrana değil hata.log dosyasına yazılır
        private static void HataKaydet(Exception hata)
        {
            try
            {
                string yol = Path.Combine(Path.GetDirectoryName(Veritabani.DosyaYolu), "hata.log");
                File.AppendAllText(yol, DateTime.Now + Environment.NewLine + hata + Environment.NewLine + Environment.NewLine);
            }
            catch
            {
                // log yazılamazsa yapacak bir şey yok
            }
        }
    }
}
