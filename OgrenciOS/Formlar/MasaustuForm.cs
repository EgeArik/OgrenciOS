using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace OgrenciOS
{
    public partial class MasaustuForm : Form
    {
        // Windows açılırken --tepsi ile başlarsa masaüstü gösterilmez
        public bool GizliBasla = false;

        private bool cikisYapiliyor = false;
        private bool tepsiBalonuGosterildi = false;
        private MdiClient masaustuAlani;
        private List<Rectangle> ikonAlanlari = new List<Rectangle>();
        private int seciliIkon = -1;
        private DateTime sonTiklama = DateTime.MinValue;
        private bool copDolu = false;
        private string selam = "";
        private Font ikonYazisi = new Font("Segoe UI", 9f);
        private Font selamYazisi = new Font("Segoe UI Light", 24f);
        private bool ilkKontrol = true;
        private Queue<string> balonKuyrugu = new Queue<string>();

        // masaüstündeki uygulamalar: kısa ad, görünen ad
        private string[,] uygulamalar =
        {
            { "odevler", "Ödevler" },
            { "karne", "Karne" },
            { "dersprogrami", "Ders Programı" },
            { "pomodoro", "Pomodoro" },
            { "notdefteri", "Not Defteri" },
            { "oyunlar", "Oyunlar" },
            { "ayarlar", "Ayarlar" },
            { "supheli", "şüpheli.exe" },
            { "cop", "Çöp Kutusu" }
        };

        public MasaustuForm()
        {
            InitializeComponent();

            // MDI pencerelerinin açıldığı gri alan aslında bir MdiClient kontrolü
            foreach (Control kontrol in Controls)
            {
                if (kontrol is MdiClient)
                {
                    masaustuAlani = (MdiClient)kontrol;
                }
            }
            masaustuAlani.Paint += MasaustuAlani_Paint;
            masaustuAlani.MouseDown += MasaustuAlani_MouseDown;
            masaustuAlani.Resize += MasaustuAlani_Resize;

            tepsi.Icon = Icon.FromHandle(Properties.Resources.ikon_ogrencios.GetHicon());
            Icon = tepsi.Icon;
            baslatDugmesi.Image = new Bitmap(Properties.Resources.ikon_baslat, 28, 28);
            odevDugmesi.BackgroundImage = Properties.Resources.ikon_odevler;
            odevDugmesi.BackgroundImageLayout = ImageLayout.Zoom;

            // kırmızı rozeti yuvarlak yapıyoruz
            GraphicsPath daire = new GraphicsPath();
            daire.AddEllipse(0, 0, rozetEtiketi.Width, rozetEtiketi.Height);
            rozetEtiketi.Region = new Region(daire);
            rozetEtiketi.BringToFront();
        }

        private void MasaustuForm_Load(object sender, EventArgs e)
        {
            IkonlariOlustur();
            BaslatMenusunuOlustur();
            RenkleriUygula();
            DuvarKagidiniYenile();
            SelamiYenile();
            GorevCubugunuYenile();
            saatZamanlayici_Tick(null, null);
        }

        // --tepsi ile başlayınca Application.Run pencereyi göstermek istiyor, burada engelliyoruz
        protected override void SetVisibleCore(bool value)
        {
            if (GizliBasla)
            {
                value = false;
                if (!IsHandleCreated)
                {
                    CreateHandle();
                }
            }
            base.SetVisibleCore(value);
        }

        // MdiClient'a Panel/PictureBox eklenemiyor (sadece form kabul ediyor),
        // o yüzden ikonları Paint olayında kendimiz çiziyoruz
        private void IkonlariOlustur()
        {
            ikonAlanlari.Clear();
            int x = 16;
            int y = 16;
            for (int i = 0; i < uygulamalar.GetLength(0); i++)
            {
                ikonAlanlari.Add(new Rectangle(x, y, 92, 92));
                y += 100;
                if (y + 100 > masaustuAlani.ClientSize.Height)
                {
                    y = 16;
                    x += 100;
                }
            }
            masaustuAlani.Invalidate();
        }

        private void MasaustuAlani_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            for (int i = 0; i < ikonAlanlari.Count; i++)
            {
                Rectangle alan = ikonAlanlari[i];
                string ad = uygulamalar[i, 0];
                Image resim = IkonResmi(ad);
                if (ad == "cop" && copDolu)
                {
                    resim = Properties.Resources.ikon_cop_dolu;
                }
                if (i == seciliIkon)
                {
                    using (SolidBrush secim = new SolidBrush(Color.FromArgb(60, Color.White)))
                    {
                        g.FillRectangle(secim, alan);
                    }
                }
                g.DrawImage(resim, alan.X + 22, alan.Y + 4, 48, 48);
                Rectangle yaziAlani = new Rectangle(alan.X, alan.Y + 56, alan.Width, 34);
                TextRenderer.DrawText(g, uygulamalar[i, 1], ikonYazisi, yaziAlani, Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.Top | TextFormatFlags.WordBreak);
            }

            Size boyut = TextRenderer.MeasureText(selam, selamYazisi);
            Point konum = new Point(masaustuAlani.ClientSize.Width - boyut.Width - 24, 16);
            TextRenderer.DrawText(g, selam, selamYazisi, konum, Color.White);
        }

        // tıklanan noktada hangi ikon var, yoksa -1
        private int IkonBul(Point nokta)
        {
            for (int i = 0; i < ikonAlanlari.Count; i++)
            {
                if (ikonAlanlari[i].Contains(nokta))
                {
                    return i;
                }
            }
            return -1;
        }

        // MdiClient çift tıklama mesajı almıyor, o yüzden iki tıklama arasındaki süreye kendimiz bakıyoruz
        private void MasaustuAlani_MouseDown(object sender, MouseEventArgs e)
        {
            int ikon = IkonBul(e.Location);
            DateTime simdi = DateTime.Now;
            bool ciftTiklama = ikon >= 0 && ikon == seciliIkon
                && (simdi - sonTiklama).TotalMilliseconds <= SystemInformation.DoubleClickTime;

            seciliIkon = ikon;
            sonTiklama = simdi;
            masaustuAlani.Invalidate();

            if (ciftTiklama)
            {
                sonTiklama = DateTime.MinValue;
                UygulamaAc(uygulamalar[ikon, 0]);
            }
        }

        private void MasaustuAlani_Resize(object sender, EventArgs e)
        {
            IkonlariOlustur();
        }

        private Image IkonResmi(string ad)
        {
            switch (ad)
            {
                case "odevler": return Properties.Resources.ikon_odevler;
                case "karne": return Properties.Resources.ikon_karne;
                case "dersprogrami": return Properties.Resources.ikon_dersprogrami;
                case "pomodoro": return Properties.Resources.ikon_pomodoro;
                case "notdefteri": return Properties.Resources.ikon_notdefteri;
                case "oyunlar": return Properties.Resources.ikon_oyunlar;
                case "ayarlar": return Properties.Resources.ikon_ayarlar;
                case "supheli": return Properties.Resources.ikon_supheli;
                default: return Properties.Resources.ikon_cop;
            }
        }

        private void BaslatMenusunuOlustur()
        {
            baslatMenusu.Items.Clear();
            for (int i = 0; i < uygulamalar.GetLength(0); i++)
            {
                ToolStripMenuItem oge = new ToolStripMenuItem(uygulamalar[i, 1], IkonResmi(uygulamalar[i, 0]));
                oge.Tag = uygulamalar[i, 0];
                oge.Click += BaslatOgesi_Click;
                baslatMenusu.Items.Add(oge);
            }
            baslatMenusu.Items.Add(new ToolStripSeparator());
            ToolStripMenuItem kapat = new ToolStripMenuItem("Tepsiye küçült");
            kapat.Click += delegate { Close(); };
            baslatMenusu.Items.Add(kapat);
        }

        private void BaslatOgesi_Click(object sender, EventArgs e)
        {
            UygulamaAc((string)((ToolStripItem)sender).Tag);
        }

        private void baslatDugmesi_Click(object sender, EventArgs e)
        {
            baslatMenusu.Show(baslatDugmesi, 0, -baslatMenusu.Height);
        }

        private void odevDugmesi_Click(object sender, EventArgs e)
        {
            UygulamaAc("odevler");
        }

        // kısa adı verilen uygulamanın formunu oluşturur, henüz yoksa null
        private Form UygulamaOlustur(string ad)
        {
            switch (ad)
            {
                case "odevler": return new OdevlerForm();
                case "karne": return new KarneForm();
                default: return null;
            }
        }

        public void UygulamaAc(string ad)
        {
            Form form = UygulamaOlustur(ad);
            if (form == null)
            {
                MessageBox.Show("Bu uygulama yakında geliyor 🙂", "ÖğrenciOS", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            UygulamaAc(form);
        }

        // aynı uygulama zaten açıksa yenisini açmak yerine onu öne getirir
        public void UygulamaAc(Form form)
        {
            foreach (Form acik in MdiChildren)
            {
                if (acik.GetType() == form.GetType())
                {
                    if (acik.WindowState == FormWindowState.Minimized)
                    {
                        acik.WindowState = FormWindowState.Normal;
                    }
                    acik.Activate();
                    form.Dispose();
                    return;
                }
            }

            form.MdiParent = this;
            Tema.Uygula(form);
            form.FormClosed += AltPencere_FormClosed;
            form.Show();
        }

        private void AltPencere_FormClosed(object sender, FormClosedEventArgs e)
        {
            // form kapanırken MdiChildren listesinden hemen çıkmıyor, biraz sonra yeniliyoruz
            BeginInvoke(new Action(AcikPencereleriYenile));
        }

        private void MasaustuForm_MdiChildActivate(object sender, EventArgs e)
        {
            AcikPencereleriYenile();
        }

        // görev çubuğundaki açık pencere düğmeleri
        private void AcikPencereleriYenile()
        {
            acikPencereler.Controls.Clear();
            foreach (Form form in MdiChildren)
            {
                if (form.IsDisposed || !form.Visible)
                {
                    continue;
                }
                Button dugme = new Button();
                dugme.Text = form.Text;
                dugme.Tag = form;
                dugme.AutoSize = false;
                dugme.Size = new Size(150, 36);
                dugme.FlatStyle = FlatStyle.Flat;
                dugme.FlatAppearance.BorderSize = 0;
                dugme.ForeColor = Tema.GorevCubuguYazi;
                dugme.Font = new Font("Segoe UI", 9f);
                dugme.TextAlign = ContentAlignment.MiddleLeft;
                if (form == ActiveMdiChild)
                {
                    dugme.BackColor = Tema.GorevCubuguUzeri;
                    dugme.Font = new Font("Segoe UI Semibold", 9f);
                }
                dugme.Click += PencereDugmesi_Click;
                acikPencereler.Controls.Add(dugme);
            }
        }

        private void PencereDugmesi_Click(object sender, EventArgs e)
        {
            Form form = (Form)((Button)sender).Tag;
            if (form.WindowState == FormWindowState.Minimized)
            {
                form.WindowState = FormWindowState.Normal;
            }
            form.Activate();
        }

        public void RenkleriUygula()
        {
            gorevCubugu.BackColor = Tema.GorevCubugu;
            foreach (Control kontrol in new Control[] { baslatDugmesi, seriEtiketi, pomodoroEtiketi, saatEtiketi })
            {
                kontrol.ForeColor = Tema.GorevCubuguYazi;
            }
            baslatDugmesi.FlatAppearance.MouseOverBackColor = Tema.GorevCubuguUzeri;
            odevDugmesi.FlatAppearance.MouseOverBackColor = Tema.GorevCubuguUzeri;
            rozetEtiketi.BackColor = Color.FromArgb(220, 38, 38);
            AcikPencereleriYenile();
        }

        public void DuvarKagidiniYenile()
        {
            string renk = Veritabani.AyarGetir("DuvarKagidiRengi", "#2B5876");
            masaustuAlani.BackColor = ColorTranslator.FromHtml(renk);
            masaustuAlani.BackgroundImage = Veritabani.ByteToResim(Veritabani.ResimGetir("DuvarKagidi"));
            masaustuAlani.BackgroundImageLayout = ImageLayout.Stretch;
        }

        public void SelamiYenile()
        {
            int saat = DateTime.Now.Hour;
            string yazi = "İyi akşamlar";
            if (saat >= 5 && saat < 12)
            {
                yazi = "Günaydın";
            }
            else if (saat >= 12 && saat < 18)
            {
                yazi = "İyi günler";
            }

            string ad = Veritabani.AyarGetir("KullaniciAdi", "").Trim();
            if (ad != "")
            {
                yazi += ", " + ad;
            }
            selam = yazi + " 👋";
            masaustuAlani.Invalidate();
        }

        public void GorevCubugunuYenile()
        {
            int rozet = OdevKurallari.RozetSayisi(Veritabani.OdevleriGetir(false), DateTime.Now);
            rozetEtiketi.Text = rozet > 9 ? "9+" : rozet.ToString();
            rozetEtiketi.Visible = rozet > 0;

            string seri = Veritabani.AyarGetir("Seri", "0");
            seriEtiketi.Text = "🔥 " + seri;

            copDolu = Veritabani.CoptekiSayi() > 0;
            masaustuAlani.Invalidate();
        }

        private void saatZamanlayici_Tick(object sender, EventArgs e)
        {
            DateTime simdi = DateTime.Now;
            saatEtiketi.Text = simdi.ToString("HH:mm") + Environment.NewLine + simdi.ToString("dd.MM.yyyy");
            if (simdi.Second == 0)
            {
                SelamiYenile();
            }
        }

        // X'e basınca program kapanmaz, tepsiye iner
        private void MasaustuForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            // sadece Çıkış menüsünde veya Windows kapanırken gerçekten kapanır
            if (cikisYapiliyor || e.CloseReason == CloseReason.WindowsShutDown || e.CloseReason == CloseReason.TaskManagerClosing)
            {
                return;
            }
            e.Cancel = true;
            Hide();
            if (!tepsiBalonuGosterildi)
            {
                tepsi.ShowBalloonTip(3000, "ÖğrenciOS", "Burada bekliyorum, ödev yaklaşınca haber veririm.", ToolTipIcon.Info);
                tepsiBalonuGosterildi = true;
            }
        }

        // ilk kontrol açılıştan 3 sn sonra, sonra dakikada bir
        private void kontrolZamanlayici_Tick(object sender, EventArgs e)
        {
            kontrolZamanlayici.Interval = 60000;
            if (ilkKontrol)
            {
                ilkKontrol = false;
                BugunTeslimBalonu();
            }
            OdevleriKontrolEt();
        }

        private void BugunTeslimBalonu()
        {
            DateTime simdi = DateTime.Now;
            if (OdevKurallari.SessizSaatMi(simdi))
            {
                return;
            }
            int sayi = 0;
            foreach (Odev odev in Veritabani.OdevleriGetir(false))
            {
                if (!odev.Tamamlandi && odev.SonTeslim.Date == simdi.Date && odev.SonTeslim > simdi)
                {
                    sayi++;
                }
            }
            if (sayi > 0)
            {
                BalonEkle("📅 Bugün teslim: " + sayi + " ödev");
            }
        }

        // çöp temizliği, seri ve hatırlatmalar. Ödevler formu da değişiklikten sonra çağırıyor
        public void OdevleriKontrolEt()
        {
            DateTime simdi = DateTime.Now;
            TimeSpan aksamSaati = TimeSpan.Parse(Veritabani.AyarGetir("AksamSaati", "20:00"));
            List<Odev> odevler = Veritabani.OdevleriGetir(false);
            List<Odev> hatirlatilacaklar = new List<Odev>();
            string gecikenDers = null;

            foreach (Odev odev in odevler)
            {
                if (OdevKurallari.CopeGitmeliMi(odev, simdi))
                {
                    Veritabani.OdevCopeGonder(odev.Id);
                    continue;
                }
                // gece seri sönmesin, sabah haber verelim
                if (!OdevKurallari.SessizSaatMi(simdi) && OdevKurallari.SeriyiBozarMi(odev, simdi))
                {
                    Veritabani.SeriIslendiIsaretle(odev.Id);
                    gecikenDers = odev.DersAdi;
                }
                if (OdevKurallari.HatirlatmaZamaniMi(odev, simdi, aksamSaati))
                {
                    hatirlatilacaklar.Add(odev);
                }
            }

            if (gecikenDers != null)
            {
                bool seriVardi = Veritabani.AyarGetir("Seri", "0") != "0";
                Veritabani.AyarKaydet("Seri", "0");
                if (seriVardi)
                {
                    BalonEkle("🔥 Serin söndü! (" + gecikenDers + " gecikti)");
                }
            }

            if (hatirlatilacaklar.Count > 0)
            {
                BalonEkle(OdevKurallari.BalonMetni(hatirlatilacaklar, simdi));
                foreach (Odev odev in hatirlatilacaklar)
                {
                    Veritabani.SonHatirlatmaKaydet(odev.Id, simdi);
                }
            }

            GorevCubugunuYenile();
        }

        // balonlar üst üste binmesin diye sıraya koyuyoruz
        private void BalonEkle(string metin)
        {
            balonKuyrugu.Enqueue(metin);
            if (!balonZamanlayici.Enabled)
            {
                balonZamanlayici_Tick(null, null);
                balonZamanlayici.Start();
            }
        }

        private void balonZamanlayici_Tick(object sender, EventArgs e)
        {
            if (balonKuyrugu.Count == 0)
            {
                balonZamanlayici.Stop();
                return;
            }
            tepsi.ShowBalloonTip(5000, "ÖğrenciOS", balonKuyrugu.Dequeue(), ToolTipIcon.Info);
        }

        public void Goster()
        {
            GizliBasla = false;
            Show();
            WindowState = FormWindowState.Maximized;
            Activate();
        }

        private void acMenuOgesi_Click(object sender, EventArgs e)
        {
            Goster();
        }

        private void cikisMenuOgesi_Click(object sender, EventArgs e)
        {
            cikisYapiliyor = true;
            tepsi.Visible = false;
            Application.Exit();
        }
    }
}
