using System;
using System.Windows.Forms;

namespace OgrenciOS
{
    static class Program
    {
        // Programın başladığı yer
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Veritabani.Hazirla();
            Application.Run(new Form { Text = "ÖğrenciOS" });
        }
    }
}
