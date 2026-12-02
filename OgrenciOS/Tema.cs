using System;
using System.Drawing;
using System.Windows.Forms;

namespace OgrenciOS
{
    // bütün renkler burada, formlarda renk kodu yazmıyoruz
    public static class Tema
    {
        public static bool Koyu = false;

        public static Color PencereArka { get { return Koyu ? Color.FromArgb(27, 31, 39) : Color.FromArgb(245, 246, 248); } }
        public static Color Arka { get { return Koyu ? Color.FromArgb(36, 42, 53) : Color.White; } }
        public static Color Yazi { get { return Koyu ? Color.FromArgb(230, 232, 236) : Color.FromArgb(31, 36, 48); } }
        public static Color Soluk { get { return Koyu ? Color.FromArgb(156, 163, 175) : Color.FromArgb(100, 106, 120); } }
        public static Color Cizgi { get { return Koyu ? Color.FromArgb(55, 63, 78) : Color.FromArgb(222, 226, 230); } }

        public static Color GorevCubugu { get { return Koyu ? Color.FromArgb(15, 20, 32) : Color.FromArgb(30, 42, 68); } }
        public static Color GorevCubuguYazi { get { return Color.White; } }
        public static Color GorevCubuguUzeri { get { return Koyu ? Color.FromArgb(40, 48, 66) : Color.FromArgb(52, 68, 104); } }

        public static Color Vurgu { get { return Koyu ? Color.FromArgb(245, 158, 11) : Color.FromArgb(194, 65, 12); } }
        public static Color VurguYazi { get { return Koyu ? Color.FromArgb(27, 31, 39) : Color.White; } }
        public static Color VurguUzeri { get { return Koyu ? Color.FromArgb(251, 191, 36) : Color.FromArgb(154, 52, 18); } }

        public static Color Tehlike { get { return Koyu ? Color.FromArgb(248, 113, 113) : Color.FromArgb(185, 28, 28); } }
        public static Color Basari { get { return Koyu ? Color.FromArgb(74, 222, 128) : Color.FromArgb(21, 128, 61); } }
        public static Color Uyari { get { return Koyu ? Color.FromArgb(251, 191, 36) : Color.FromArgb(180, 83, 9); } }

        // ödev satırlarının arka planları
        public static Color SatirYesil { get { return Koyu ? Color.FromArgb(22, 54, 38) : Color.FromArgb(230, 247, 236); } }
        public static Color SatirTuruncu { get { return Koyu ? Color.FromArgb(66, 45, 15) : Color.FromArgb(255, 241, 224); } }
        public static Color SatirKirmizi { get { return Koyu ? Color.FromArgb(72, 26, 26) : Color.FromArgb(254, 226, 226); } }

        public static readonly Font Yazi10 = new Font("Segoe UI", 10f);
        public static readonly Font Baslik = new Font("Segoe UI Semibold", 14f);

        // WCAG kontrast oranı (1 ile 21 arası). 4.5 ve üstü okunaklı sayılıyor
        public static double KontrastOrani(Color a, Color b)
        {
            double l1 = Parlaklik(a);
            double l2 = Parlaklik(b);
            if (l1 < l2)
            {
                double gecici = l1;
                l1 = l2;
                l2 = gecici;
            }
            return (l1 + 0.05) / (l2 + 0.05);
        }

        private static double Parlaklik(Color c)
        {
            return 0.2126 * Kanal(c.R) + 0.7152 * Kanal(c.G) + 0.0722 * Kanal(c.B);
        }

        private static double Kanal(int deger)
        {
            double x = deger / 255.0;
            if (x <= 0.03928)
            {
                return x / 12.92;
            }
            return Math.Pow((x + 0.055) / 1.055, 2.4);
        }

        // formdaki bütün kontrollere temayı uygular
        public static void Uygula(Control kontrol)
        {
            if (kontrol is Form)
            {
                kontrol.BackColor = PencereArka;
                kontrol.ForeColor = Yazi;
                kontrol.Font = Yazi10;
            }
            else if (kontrol is Button)
            {
                DugmeStili((Button)kontrol);
            }
            else if (kontrol is TextBox || kontrol is ComboBox || kontrol is ListBox || kontrol is NumericUpDown)
            {
                kontrol.BackColor = Arka;
                kontrol.ForeColor = Yazi;
            }
            else if (kontrol is DataGridView)
            {
                TabloStili((DataGridView)kontrol);
            }
            else if (kontrol is Panel || kontrol is GroupBox || kontrol is Label || kontrol is RadioButton || kontrol is CheckBox)
            {
                // Tag = "sabit" yazılan kontrollerin rengine dokunmuyoruz (görev çubuğu gibi)
                if ((kontrol.Tag as string) != "sabit")
                {
                    kontrol.ForeColor = Yazi;
                    if (kontrol is Panel || kontrol is GroupBox)
                    {
                        kontrol.BackColor = PencereArka;
                    }
                }
            }

            foreach (Control alt in kontrol.Controls)
            {
                Uygula(alt);
            }
        }

        public static void DugmeStili(Button dugme)
        {
            if ((dugme.Tag as string) == "sabit")
            {
                return;
            }
            dugme.FlatStyle = FlatStyle.Flat;
            dugme.FlatAppearance.BorderSize = 0;
            dugme.BackColor = Vurgu;
            dugme.ForeColor = VurguYazi;
            dugme.FlatAppearance.MouseOverBackColor = VurguUzeri;
            dugme.FlatAppearance.MouseDownBackColor = VurguUzeri;
            dugme.Cursor = Cursors.Hand;
            dugme.EnabledChanged -= Dugme_EnabledChanged;
            dugme.EnabledChanged += Dugme_EnabledChanged;
            Dugme_EnabledChanged(dugme, EventArgs.Empty);
        }

        // devre dışı düğme gri olsun ki basılamayacağı belli olsun
        private static void Dugme_EnabledChanged(object sender, EventArgs e)
        {
            Button dugme = (Button)sender;
            if (dugme.Enabled)
            {
                dugme.BackColor = Vurgu;
                dugme.ForeColor = VurguYazi;
            }
            else
            {
                dugme.BackColor = Cizgi;
                dugme.ForeColor = Soluk;
            }
        }

        public static void TabloStili(DataGridView tablo)
        {
            tablo.BackgroundColor = Arka;
            tablo.GridColor = Cizgi;
            tablo.BorderStyle = BorderStyle.None;
            tablo.DefaultCellStyle.BackColor = Arka;
            tablo.DefaultCellStyle.ForeColor = Yazi;
            tablo.DefaultCellStyle.SelectionBackColor = Vurgu;
            tablo.DefaultCellStyle.SelectionForeColor = VurguYazi;
            tablo.ColumnHeadersDefaultCellStyle.BackColor = PencereArka;
            tablo.ColumnHeadersDefaultCellStyle.ForeColor = Yazi;
            tablo.ColumnHeadersDefaultCellStyle.SelectionBackColor = PencereArka;
            tablo.ColumnHeadersDefaultCellStyle.SelectionForeColor = Yazi;
            tablo.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10f);
            tablo.EnableHeadersVisualStyles = false;
        }
    }
}
