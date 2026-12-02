using System;
using System.Collections.Generic;

namespace OgrenciOS
{
    // ödevlerle ilgili hesaplar (renk, kalan süre, hatırlatma, seri)
    public static class OdevKurallari
    {
        public static Aciliyet AciliyetBul(Odev odev, DateTime simdi)
        {
            if (odev.Tamamlandi)
            {
                return Aciliyet.Tamamlandi;
            }
            if (simdi > odev.SonTeslim)
            {
                return Aciliyet.Gecikmis;
            }
            TimeSpan kalan = odev.SonTeslim - simdi;
            if (kalan.TotalHours < 24)
            {
                return Aciliyet.Kirmizi;
            }
            if (kalan.TotalHours <= 72)
            {
                return Aciliyet.Turuncu;
            }
            return Aciliyet.Yesil;
        }

        // "2 gün 4 saat", "45 dk", "1 gün gecikti" gibi
        public static string KalanSureYazisi(DateTime sonTeslim, DateTime simdi)
        {
            if (simdi > sonTeslim)
            {
                TimeSpan gecikme = simdi - sonTeslim;
                if (gecikme.Days >= 1)
                {
                    return gecikme.Days + " gün gecikti";
                }
                if (gecikme.Hours >= 1)
                {
                    return gecikme.Hours + " saat gecikti";
                }
                return gecikme.Minutes + " dk gecikti";
            }

            TimeSpan kalan = sonTeslim - simdi;
            if (kalan.Days >= 1)
            {
                if (kalan.Hours == 0)
                {
                    return kalan.Days + " gün";
                }
                return kalan.Days + " gün " + kalan.Hours + " saat";
            }
            if (kalan.Hours >= 1)
            {
                if (kalan.Minutes == 0)
                {
                    return kalan.Hours + " saat";
                }
                return kalan.Hours + " saat " + kalan.Minutes + " dk";
            }
            return kalan.Minutes + " dk";
        }

        // gece 23:00 - sabah 08:00 arası bildirim yok
        public static bool SessizSaatMi(DateTime simdi)
        {
            return simdi.Hour >= 23 || simdi.Hour < 8;
        }

        public static bool HatirlatmaZamaniMi(Odev odev, DateTime simdi, TimeSpan aksamSaati)
        {
            if (odev.Tamamlandi || odev.Copte || simdi >= odev.SonTeslim || SessizSaatMi(simdi))
            {
                return false;
            }

            // ödev kaydedilirken SonHatirlatma o anki saat yapılıyor,
            // böylece eklenir eklenmez eski bir saat için bildirim çıkmıyor
            DateTime sonHatirlatma = DateTime.MinValue;
            if (odev.SonHatirlatma != null)
            {
                sonHatirlatma = odev.SonHatirlatma.Value;
            }

            if (odev.HatirlatmaTipi == HatirlatmaTipi.OncekiAksam)
            {
                DateTime hedef = odev.SonTeslim.Date.AddDays(-1) + aksamSaati;
                return simdi >= hedef && sonHatirlatma < hedef;
            }

            if (odev.HatirlatmaTipi == HatirlatmaTipi.HerGun)
            {
                DateTime bugunkuSaat = simdi.Date + odev.HatirlatmaSaati;
                DateTime sonHedef = bugunkuSaat;
                if (simdi < bugunkuSaat)
                {
                    sonHedef = bugunkuSaat.AddDays(-1);
                }
                return sonHatirlatma < sonHedef;
            }

            if (odev.HatirlatmaTipi == HatirlatmaTipi.HerNSaat)
            {
                return simdi >= sonHatirlatma.AddHours(odev.HatirlatmaAraligiSaat);
            }

            return false;
        }

        // teslimden 3 gün sonra çöpe gider. çöpten geri alındıysa 3 gün daha bekler
        public static bool CopeGitmeliMi(Odev odev, DateTime simdi)
        {
            if (odev.Copte || simdi < odev.SonTeslim.AddDays(3))
            {
                return false;
            }
            if (odev.GeriAlinmaZamani != null && simdi < odev.GeriAlinmaZamani.Value.AddDays(3))
            {
                return false;
            }
            return true;
        }

        public static bool SeriyiBozarMi(Odev odev, DateTime simdi)
        {
            return !odev.Tamamlandi && !odev.SeriIslendi && !odev.Copte && simdi > odev.SonTeslim;
        }

        public static int TamamlaninceYeniSeri(int mevcutSeri, DateTime tamamlanma, DateTime sonTeslim)
        {
            if (tamamlanma <= sonTeslim)
            {
                return mevcutSeri + 1;
            }
            return 0;
        }

        // görev çubuğundaki kırmızı sayı: bugün teslim + gecikmiş olanlar
        public static int RozetSayisi(List<Odev> odevler, DateTime simdi)
        {
            int sayi = 0;
            foreach (Odev odev in odevler)
            {
                if (odev.Tamamlandi || odev.Copte)
                {
                    continue;
                }
                if (odev.SonTeslim.Date == simdi.Date || odev.SonTeslim < simdi)
                {
                    sayi++;
                }
            }
            return sayi;
        }

        public static string BalonMetni(List<Odev> odevler, DateTime simdi)
        {
            if (odevler.Count == 1)
            {
                Odev odev = odevler[0];
                string gun = odev.SonTeslim.ToString("dd.MM");
                if (odev.SonTeslim.Date == simdi.Date)
                {
                    gun = "Bugün";
                }
                else if (odev.SonTeslim.Date == simdi.Date.AddDays(1))
                {
                    gun = "Yarın";
                }
                return "🔔 " + gun + " teslim: " + odev.DersAdi + " – " + odev.Aciklama;
            }

            List<string> dersler = new List<string>();
            foreach (Odev odev in odevler)
            {
                dersler.Add(odev.DersAdi);
            }
            return "🔔 Yaklaşan " + odevler.Count + " ödev: " + string.Join(", ", dersler);
        }

        // ödev ekle formundaki hata mesajı, sorun yoksa null
        public static string GirdiHatasi(int? dersId, string aciklama)
        {
            if (dersId == null)
            {
                return "Önce bir ders seç (yoksa Karne'den ekle).";
            }
            if (string.IsNullOrWhiteSpace(aciklama))
            {
                return "Ödevin ne olduğunu yaz.";
            }
            return null;
        }
    }
}
