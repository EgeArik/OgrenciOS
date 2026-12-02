using System;
using System.Collections.Generic;
using System.Globalization;

namespace OgrenciOS
{
    // Sınıf geçme durumu
    public enum SinifDurumu { Gecti, Sorumlu, Kaldi }

    // Karne Hesaplayıcı'nın bütün formülleri (MEB lise not sistemi)
    public static class Hesaplama
    {
        // Ortalamaları Türkçe yazmak için (virgüllü)
        private static readonly CultureInfo Turkce = new CultureInfo("tr-TR");

        // Bir dönemde girilmiş notların ortalaması (boş notlar sayılmaz), hiç not yoksa null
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

        // Yıl sonu puanı: iki dönem ortalamasının ortalaması (tek dönem varsa o dönem)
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

        // Bir dönemin kredili (ağırlıklı) ortalaması. Notu olmayan dersler hesaba katılmaz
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

        // Yıl sonu kredili (ağırlıklı) ortalaması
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

        // Ortalamaya göre belge: 85 ve üstü Takdir, 70-84,99 Teşekkür (yuvarlama yok)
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

        // Dersten geçmek (yıl sonu 50) için boş notlardan ortalama kaç gerekir, boş not yoksa null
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
            // 8 notun ortalaması 50 olmalı: 50 x 8 = 400
            return (50.0 * 8 - toplam) / bos;
        }

        // Seçilen dönemde Takdir/Teşekkür için kalan bütün notlardan ortalama kaç gerekir
        // Bütün dersler hesaba girer (notsuz ders = 4 boş not). Boş not yoksa null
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
            // Her ders 4 notun ortalaması, kredili ortalama >= hedef olmalı
            return (hedef * 4 * krediToplami - bilinenToplam) / bosAgirligi;
        }

        // Bir sayıyı 1 haneye yukarı yuvarlar (41,61 -> 41,7)
        public static double YukariYuvarla(double x)
        {
            return Math.Ceiling(x * 10) / 10;
        }

        // Gereken nota göre ekranda gösterilecek mesaj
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

        // Yıl sonu 50'nin altında olan ders sayısı (notu olmayanlar sayılmaz)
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

        // 0 ders: geçti, 1-3 ders: sorumlu geçer, 4 ve üstü: sınıfta kalır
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

        // Ortalamayı ekrana yazar: "62,0", yoksa "–"
        public static string Yaz(double? sayi)
        {
            if (sayi == null)
            {
                return "–";
            }
            return sayi.Value.ToString("0.0", Turkce);
        }

        // Kutuya yazılan not 0-100 arası tam sayı mı?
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
