using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace OgrenciOS.Testler
{
    [TestClass]
    public class KarneTestleri
    {
        // Örnek ders: Matematik, kredi 6, 1. dönem Y1=60, P1=90
        private DersNotlari Matematik()
        {
            DersNotlari d = new DersNotlari();
            d.Ad = "Matematik";
            d.Kredi = 6;
            d.Donem1 = new int?[] { 60, null, 90, null };
            return d;
        }

        // Örnek ders: Fizik, kredi 4, 1. dönem Y1=45, Y2=40
        private DersNotlari Fizik()
        {
            DersNotlari d = new DersNotlari();
            d.Ad = "Fizik";
            d.Kredi = 4;
            d.Donem1 = new int?[] { 45, 40, null, null };
            return d;
        }

        // Örnek ders: Kimya, kredi 2, hiç notu yok
        private DersNotlari Kimya()
        {
            DersNotlari d = new DersNotlari();
            d.Ad = "Kimya";
            d.Kredi = 2;
            return d;
        }

        [TestMethod]
        public void DonemOrtalamasi_BosDegerleriSaymaz()
        {
            Assert.AreEqual(75.0, Hesaplama.DonemOrtalamasi(new int?[] { 60, null, 90, null }).Value, 0.001);
        }

        [TestMethod]
        public void DonemOrtalamasi_HicNotYok_Null()
        {
            Assert.IsNull(Hesaplama.DonemOrtalamasi(new int?[] { null, null, null, null }));
        }

        [TestMethod]
        public void YilSonu_SadeceBirDonem_ODonemOrtalamasi()
        {
            Assert.AreEqual(75.0, Hesaplama.YilSonu(Matematik()).Value, 0.001);
        }

        [TestMethod]
        public void YilSonu_IkiDonem_Ortalamasi()
        {
            DersNotlari d = new DersNotlari();
            d.Kredi = 2;
            d.Donem1 = new int?[] { 70, null, null, null };
            d.Donem2 = new int?[] { 90, null, null, null };
            Assert.AreEqual(80.0, Hesaplama.YilSonu(d).Value, 0.001);
        }

        [TestMethod]
        public void KrediliDonemOrtalamasi_OrnekVeri()
        {
            List<DersNotlari> dersler = new List<DersNotlari> { Matematik(), Fizik() };
            Assert.AreEqual(62.0, Hesaplama.KrediliDonemOrtalamasi(dersler, 1).Value, 0.001);
        }

        [TestMethod]
        public void KrediliDonemOrtalamasi_NotsuzDersHaricTutulur()
        {
            List<DersNotlari> dersler = new List<DersNotlari> { Matematik(), Fizik(), Kimya() };
            Assert.AreEqual(62.0, Hesaplama.KrediliDonemOrtalamasi(dersler, 1).Value, 0.001);
        }

        [TestMethod]
        public void KrediliYilSonu_OrnekVeri()
        {
            List<DersNotlari> dersler = new List<DersNotlari> { Matematik(), Fizik() };
            Assert.AreEqual(62.0, Hesaplama.KrediliYilSonu(dersler).Value, 0.001);
        }

        [TestMethod]
        public void BelgeDurumu_Sinirlar()
        {
            Assert.AreEqual("Teşekkür", Hesaplama.BelgeDurumu(84.99));
            Assert.AreEqual("Takdir", Hesaplama.BelgeDurumu(85.0));
            Assert.AreEqual("Teşekkür", Hesaplama.BelgeDurumu(70.0));
            Assert.AreEqual("", Hesaplama.BelgeDurumu(69.99));
            Assert.AreEqual("", Hesaplama.BelgeDurumu(null));
        }

        [TestMethod]
        public void GecmekIcinGereken_Matematik()
        {
            Assert.AreEqual(41.666, Hesaplama.GecmekIcinGereken(Matematik()).Value, 0.01);
        }

        [TestMethod]
        public void GecmekIcinGereken_BosYok_Null()
        {
            DersNotlari d = new DersNotlari();
            d.Kredi = 2;
            d.Donem1 = new int?[] { 50, 50, 50, 50 };
            d.Donem2 = new int?[] { 50, 50, 50, 50 };
            Assert.IsNull(Hesaplama.GecmekIcinGereken(d));
        }

        [TestMethod]
        public void BelgeIcinGereken_Takdir_OrnekVeri()
        {
            List<DersNotlari> dersler = new List<DersNotlari> { Matematik(), Fizik() };
            Assert.AreEqual(108.0, Hesaplama.BelgeIcinGereken(dersler, 1, 85).Value, 0.001);
        }

        [TestMethod]
        public void BelgeIcinGereken_Tesekkur_OrnekVeri()
        {
            List<DersNotlari> dersler = new List<DersNotlari> { Matematik(), Fizik() };
            Assert.AreEqual(78.0, Hesaplama.BelgeIcinGereken(dersler, 1, 70).Value, 0.001);
        }

        [TestMethod]
        public void BelgeIcinGereken_NotsuzDersDahil()
        {
            List<DersNotlari> dersler = new List<DersNotlari> { Matematik(), Fizik(), Kimya() };
            Assert.AreEqual(75.71, Hesaplama.BelgeIcinGereken(dersler, 1, 70).Value, 0.01);
        }

        [TestMethod]
        public void BelgeIcinGereken_DersYok_Null()
        {
            Assert.IsNull(Hesaplama.BelgeIcinGereken(new List<DersNotlari>(), 1, 85));
        }

        [TestMethod]
        public void GerekenMesaji_Garanti()
        {
            Assert.AreEqual("✅ Garanti! Sıfır alsan bile tutuyor.", Hesaplama.GerekenMesaji(-5));
        }

        [TestMethod]
        public void GerekenMesaji_Normal()
        {
            Assert.AreEqual("🎯 Kalan notlardan ortalama 41,7 lazım.", Hesaplama.GerekenMesaji(41.666));
        }

        [TestMethod]
        public void GerekenMesaji_Imkansiz()
        {
            Assert.AreEqual("💀 İmkânsız.", Hesaplama.GerekenMesaji(108));
        }

        [TestMethod]
        public void GerekenMesaji_Null_Bos()
        {
            Assert.AreEqual("", Hesaplama.GerekenMesaji(null));
        }

        [TestMethod]
        public void RiskliDersSayisi_OrnekVeri()
        {
            List<DersNotlari> dersler = new List<DersNotlari> { Matematik(), Fizik(), Kimya() };
            Assert.AreEqual(1, Hesaplama.RiskliDersSayisi(dersler));
        }

        [TestMethod]
        public void SinifDurumu_Sinirlar()
        {
            Assert.AreEqual(SinifDurumu.Gecti, Hesaplama.SinifDurumunuBul(0));
            Assert.AreEqual(SinifDurumu.Sorumlu, Hesaplama.SinifDurumunuBul(1));
            Assert.AreEqual(SinifDurumu.Sorumlu, Hesaplama.SinifDurumunuBul(3));
            Assert.AreEqual(SinifDurumu.Kaldi, Hesaplama.SinifDurumunuBul(4));
        }

        [TestMethod]
        public void Yaz_Null_Tire()
        {
            Assert.AreEqual("–", Hesaplama.Yaz(null));
        }

        [TestMethod]
        public void Yaz_VirgulTekHane()
        {
            Assert.AreEqual("62,0", Hesaplama.Yaz(62));
            Assert.AreEqual("42,5", Hesaplama.Yaz(42.5));
        }

        [TestMethod]
        public void NotGecerliMi_Gecerli()
        {
            int puan;
            Assert.IsTrue(Hesaplama.NotGecerliMi("0", out puan));
            Assert.AreEqual(0, puan);
            Assert.IsTrue(Hesaplama.NotGecerliMi("100", out puan));
            Assert.AreEqual(100, puan);
            Assert.IsTrue(Hesaplama.NotGecerliMi(" 85 ", out puan));
            Assert.AreEqual(85, puan);
        }

        [TestMethod]
        public void NotGecerliMi_Gecersiz()
        {
            int puan;
            Assert.IsFalse(Hesaplama.NotGecerliMi("abc", out puan));
            Assert.IsFalse(Hesaplama.NotGecerliMi("105", out puan));
            Assert.IsFalse(Hesaplama.NotGecerliMi("-3", out puan));
            Assert.IsFalse(Hesaplama.NotGecerliMi("", out puan));
            Assert.IsFalse(Hesaplama.NotGecerliMi("85,5", out puan));
        }
    }
}
