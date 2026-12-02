using System;
using System.Windows.Forms;

namespace OgrenciOS
{
    public partial class AcilisForm : Form
    {
        private string[] yazilar =
        {
            "Bahaneler yükleniyor...",
            "Motivasyon aranıyor...",
            "Ödevler sayılıyor...",
            "Kahve demleniyor...",
            "Hazır!"
        };

        public AcilisForm()
        {
            InitializeComponent();
            logoKutusu.Image = Properties.Resources.ikon_ogrencios;
            BackColor = Tema.GorevCubugu;
        }

        // her tikte çubuk biraz dolar, 2.5 saniyede biter
        private void zamanlayici_Tick(object sender, EventArgs e)
        {
            if (yuklemeCubugu.Value >= 100)
            {
                zamanlayici.Stop();
                Close();
                return;
            }
            yuklemeCubugu.Value = Math.Min(100, yuklemeCubugu.Value + 2);
            int sira = yuklemeCubugu.Value * (yazilar.Length - 1) / 100;
            durumEtiketi.Text = yazilar[sira];
        }
    }
}
