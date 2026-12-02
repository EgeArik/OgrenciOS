using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace OgrenciOS
{
    public partial class KarneForm : Form
    {
        private List<DersNotlari> karne = new List<DersNotlari>();
        private bool duzenlemeModu = false;
        private int duzenlenenDersId = -1;

        public KarneForm()
        {
            InitializeComponent();
        }

        private void KarneForm_Load(object sender, EventArgs e)
        {
            Tema.TabloStili(tablo);
            silDugmesi.FlatStyle = FlatStyle.Flat;
            silDugmesi.FlatAppearance.BorderColor = Tema.Tehlike;
            silDugmesi.ForeColor = Tema.Tehlike;
            silDugmesi.BackColor = Tema.Arka;
            uyariEtiketi.ForeColor = Tema.Soluk;

            // sütunlar: Ders, Kr, 1. dönem 4 not + ort, 2. dönem 4 not + ort, yıl sonu, durum
            string[] basliklar = { "Ders", "Kr", "1.Y1", "1.Y2", "1.P1", "1.P2", "1. Dönem", "2.Y1", "2.Y2", "2.P1", "2.P2", "2. Dönem", "Yıl sonu", "Durum" };
            int[] genislikler = { 170, 36, 46, 46, 46, 46, 76, 46, 46, 46, 46, 76, 76, 220 };
            for (int i = 0; i < basliklar.Length; i++)
            {
                int sira = tablo.Columns.Add("s" + i, basliklar[i]);
                tablo.Columns[sira].Width = genislikler[i];
                tablo.Columns[sira].SortMode = DataGridViewColumnSortMode.NotSortable;
                if (i >= 1 && i <= 12)
                {
                    tablo.Columns[sira].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
            }
            tablo.Columns[13].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            // ortalama sütunları kalın
            Font kalin = new Font(tablo.Font, FontStyle.Bold);
            tablo.Columns[6].DefaultCellStyle.Font = kalin;
            tablo.Columns[11].DefaultCellStyle.Font = kalin;
            tablo.Columns[12].DefaultCellStyle.Font = kalin;

            hedefKutusu.SelectedIndex = 1;
            hedefDonemKutusu.SelectedIndex = DateTime.Now.Month >= 2 && DateTime.Now.Month <= 6 ? 1 : 0;
            Yenile(-1);
        }

        private void Yenile(int seciliDersId)
        {
            karne = Veritabani.KarneGetir();

            string yazilan = dersKutusu.Text;
            dersKutusu.Items.Clear();
            foreach (DersNotlari ders in karne)
            {
                dersKutusu.Items.Add(ders.Ad);
            }
            dersKutusu.Text = yazilan;

            tablo.Rows.Clear();
            foreach (DersNotlari ders in karne)
            {
                double? yilSonu = Hesaplama.YilSonu(ders);
                int i = tablo.Rows.Add(ders.Ad, ders.Kredi,
                    NotYaz(ders.Donem1[0]), NotYaz(ders.Donem1[1]), NotYaz(ders.Donem1[2]), NotYaz(ders.Donem1[3]),
                    Hesaplama.Yaz(Hesaplama.DonemOrtalamasi(ders.Donem1)),
                    NotYaz(ders.Donem2[0]), NotYaz(ders.Donem2[1]), NotYaz(ders.Donem2[2]), NotYaz(ders.Donem2[3]),
                    Hesaplama.Yaz(Hesaplama.DonemOrtalamasi(ders.Donem2)),
                    Hesaplama.Yaz(yilSonu), DurumYazisi(ders));
                tablo.Rows[i].Tag = ders;

                // 50 altı: kırmızı + işaret, sadece renge güvenmiyoruz
                if (yilSonu != null && yilSonu.Value < 50)
                {
                    tablo.Rows[i].Cells[12].Value = "⚠ " + Hesaplama.Yaz(yilSonu);
                    tablo.Rows[i].Cells[12].Style.ForeColor = Tema.Tehlike;
                }
                if (ders.DersId == seciliDersId)
                {
                    tablo.CurrentCell = tablo.Rows[i].Cells[0];
                }
            }

            bool bos = karne.Count == 0;
            bosEtiketi.Visible = bos;
            tablo.Visible = !bos;
            OzetiYaz();
        }

        private string NotYaz(int? not)
        {
            if (not == null)
            {
                return "–";
            }
            return not.Value.ToString();
        }

        private string DurumYazisi(DersNotlari ders)
        {
            double? yilSonu = Hesaplama.YilSonu(ders);
            if (yilSonu == null)
            {
                return "Henüz not yok";
            }
            double? gereken = Hesaplama.GecmekIcinGereken(ders);
            if (gereken == null)
            {
                return yilSonu.Value >= 50 ? "Geçti ✅" : "Kaldı ❌";
            }
            if (gereken.Value <= 0)
            {
                return "✅ Geçmek garanti";
            }
            if (gereken.Value > 100)
            {
                return "💀 Geçmek imkânsız";
            }
            return "Geçmek için ort. " + Hesaplama.Yaz(Hesaplama.YukariYuvarla(gereken.Value)) + " lazım";
        }

        private void OzetiYaz()
        {
            double? d1 = Hesaplama.KrediliDonemOrtalamasi(karne, 1);
            double? d2 = Hesaplama.KrediliDonemOrtalamasi(karne, 2);
            double? yil = Hesaplama.KrediliYilSonu(karne);
            ozetEtiketi.Text = "1. Dönem: " + Hesaplama.Yaz(d1) + BelgeEki(d1)
                + "      2. Dönem: " + Hesaplama.Yaz(d2) + BelgeEki(d2)
                + "      Yıl sonu: " + Hesaplama.Yaz(yil) + "      (kredili ortalama)";

            gerekenEtiketi.Text = GerekenYazisi();

            int riskli = Hesaplama.RiskliDersSayisi(karne);
            switch (Hesaplama.SinifDurumunuBul(riskli))
            {
                case SinifDurumu.Gecti:
                    sinifEtiketi.Text = karne.Count == 0 ? "" : "🟢 Şu an bütün derslerden geçiyorsun";
                    sinifEtiketi.ForeColor = Tema.Basari;
                    break;
                case SinifDurumu.Sorumlu:
                    sinifEtiketi.Text = "🟡 " + riskli + " derste risk var → sorumlu geçersin";
                    sinifEtiketi.ForeColor = Tema.Uyari;
                    break;
                default:
                    sinifEtiketi.Text = "🔴 " + riskli + " derste risk var → sınıfta kalırsın 💀";
                    sinifEtiketi.ForeColor = Tema.Tehlike;
                    break;
            }
        }

        private string BelgeEki(double? ortalama)
        {
            string belge = Hesaplama.BelgeDurumu(ortalama);
            return belge == "" ? "" : " (" + belge + ")";
        }

        private string GerekenYazisi()
        {
            if (karne.Count == 0 || hedefKutusu.SelectedIndex < 0 || hedefDonemKutusu.SelectedIndex < 0)
            {
                return "";
            }
            int donem = hedefDonemKutusu.SelectedIndex + 1;
            bool takdir = hedefKutusu.SelectedIndex == 1;
            double? gereken = Hesaplama.BelgeIcinGereken(karne, donem, takdir ? 85 : 70);

            if (gereken == null)
            {
                string belge = Hesaplama.BelgeDurumu(Hesaplama.KrediliDonemOrtalamasi(karne, donem));
                return "Bu dönemin bütün notları girilmiş. Sonuç: " + (belge == "" ? "belge yok" : belge);
            }

            // takdir imkânsızsa teşekkür için gerekeni de söyle
            if (takdir && gereken.Value > 100)
            {
                double? tesekkur = Hesaplama.BelgeIcinGereken(karne, donem, 70);
                if (tesekkur != null && tesekkur.Value <= 100)
                {
                    return "💀 Takdir imkânsız. Teşekkür için kalanlardan ort. "
                        + Hesaplama.Yaz(Hesaplama.YukariYuvarla(Math.Max(0, tesekkur.Value))) + " yeter.";
                }
            }
            return Hesaplama.GerekenMesaji(gereken);
        }

        private void hedef_Degisti(object sender, EventArgs e)
        {
            gerekenEtiketi.Text = GerekenYazisi();
        }

        private int SeciliDonem()
        {
            return donem1Radyo.Checked ? 1 : 2;
        }

        private int SeciliNotSirasi()
        {
            if (y2Radyo.Checked) return 1;
            if (p1Radyo.Checked) return 2;
            if (p2Radyo.Checked) return 3;
            return 0;
        }

        private DersNotlari AdlaBul(string ad)
        {
            foreach (DersNotlari ders in karne)
            {
                if (ders.Ad.ToLower(Hesaplama.Turkce) == ad.Trim().ToLower(Hesaplama.Turkce))
                {
                    return ders;
                }
            }
            return null;
        }

        // listeden ders seçince kredisi de gelsin
        private void dersKutusu_SelectedIndexChanged(object sender, EventArgs e)
        {
            DersNotlari ders = AdlaBul(dersKutusu.Text);
            if (ders != null && !duzenlemeModu)
            {
                krediKutusu.Value = Math.Max(1, Math.Min(12, ders.Kredi));
            }
        }

        // düzenleme modunda dönem/not türü değişince o hücredeki not kutuya gelir
        private void secim_Degisti(object sender, EventArgs e)
        {
            RadioButton radyo = sender as RadioButton;
            if (radyo != null && !radyo.Checked)
            {
                return;
            }
            if (duzenlemeModu)
            {
                DersNotlari ders = IdIleBul(duzenlenenDersId);
                if (ders != null)
                {
                    notKutusu.Text = NotYaz(ders.DonemNotlari(SeciliDonem())[SeciliNotSirasi()]).Replace("–", "");
                }
            }
        }

        private DersNotlari IdIleBul(int id)
        {
            foreach (DersNotlari ders in karne)
            {
                if (ders.DersId == id)
                {
                    return ders;
                }
            }
            return null;
        }

        private void kaydetDugmesi_Click(object sender, EventArgs e)
        {
            hataSaglayici.Clear();
            string ad = dersKutusu.Text.Trim();
            int kredi = (int)krediKutusu.Value;
            if (ad == "")
            {
                hataSaglayici.SetError(dersKutusu, "Ders adını yaz.");
                dersKutusu.Focus();
                return;
            }

            int? puan = null;
            string notMetni = notKutusu.Text.Trim();
            if (notMetni != "")
            {
                int deger;
                if (!Hesaplama.NotGecerliMi(notMetni, out deger))
                {
                    hataSaglayici.SetError(notKutusu, "Not 0 ile 100 arasında bir tam sayı olmalı.");
                    notKutusu.Focus();
                    return;
                }
                puan = deger;
            }

            int dersId;
            string tur = Veritabani.NotTurleri[SeciliNotSirasi()];
            if (duzenlemeModu)
            {
                dersId = duzenlenenDersId;
                if (!Veritabani.DersGuncelle(dersId, ad, kredi))
                {
                    hataSaglayici.SetError(dersKutusu, "Bu isimde başka bir ders var.");
                    return;
                }
                // düzenlemede boş kutu = o notu sil
                Veritabani.NotKaydet(dersId, SeciliDonem(), tur, puan);
                DuzenlemeyiBitir();
                durumEtiketi.Text = "✔ " + ad + " güncellendi.";
            }
            else
            {
                DersNotlari varOlan = AdlaBul(ad);
                if (varOlan != null)
                {
                    dersId = varOlan.DersId;
                    Veritabani.DersGuncelle(dersId, varOlan.Ad, kredi);
                }
                else
                {
                    dersId = Veritabani.DersEkle(ad, kredi);
                }
                if (puan != null)
                {
                    Veritabani.NotKaydet(dersId, SeciliDonem(), tur, puan);
                    durumEtiketi.Text = "✔ " + ad + " için " + SeciliDonem() + ". dönem " + tur + " notu kaydedildi: " + puan;
                }
                else
                {
                    durumEtiketi.Text = "✔ " + ad + " kaydedildi. Şimdi notunu girebilirsin.";
                }
            }
            durumEtiketi.ForeColor = Tema.Basari;
            notKutusu.Clear();
            Yenile(dersId);
            notKutusu.Focus();
        }

        private void duzenleDugmesi_Click(object sender, EventArgs e)
        {
            if (tablo.CurrentRow == null || !tablo.Visible)
            {
                durumEtiketi.Text = "Önce tablodan bir ders seç.";
                durumEtiketi.ForeColor = Tema.Soluk;
                return;
            }
            DersNotlari ders = (DersNotlari)tablo.CurrentRow.Tag;
            duzenlemeModu = true;
            duzenlenenDersId = ders.DersId;
            dersKutusu.Text = ders.Ad;
            krediKutusu.Value = Math.Max(1, Math.Min(12, ders.Kredi));
            kaydetDugmesi.Text = "Güncelle";
            secim_Degisti(null, null);
            durumEtiketi.Text = "✏ " + ders.Ad + " düzenleniyor. Notu silmek için kutuyu boş bırakıp Güncelle'ye bas.";
            durumEtiketi.ForeColor = Tema.Yazi;
            notKutusu.Focus();
        }

        private void tablo_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                duzenleDugmesi_Click(sender, e);
            }
        }

        private void DuzenlemeyiBitir()
        {
            duzenlemeModu = false;
            duzenlenenDersId = -1;
            kaydetDugmesi.Text = "Notu kaydet";
        }

        private void silDugmesi_Click(object sender, EventArgs e)
        {
            if (tablo.CurrentRow == null || !tablo.Visible)
            {
                return;
            }
            DersNotlari ders = (DersNotlari)tablo.CurrentRow.Tag;
            int notSayisi = 0;
            for (int i = 0; i < 4; i++)
            {
                if (ders.Donem1[i] != null) notSayisi++;
                if (ders.Donem2[i] != null) notSayisi++;
            }
            int odevSayisi = 0;
            foreach (Odev odev in Veritabani.OdevleriGetir(false))
            {
                if (odev.DersId == ders.DersId) odevSayisi++;
            }

            string mesaj = ders.Ad + " dersi ve " + notSayisi + " notu kalıcı olarak silinecek.";
            if (odevSayisi > 0)
            {
                mesaj += " Bu dersin " + odevSayisi + " ödevi Çöp Kutusu'na gider.";
            }
            mesaj += "\n\nDersi silmek istiyor musun?";
            DialogResult cevap = MessageBox.Show(mesaj, "Dersi sil", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (cevap != DialogResult.Yes)
            {
                return;
            }
            Veritabani.DersSil(ders.DersId);
            DuzenlemeyiBitir();
            dersKutusu.Text = "";
            durumEtiketi.Text = "🗑 " + ders.Ad + " silindi.";
            durumEtiketi.ForeColor = Tema.Soluk;
            Yenile(-1);

            MasaustuForm masaustu = MdiParent as MasaustuForm;
            if (masaustu != null)
            {
                masaustu.GorevCubugunuYenile();
            }
        }

        private void eokulDugmesi_Click(object sender, EventArgs e)
        {
            Process.Start("https://e-okul.meb.gov.tr");
        }
    }
}
