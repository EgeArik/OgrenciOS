using System;
using System.Collections.Generic;
using System.Globalization;

namespace OgrenciOS
{
    public enum SinifDurumu { Gecti, Sorumlu, Kaldi }

    // karne hesapları (MEB lise sistemi)
    public static class Hesaplama
    {
        // 62,5 gibi virgüllü yazsın diye
        private static readonly CultureInfo Turkce = new CultureInfo("tr-TR");

        // boş notlar 0 sayılmıyor, hiç not yoksa null
        public static double? DonemOrtalamasi(int?[] notlar)
        {
            int toplam = 0;
            int adet = 0;
            foreach (int? not in notlar)
            {
                if (not != null)
                {
                    toplam += not.Value;
                    adet++;
                }
            }
            if (adet == 0)
            {
                return null;
            }
            return (double)toplam / adet;
        }

        // iki dönemin ortalaması, tek dönem girildiyse o dönem
        public static double? YilSonu(DersNotlari ders)
        {
            double? d1 = DonemOrtalamasi(ders.Donem1);
            double? d2 = DonemOrtalamasi(ders.Donem2);
            if (d1 == null && d2 == null)
            {
                return null;
            }
            if (d1 == null)
            {
                return d2;
            }
            if (d2 == null)
            {
                return d1;
            }
            return (d1.Value + d2.Value) / 2;
        }

        // kredili ortalama, notu olmayan dersler hesaba girmez
        public static double? KrediliDonemOrtalamasi(List<DersNotlari> dersler, int donem)
        {
            double toplam = 0;
            int krediToplami = 0;
            foreach (DersNotlari ders in dersler)
            {
                double? ortalama = DonemOrtalamasi(ders.DonemNotlari(donem));
                if (ortalama != null)
                {
                    toplam += ortalama.Value * ders.Kredi;
                    krediToplami += ders.Kredi;
                }
            }
            if (krediToplami == 0)
            {
                return null;
            }
            return toplam / krediToplami;
        }

        public static double? KrediliYilSonu(List<DersNotlari> dersler)
        {
            double toplam = 0;
            int krediToplami = 0;
            foreach (DersNotlari ders in dersler)
            {
                double? yilSonu = YilSonu(ders);
                if (yilSonu != null)
                {
                    toplam += yilSonu.Value * ders.Kredi;
                    krediToplami += ders.Kredi;
                }
            }
            if (krediToplami == 0)
            {
                return null;
            }
            return toplam / krediToplami;
        }

        // 85 ve üstü takdir, 70-84.99 teşekkür. yuvarlama yok
        public static string BelgeDurumu(double? ortalama)
        {
            if (ortalama == null)
            {
                return "";
            }
            if (ortalama.Value >= 85)
            {
                return "Takdir";
            }
            if (ortalama.Value >= 70)
            {
                return "Teşekkür";
            }
            return "";
        }

        // yıl sonu 50 olması için boş notlardan ortalama kaç lazım
        public static double? GecmekIcinGereken(DersNotlari ders)
        {
            int toplam = 0;
            int bos = 0;
            for (int donem = 1; donem <= 2; donem++)
            {
                foreach (int? not in ders.DonemNotlari(donem))
                {
                    if (not == null)
                    {
                        bos++;
                    }
                    else
                    {
                        toplam += not.Value;
                    }
                }
            }
            if (bos == 0)
            {
                return null;
            }
            // 8 notun ortalaması 50 olmalı -> toplam 400
            return (50.0 * 8 - toplam) / bos;
        }

        // takdir/teşekkür için o dönem kalan notlardan ortalama kaç lazım
        // notu hiç girilmemiş ders de sayılıyor (4 boş not gibi)
        public static double? BelgeIcinGereken(List<DersNotlari> dersler, int donem, double hedef)
        {
            int krediToplami = 0;
            double bilinenToplam = 0;
            double bosAgirligi = 0;
            foreach (DersNotlari ders in dersler)
            {
                krediToplami += ders.Kredi;
                foreach (int? not in ders.DonemNotlari(donem))
                {
                    if (not == null)
                    {
                        bosAgirligi += ders.Kredi;
                    }
                    else
                    {
                        bilinenToplam += ders.Kredi * not.Value;
                    }
                }
            }
            if (bosAgirligi == 0)
            {
                return null;
            }
            return (hedef * 4 * krediToplami - bilinenToplam) / bosAgirligi;
        }

        // 41,61 -> 41,7
        public static double YukariYuvarla(double x)
        {
            return Math.Ceiling(x * 10) / 10;
        }

        public static string GerekenMesaji(double? gereken)
        {
            if (gereken == null)
            {
                return "";
            }
            if (gereken.Value <= 0)
            {
                return "✅ Garanti! Sıfır alsan bile tutuyor.";
            }
            if (gereken.Value <= 100)
            {
                return "🎯 Kalan notlardan ortalama " + YukariYuvarla(gereken.Value).ToString("0.0", Turkce) + " lazım.";
            }
            return "💀 İmkânsız.";
        }

        // yıl sonu 50 altı olan dersler
        public static int RiskliDersSayisi(List<DersNotlari> dersler)
        {
            int sayi = 0;
            foreach (DersNotlari ders in dersler)
            {
                double? yilSonu = YilSonu(ders);
                if (yilSonu != null && yilSonu.Value < 50)
                {
                    sayi++;
                }
            }
            return sayi;
        }

        // 0 ders geçti, 1-3 sorumlu, 4+ kaldı
        public static SinifDurumu SinifDurumunuBul(int riskliSayi)
        {
            if (riskliSayi == 0)
            {
                return SinifDurumu.Gecti;
            }
            if (riskliSayi <= 3)
            {
                return SinifDurumu.Sorumlu;
            }
            return SinifDurumu.Kaldi;
        }

        public static string Yaz(double? sayi)
        {
            if (sayi == null)
            {
                return "–";
            }
            return sayi.Value.ToString("0.0", Turkce);
        }

        public static bool NotGecerliMi(string metin, out int puan)
        {
            if (!int.TryParse(metin.Trim(), out puan))
            {
                return false;
            }
            return puan >= 0 && puan <= 100;
        }
    }
}
