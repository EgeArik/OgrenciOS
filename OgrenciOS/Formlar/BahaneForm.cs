using System;
using System.Windows.Forms;

namespace OgrenciOS
{
    public partial class BahaneForm : Form
    {
        private string dersAdi;
        private Random rastgele = new Random();
        private string sonBahane = "";

        public BahaneForm(string dersAdi)
        {
            InitializeComponent();
            Tema.Uygula(this);
            kapatDugmesi.BackColor = Tema.Cizgi;
            kapatDugmesi.ForeColor = Tema.Yazi;
            kapatDugmesi.FlatStyle = FlatStyle.Flat;
            kapatDugmesi.FlatAppearance.BorderSize = 0;
            this.dersAdi = dersAdi;
            baskaDugmesi_Click(null, null);
        }

        private void baskaDugmesi_Click(object sender, EventArgs e)
        {
            // aynı bahane üst üste gelmesin
            string yeni = Bahaneler.Rastgele(dersAdi, rastgele);
            while (yeni == sonBahane)
            {
                yeni = Bahaneler.Rastgele(dersAdi, rastgele);
            }
            sonBahane = yeni;
            bahaneEtiketi.Text = "\"" + yeni + "\"";
        }
    }
}
