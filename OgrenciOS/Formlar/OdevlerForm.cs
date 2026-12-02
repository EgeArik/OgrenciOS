using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace OgrenciOS
{
    public partial class OdevlerForm : Form
    {
        private List<Odev> tumOdevler = new List<Odev>();
        private int geriAlinacakId = -1;
        private bool yukleniyor = false;

        // kutlama için düşen yıldızlar
        private List<Label> konfetiler = new List<Label>();
        private int konfetiSuresi = 0;
        private Random rastgele = new Random();

        public OdevlerForm()
        {
            InitializeComponent();
        }

        private void OdevlerForm_Load(object sender, EventArgs e)
        {
            Tema.TabloStili(tablo);
            silDugmesi.FlatStyle = FlatStyle.Flat;
            silDugmesi.FlatAppearance.BorderSize = 1;
            silDugmesi.FlatAppearance.BorderColor = Tema.Tehlike;
            silDugmesi.ForeColor = Tema.Tehlike;
            silDugmesi.BackColor = Tema.Arka;
            seritPaneli.BackColor = Tema.GorevCubugu;
            seritEtiketi.ForeColor = Tema.GorevCubuguYazi;
            geriAlBaglantisi.LinkColor = Color.FromArgb(253, 186, 116);
            geriAlBaglantisi.ActiveLinkColor = Color.White;

            yukleniyor = true;
            dersFiltresi.Items.Add("Bütün dersler");
            foreach (Ders ders in Veritabani.DersleriGetir())
            {
                dersFiltresi.Items.Add(ders);
            }
            dersFiltresi.SelectedIndex = 0;

            // son seçilen filtre hatırlanıyor
            string filtre = Veritabani.AyarGetir("OdevFiltresi", "Bekleyen");
            tumuRadyo.Checked = filtre == "Tumu";
            tamamlananRadyo.Checked = filtre == "Tamamlanan";
            gecikenRadyo.Checked = filtre == "Geciken";
            bekleyenRadyo.Checked = filtre == "Bekleyen";
            yukleniyor = false;

            Yenile();
        }

        public void Yenile()
        {
            Yenile(-1);
        }

        // listeyi baştan doldurur. seciliId verilirse o satır seçili kalır
        private void Yenile(int seciliId)
        {
            int eskiSira = tablo.CurrentRow != null ? tablo.CurrentRow.Index : 0;
            tumOdevler = Veritabani.OdevleriGetir(false);
            DateTime simdi = DateTime.Now;

            tablo.Rows.Clear();
            foreach (Odev odev in tumOdevler)
            {
                if (!FiltreyeUyuyorMu(odev, simdi))
                {
                    continue;
                }
                int i = tablo.Rows.Add(odev.DersAdi, odev.Aciklama, odev.SonTeslim.ToString("dd.MM.yyyy HH:mm"),
                    KalanYazisi(odev, simdi), ZorlukYazisi(odev.Zorluk));
                DataGridViewRow satir = tablo.Rows[i];
                satir.Tag = odev;
                SatiriBoya(satir, OdevKurallari.AciliyetBul(odev, simdi));
            }

            // seçim: önce aynı ödev, yoksa eski sıradaki (silinen ödevin komşusu)
            tablo.ClearSelection();
            if (tablo.Rows.Count > 0)
            {
                int sira = Math.Min(eskiSira, tablo.Rows.Count - 1);
                foreach (DataGridViewRow satir in tablo.Rows)
                {
                    if (((Odev)satir.Tag).Id == seciliId)
                    {
                        sira = satir.Index;
                    }
                }
                tablo.CurrentCell = tablo.Rows[sira].Cells[0];
                tablo.Rows[sira].Selected = true;
            }

            BosDurumuGoster();
            sayiEtiketi.Text = tumOdevler.Count + " ödevden " + tablo.Rows.Count + " tanesi gösteriliyor";
            seriBilgisi.Text = "🔥 Seri: " + Veritabani.AyarGetir("Seri", "0") + "   ·   En iyi: " + Veritabani.AyarGetir("EnIyiSeri", "0");
            DugmeleriAyarla();
        }

        private bool FiltreyeUyuyorMu(Odev odev, DateTime simdi)
        {
            Ders ders = dersFiltresi.SelectedItem as Ders;
            if (ders != null && odev.DersId != ders.Id)
            {
                return false;
            }
            if (bekleyenRadyo.Checked)
            {
                return !odev.Tamamlandi && odev.SonTeslim >= simdi;
            }
            if (tamamlananRadyo.Checked)
            {
                return odev.Tamamlandi;
            }
            if (gecikenRadyo.Checked)
            {
                return !odev.Tamamlandi && odev.SonTeslim < simdi;
            }
            return true;
        }

        // renk tek başına yetmesin diye yazıya da işaret koyuyoruz
        private string KalanYazisi(Odev odev, DateTime simdi)
        {
            Aciliyet aciliyet = OdevKurallari.AciliyetBul(odev, simdi);
            string kalan = OdevKurallari.KalanSureYazisi(odev.SonTeslim, simdi);
            if (aciliyet == Aciliyet.Tamamlandi)
            {
                return "✔ Tamamlandı";
            }
            if (aciliyet == Aciliyet.Kirmizi)
            {
                return "⏰ " + kalan;
            }
            if (aciliyet == Aciliyet.Gecikmis)
            {
                return "⚠ " + kalan;
            }
            return kalan;
        }

        private string ZorlukYazisi(int zorluk)
        {
            if (zorluk == 0)
            {
                return "Kolay";
            }
            if (zorluk == 2)
            {
                return "Zor";
            }
            return "Orta";
        }

        private void SatiriBoya(DataGridViewRow satir, Aciliyet aciliyet)
        {
            switch (aciliyet)
            {
                case Aciliyet.Yesil:
                    satir.DefaultCellStyle.BackColor = Tema.SatirYesil;
                    break;
                case Aciliyet.Turuncu:
                    satir.DefaultCellStyle.BackColor = Tema.SatirTuruncu;
                    break;
                case Aciliyet.Kirmizi:
                    satir.DefaultCellStyle.BackColor = Tema.SatirKirmizi;
                    satir.DefaultCellStyle.Font = new Font(tablo.Font, FontStyle.Bold);
                    break;
                case Aciliyet.Gecikmis:
                    satir.DefaultCellStyle.ForeColor = Tema.Soluk;
                    satir.DefaultCellStyle.Font = new Font(tablo.Font, FontStyle.Strikeout);
                    break;
                case Aciliyet.Tamamlandi:
                    satir.DefaultCellStyle.ForeColor = Tema.Soluk;
                    break;
            }
        }

        // hiç ödev yoksa ve filtre yüzünden boşsa farklı mesaj
        private void BosDurumuGoster()
        {
            bool bos = tablo.Rows.Count == 0;
            bosPanel.Visible = bos;
            tablo.Visible = !bos;
            if (!bos)
            {
                return;
            }
            if (tumOdevler.Count == 0)
            {
                bosEtiketi.Text = "Henüz ödev yok 🎉 Keyfine bak, ya da ilk ödevini ekle.";
                bosDugmesi.Text = "+ İlk ödevini ekle";
            }
            else
            {
                bosEtiketi.Text = "Bu filtrede ödev yok.";
                bosDugmesi.Text = "Filtreyi temizle";
            }
        }

        private void bosDugmesi_Click(object sender, EventArgs e)
        {
            if (tumOdevler.Count == 0)
            {
                ekleDugmesi_Click(sender, e);
                return;
            }
            yukleniyor = true;
            dersFiltresi.SelectedIndex = 0;
            tumuRadyo.Checked = true;
            yukleniyor = false;
            filtre_Degisti(null, null);
        }

        private void filtre_Degisti(object sender, EventArgs e)
        {
            if (yukleniyor)
            {
                return;
            }
            // radyo düğmesi kapanırken de bu olay geliyor, onu atlıyoruz
            RadioButton radyo = sender as RadioButton;
            if (radyo != null && !radyo.Checked)
            {
                return;
            }
            string filtre = "Tumu";
            if (bekleyenRadyo.Checked) filtre = "Bekleyen";
            if (tamamlananRadyo.Checked) filtre = "Tamamlanan";
            if (gecikenRadyo.Checked) filtre = "Geciken";
            Veritabani.AyarKaydet("OdevFiltresi", filtre);
            Yenile();
        }

        private Odev SeciliOdev()
        {
            if (tablo.CurrentRow == null || !tablo.Visible)
            {
                return null;
            }
            return (Odev)tablo.CurrentRow.Tag;
        }

        private void tablo_SelectionChanged(object sender, EventArgs e)
        {
            DugmeleriAyarla();
        }

        private void DugmeleriAyarla()
        {
            Odev odev = SeciliOdev();
            bool secili = odev != null;
            duzenleDugmesi.Enabled = secili;
            silDugmesi.Enabled = secili;
            tamamlaDugmesi.Enabled = secili && !odev.Tamamlandi;
            bahaneDugmesi.Enabled = secili && OdevKurallari.AciliyetBul(odev, DateTime.Now) == Aciliyet.Gecikmis;
        }

        private void ekleDugmesi_Click(object sender, EventArgs e)
        {
            using (OdevEkleForm form = new OdevEkleForm(null))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    DegisiklikSonrasi(-1);
                    SeritGoster("Ödev eklendi.", false);
                }
            }
        }

        private void duzenleDugmesi_Click(object sender, EventArgs e)
        {
            Odev odev = SeciliOdev();
            if (odev == null)
            {
                return;
            }
            using (OdevEkleForm form = new OdevEkleForm(odev))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    DegisiklikSonrasi(odev.Id);
                    SeritGoster("Ödev güncellendi.", false);
                }
            }
        }

        private void tablo_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }
            if (bahaneDugmesi.Enabled)
            {
                bahaneDugmesi_Click(sender, e);
            }
            else
            {
                duzenleDugmesi_Click(sender, e);
            }
        }

        private void bahaneDugmesi_Click(object sender, EventArgs e)
        {
            Odev odev = SeciliOdev();
            if (odev == null)
            {
                return;
            }
            using (BahaneForm form = new BahaneForm(odev.DersAdi))
            {
                form.ShowDialog(this);
            }
        }

        private void tamamlaDugmesi_Click(object sender, EventArgs e)
        {
            Odev odev = SeciliOdev();
            if (odev == null || odev.Tamamlandi)
            {
                return;
            }
            DateTime simdi = DateTime.Now;
            Veritabani.OdevTamamla(odev.Id, simdi);

            string mesaj = "✔ Tamamlandı!";
            if (!odev.SeriIslendi)
            {
                int seri = int.Parse(Veritabani.AyarGetir("Seri", "0"));
                int yeniSeri = OdevKurallari.TamamlaninceYeniSeri(seri, simdi, odev.SonTeslim);
                Veritabani.AyarKaydet("Seri", yeniSeri.ToString());
                int enIyi = int.Parse(Veritabani.AyarGetir("EnIyiSeri", "0"));
                if (yeniSeri > enIyi)
                {
                    Veritabani.AyarKaydet("EnIyiSeri", yeniSeri.ToString());
                }
                Veritabani.SeriIslendiIsaretle(odev.Id);

                if (yeniSeri > 0)
                {
                    mesaj += " 🔥 " + yeniSeri + "'li seri";
                }
                else
                {
                    mesaj += " Geç oldu ama olsun, seri sıfırlandı.";
                }
            }

            DegisiklikSonrasi(odev.Id);
            SeritGoster(mesaj, false);
            if (odev.SonTeslim >= simdi)
            {
                KutlamaBaslat();
            }
        }

        // silmek onay sormuyor, çöp kutusuna gidiyor ve geri alınabiliyor
        private void silDugmesi_Click(object sender, EventArgs e)
        {
            Odev odev = SeciliOdev();
            if (odev == null)
            {
                return;
            }
            Veritabani.OdevCopeGonder(odev.Id);
            geriAlinacakId = odev.Id;
            DegisiklikSonrasi(-1);
            SeritGoster("🗑 \"" + odev.Aciklama + "\" Çöp Kutusu'na taşındı.", true);
        }

        private void geriAlBaglantisi_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (geriAlinacakId < 0)
            {
                return;
            }
            Veritabani.OdevGeriAl(geriAlinacakId);
            int id = geriAlinacakId;
            geriAlinacakId = -1;
            DegisiklikSonrasi(id);
            SeritGoster("Ödev geri alındı.", false);
        }

        private void DegisiklikSonrasi(int seciliId)
        {
            MasaustuForm masaustu = MdiParent as MasaustuForm;
            if (masaustu != null)
            {
                masaustu.OdevleriKontrolEt();
            }
            Yenile(seciliId);
            tablo.Focus();
        }

        // formun altındaki şerit, 6 saniye sonra kaybolur
        private void SeritGoster(string mesaj, bool geriAlVar)
        {
            seritEtiketi.Text = mesaj;
            geriAlBaglantisi.Visible = geriAlVar;
            seritPaneli.Visible = true;
            seritZamanlayici.Stop();
            seritZamanlayici.Start();
        }

        private void seritZamanlayici_Tick(object sender, EventArgs e)
        {
            seritZamanlayici.Stop();
            seritPaneli.Visible = false;
            geriAlinacakId = -1;
        }

        private void KutlamaBaslat()
        {
            // Windows'ta animasyonlar kapalıysa kutlama yok
            if (!SystemInformation.UIEffectsEnabled)
            {
                return;
            }
            KonfetiTemizle();
            string[] isaretler = { "★", "✦", "●", "▲", "♥" };
            Color[] renkler = { Color.Gold, Color.DeepPink, Color.DodgerBlue, Color.LimeGreen, Color.OrangeRed };
            for (int i = 0; i < 30; i++)
            {
                Label konfeti = new Label();
                konfeti.AutoSize = true;
                konfeti.BackColor = Color.Transparent;
                konfeti.Text = isaretler[rastgele.Next(isaretler.Length)];
                konfeti.ForeColor = renkler[rastgele.Next(renkler.Length)];
                konfeti.Font = new Font("Segoe UI Symbol", rastgele.Next(12, 22));
                konfeti.Location = new Point(rastgele.Next(ClientSize.Width), rastgele.Next(-120, 0));
                konfeti.Tag = rastgele.Next(4, 10); // düşme hızı
                Controls.Add(konfeti);
                konfeti.BringToFront();
                konfetiler.Add(konfeti);
            }
            konfetiSuresi = 0;
            konfetiZamanlayici.Start();
        }

        private void konfetiZamanlayici_Tick(object sender, EventArgs e)
        {
            konfetiSuresi += konfetiZamanlayici.Interval;
            foreach (Label konfeti in konfetiler)
            {
                konfeti.Top += (int)konfeti.Tag;
                konfeti.Left += rastgele.Next(-2, 3);
            }
            if (konfetiSuresi >= 1500)
            {
                konfetiZamanlayici.Stop();
                KonfetiTemizle();
            }
        }

        private void KonfetiTemizle()
        {
            foreach (Label konfeti in konfetiler)
            {
                Controls.Remove(konfeti);
                konfeti.Dispose();
            }
            konfetiler.Clear();
        }
    }
}
