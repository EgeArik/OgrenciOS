using System;
using System.Windows.Forms;

namespace OgrenciOS
{
    // hem yeni ödev hem düzenleme için. duzenlenecek null ise yeni ödev
    public partial class OdevEkleForm : Form
    {
        private Odev odev;

        public OdevEkleForm(Odev duzenlenecek)
        {
            InitializeComponent();
            Tema.Uygula(this);
            iptalDugmesi.BackColor = Tema.Cizgi;
            iptalDugmesi.ForeColor = Tema.Yazi;
            iptalDugmesi.FlatStyle = FlatStyle.Flat;
            iptalDugmesi.FlatAppearance.BorderSize = 0;

            foreach (Ders ders in Veritabani.DersleriGetir())
            {
                dersKutusu.Items.Add(ders);
            }
            if (dersKutusu.Items.Count == 0)
            {
                hataSaglayici.SetError(dersKutusu, "Henüz ders yok. Önce Karne'den ders ekle.");
            }

            odev = duzenlenecek;
            if (odev == null)
            {
                // varsayılan: yarın sabah 09:00
                DateTime yarin = DateTime.Today.AddDays(1);
                tarihSecici.Value = yarin;
                saatSecici.Value = yarin.AddHours(9);
                herGunSaati.Value = DateTime.Today.AddHours(20);
            }
            else
            {
                Text = "Ödevi düzenle";
                FormuDoldur();
            }
            hatirlatma_CheckedChanged(null, null);
        }

        private void FormuDoldur()
        {
            foreach (Ders ders in dersKutusu.Items)
            {
                if (ders.Id == odev.DersId)
                {
                    dersKutusu.SelectedItem = ders;
                }
            }
            aciklamaKutusu.Text = odev.Aciklama;
            tarihSecici.Value = odev.SonTeslim.Date;
            saatSecici.Value = odev.SonTeslim;
            kolayRadyo.Checked = odev.Zorluk == 0;
            ortaRadyo.Checked = odev.Zorluk == 1;
            zorRadyo.Checked = odev.Zorluk == 2;

            herGunSaati.Value = DateTime.Today + odev.HatirlatmaSaati;
            aralikKutusu.Value = Math.Max(1, Math.Min(24, odev.HatirlatmaAraligiSaat));
            aksamRadyo.Checked = odev.HatirlatmaTipi == HatirlatmaTipi.OncekiAksam;
            herGunRadyo.Checked = odev.HatirlatmaTipi == HatirlatmaTipi.HerGun;
            herNSaatRadyo.Checked = odev.HatirlatmaTipi == HatirlatmaTipi.HerNSaat;
            yokRadyo.Checked = odev.HatirlatmaTipi == HatirlatmaTipi.Yok;
        }

        // saat ve aralık kutuları sadece kendi seçenekleri seçiliyken açık
        private void hatirlatma_CheckedChanged(object sender, EventArgs e)
        {
            herGunSaati.Enabled = herGunRadyo.Checked;
            aralikKutusu.Enabled = herNSaatRadyo.Checked;
        }

        private void kaydetDugmesi_Click(object sender, EventArgs e)
        {
            hataSaglayici.Clear();
            int? dersId = null;
            if (dersKutusu.SelectedItem != null)
            {
                dersId = ((Ders)dersKutusu.SelectedItem).Id;
            }

            string hata = OdevKurallari.GirdiHatasi(dersId, aciklamaKutusu.Text);
            if (hata != null)
            {
                if (dersId == null)
                {
                    hataSaglayici.SetError(dersKutusu, hata);
                    dersKutusu.Focus();
                }
                else
                {
                    hataSaglayici.SetError(aciklamaKutusu, hata);
                    aciklamaKutusu.Focus();
                }
                return;
            }

            DateTime sonTeslim = tarihSecici.Value.Date + saatSecici.Value.TimeOfDay;
            sonTeslim = sonTeslim.AddSeconds(-sonTeslim.Second);
            if (sonTeslim < DateTime.Now)
            {
                DialogResult cevap = MessageBox.Show("Bu tarih geçmiş. Ödev gecikmiş olarak kaydedilecek, devam edilsin mi?",
                    "Geçmiş tarih", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                if (cevap != DialogResult.Yes)
                {
                    return;
                }
            }

            bool yeni = odev == null;
            if (yeni)
            {
                odev = new Odev();
            }
            odev.DersId = dersId.Value;
            odev.Aciklama = aciklamaKutusu.Text.Trim();
            odev.SonTeslim = sonTeslim;
            odev.Zorluk = kolayRadyo.Checked ? 0 : (zorRadyo.Checked ? 2 : 1);
            odev.HatirlatmaSaati = new TimeSpan(herGunSaati.Value.Hour, herGunSaati.Value.Minute, 0);
            odev.HatirlatmaAraligiSaat = (int)aralikKutusu.Value;
            if (herGunRadyo.Checked)
            {
                odev.HatirlatmaTipi = HatirlatmaTipi.HerGun;
            }
            else if (herNSaatRadyo.Checked)
            {
                odev.HatirlatmaTipi = HatirlatmaTipi.HerNSaat;
            }
            else if (yokRadyo.Checked)
            {
                odev.HatirlatmaTipi = HatirlatmaTipi.Yok;
            }
            else
            {
                odev.HatirlatmaTipi = HatirlatmaTipi.OncekiAksam;
            }

            if (yeni)
            {
                Veritabani.OdevEkle(odev);
            }
            else
            {
                Veritabani.OdevGuncelle(odev);
            }
            DialogResult = DialogResult.OK;
        }
    }
}
