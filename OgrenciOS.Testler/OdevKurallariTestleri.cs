using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace OgrenciOS.Testler
{
    [TestClass]
    public class OdevKurallariTestleri
    {
        private readonly DateTime simdi = new DateTime(2026, 12, 2, 12, 0, 0);

        private readonly TimeSpan aksam = new TimeSpan(20, 0, 0);

        private Odev OdevYap(DateTime sonTeslim)
        {
            Odev o = new Odev();
            o.DersAdi = "Matematik";
            o.Aciklama = "Türev kâğıdı";
            o.SonTeslim = sonTeslim;
            o.HatirlatmaTipi = HatirlatmaTipi.OncekiAksam;
            o.HatirlatmaSaati = aksam;
            o.HatirlatmaAraligiSaat = 2;
            o.SonHatirlatma = new DateTime(2026, 12, 1, 9, 0, 0);
            return o;
        }


        [TestMethod]
        public void Aciliyet_Esikler()
        {
            Assert.AreEqual(Aciliyet.Yesil, OdevKurallari.AciliyetBul(OdevYap(simdi.AddDays(4)), simdi));
            Assert.AreEqual(Aciliyet.Turuncu, OdevKurallari.AciliyetBul(OdevYap(simdi.AddDays(2)), simdi));
            Assert.AreEqual(Aciliyet.Turuncu, OdevKurallari.AciliyetBul(OdevYap(simdi.AddHours(72)), simdi));
            Assert.AreEqual(Aciliyet.Kirmizi, OdevKurallari.AciliyetBul(OdevYap(simdi.AddHours(23)), simdi));
            Assert.AreEqual(Aciliyet.Gecikmis, OdevKurallari.AciliyetBul(OdevYap(simdi.AddHours(-1)), simdi));
            Odev tamam = OdevYap(simdi.AddHours(-1));
            tamam.Tamamlandi = true;
            Assert.AreEqual(Aciliyet.Tamamlandi, OdevKurallari.AciliyetBul(tamam, simdi));
        }

        [TestMethod]
        public void KalanSure_Yazilari()
        {
            Assert.AreEqual("2 gün 4 saat", OdevKurallari.KalanSureYazisi(simdi.AddDays(2).AddHours(4), simdi));
            Assert.AreEqual("3 saat 10 dk", OdevKurallari.KalanSureYazisi(simdi.AddHours(3).AddMinutes(10), simdi));
            Assert.AreEqual("45 dk", OdevKurallari.KalanSureYazisi(simdi.AddMinutes(45), simdi));
            Assert.AreEqual("1 gün gecikti", OdevKurallari.KalanSureYazisi(simdi.AddHours(-26), simdi));
            Assert.AreEqual("5 saat gecikti", OdevKurallari.KalanSureYazisi(simdi.AddHours(-5), simdi));
        }

        [TestMethod]
        public void SessizSaat()
        {
            Assert.IsTrue(OdevKurallari.SessizSaatMi(new DateTime(2026, 12, 2, 23, 0, 0)));
            Assert.IsTrue(OdevKurallari.SessizSaatMi(new DateTime(2026, 12, 2, 7, 59, 0)));
            Assert.IsFalse(OdevKurallari.SessizSaatMi(new DateTime(2026, 12, 2, 8, 0, 0)));
            Assert.IsFalse(OdevKurallari.SessizSaatMi(new DateTime(2026, 12, 2, 22, 59, 0)));
        }


        private Odev YarinSabahOdevi()
        {
            return OdevYap(new DateTime(2026, 12, 3, 9, 0, 0));
        }

        [TestMethod]
        public void OncekiAksam_HedefeGelmeden_False()
        {
            Assert.IsFalse(OdevKurallari.HatirlatmaZamaniMi(YarinSabahOdevi(), new DateTime(2026, 12, 2, 19, 59, 0), aksam));
        }

        [TestMethod]
        public void OncekiAksam_HedefGecti_True()
        {
            Assert.IsTrue(OdevKurallari.HatirlatmaZamaniMi(YarinSabahOdevi(), new DateTime(2026, 12, 2, 20, 0, 0), aksam));
        }

        [TestMethod]
        public void OncekiAksam_ZatenHatirlatildi_False()
        {
            Odev o = YarinSabahOdevi();
            o.SonHatirlatma = new DateTime(2026, 12, 2, 20, 1, 0);
            Assert.IsFalse(OdevKurallari.HatirlatmaZamaniMi(o, new DateTime(2026, 12, 2, 21, 0, 0), aksam));
        }

        [TestMethod]
        public void OncekiAksam_PcKapaliydiSabahAcildi_True()
        {
            Assert.IsTrue(OdevKurallari.HatirlatmaZamaniMi(YarinSabahOdevi(), new DateTime(2026, 12, 3, 8, 5, 0), aksam));
        }

        [TestMethod]
        public void OncekiAksam_SessizSaatte_False()
        {
            Assert.IsFalse(OdevKurallari.HatirlatmaZamaniMi(YarinSabahOdevi(), new DateTime(2026, 12, 2, 23, 30, 0), aksam));
        }

        [TestMethod]
        public void OncekiAksam_OdevHedeftenSonraEklendi_False()
        {
            Odev o = YarinSabahOdevi();
            o.SonHatirlatma = new DateTime(2026, 12, 2, 21, 0, 0);
            Assert.IsFalse(OdevKurallari.HatirlatmaZamaniMi(o, new DateTime(2026, 12, 2, 21, 30, 0), aksam));
        }


        [TestMethod]
        public void HerGun_BugununSaatiGecti_True()
        {
            Odev o = OdevYap(simdi.AddDays(5));
            o.HatirlatmaTipi = HatirlatmaTipi.HerGun;
            o.HatirlatmaSaati = new TimeSpan(10, 0, 0);
            Assert.IsTrue(OdevKurallari.HatirlatmaZamaniMi(o, simdi, aksam));
        }

        [TestMethod]
        public void HerGun_BugunZatenHatirlatildi_False()
        {
            Odev o = OdevYap(simdi.AddDays(5));
            o.HatirlatmaTipi = HatirlatmaTipi.HerGun;
            o.HatirlatmaSaati = new TimeSpan(10, 0, 0);
            o.SonHatirlatma = new DateTime(2026, 12, 2, 10, 1, 0);
            Assert.IsFalse(OdevKurallari.HatirlatmaZamaniMi(o, simdi, aksam));
        }

        [TestMethod]
        public void HerNSaat_AralikDoldu_True()
        {
            Odev o = OdevYap(simdi.AddDays(5));
            o.HatirlatmaTipi = HatirlatmaTipi.HerNSaat;
            o.SonHatirlatma = simdi.AddHours(-2);
            Assert.IsTrue(OdevKurallari.HatirlatmaZamaniMi(o, simdi, aksam));
        }

        [TestMethod]
        public void HerNSaat_AralikDolmadi_False()
        {
            Odev o = OdevYap(simdi.AddDays(5));
            o.HatirlatmaTipi = HatirlatmaTipi.HerNSaat;
            o.SonHatirlatma = simdi.AddMinutes(-119);
            Assert.IsFalse(OdevKurallari.HatirlatmaZamaniMi(o, simdi, aksam));
        }

        [TestMethod]
        public void TeslimGecti_False()
        {
            Odev o = OdevYap(simdi.AddHours(-1));
            o.HatirlatmaTipi = HatirlatmaTipi.HerNSaat;
            Assert.IsFalse(OdevKurallari.HatirlatmaZamaniMi(o, simdi, aksam));
        }

        [TestMethod]
        public void Tamamlandi_False()
        {
            Odev o = OdevYap(simdi.AddDays(1));
            o.HatirlatmaTipi = HatirlatmaTipi.HerNSaat;
            o.Tamamlandi = true;
            Assert.IsFalse(OdevKurallari.HatirlatmaZamaniMi(o, simdi, aksam));
        }

        [TestMethod]
        public void TipYok_False()
        {
            Odev o = OdevYap(simdi.AddDays(1));
            o.HatirlatmaTipi = HatirlatmaTipi.Yok;
            Assert.IsFalse(OdevKurallari.HatirlatmaZamaniMi(o, simdi, aksam));
        }


        [TestMethod]
        public void CopeGitmeli()
        {
            Assert.IsTrue(OdevKurallari.CopeGitmeliMi(OdevYap(simdi.AddDays(-3)), simdi));
            Assert.IsFalse(OdevKurallari.CopeGitmeliMi(OdevYap(simdi.AddDays(-3).AddHours(1)), simdi));
            Odev copte = OdevYap(simdi.AddDays(-5));
            copte.Copte = true;
            Assert.IsFalse(OdevKurallari.CopeGitmeliMi(copte, simdi));
        }

        [TestMethod]
        public void CopeGitmeli_GeriAlindiktan3GunGecmeden_False()
        {
            Odev o = OdevYap(simdi.AddDays(-10));
            o.GeriAlinmaZamani = simdi.AddDays(-1);
            Assert.IsFalse(OdevKurallari.CopeGitmeliMi(o, simdi));
            o.GeriAlinmaZamani = simdi.AddDays(-3);
            Assert.IsTrue(OdevKurallari.CopeGitmeliMi(o, simdi));
        }

        [TestMethod]
        public void SeriyiBozar()
        {
            Odev o = OdevYap(simdi.AddHours(-1));
            Assert.IsTrue(OdevKurallari.SeriyiBozarMi(o, simdi));
            o.SeriIslendi = true;
            Assert.IsFalse(OdevKurallari.SeriyiBozarMi(o, simdi));
        }

        [TestMethod]
        public void TamamlaninceYeniSeri()
        {
            DateTime teslim = simdi.AddHours(5);
            Assert.AreEqual(5, OdevKurallari.TamamlaninceYeniSeri(4, simdi, teslim));
            Assert.AreEqual(0, OdevKurallari.TamamlaninceYeniSeri(4, teslim.AddMinutes(1), teslim));
        }

        [TestMethod]
        public void RozetSayisi()
        {
            Odev bugun = OdevYap(simdi.AddHours(3));
            Odev gecikmis = OdevYap(simdi.AddDays(-1));
            Odev yarin = OdevYap(simdi.AddDays(1));
            Odev bugunTamam = OdevYap(simdi.AddHours(3));
            bugunTamam.Tamamlandi = true;
            Odev gecikmisCopte = OdevYap(simdi.AddDays(-1));
            gecikmisCopte.Copte = true;
            List<Odev> liste = new List<Odev> { bugun, gecikmis, yarin, bugunTamam, gecikmisCopte };
            Assert.AreEqual(2, OdevKurallari.RozetSayisi(liste, simdi));
        }


        [TestMethod]
        public void BalonMetni_TekOdev()
        {
            List<Odev> liste = new List<Odev> { OdevYap(simdi.AddDays(1)) };
            Assert.AreEqual("🔔 Yarın teslim: Matematik – Türev kâğıdı", OdevKurallari.BalonMetni(liste, simdi));
        }

        [TestMethod]
        public void BalonMetni_BugunVeIleriTarih()
        {
            Assert.AreEqual("🔔 Bugün teslim: Matematik – Türev kâğıdı",
                OdevKurallari.BalonMetni(new List<Odev> { OdevYap(simdi.AddHours(2)) }, simdi));
            Assert.AreEqual("🔔 07.12 teslim: Matematik – Türev kâğıdı",
                OdevKurallari.BalonMetni(new List<Odev> { OdevYap(simdi.AddDays(5)) }, simdi));
        }

        [TestMethod]
        public void BalonMetni_IkiOdev()
        {
            Odev fizik = OdevYap(simdi.AddDays(2));
            fizik.DersAdi = "Fizik";
            List<Odev> liste = new List<Odev> { OdevYap(simdi.AddDays(1)), fizik };
            Assert.AreEqual("🔔 Yaklaşan 2 ödev: Matematik, Fizik", OdevKurallari.BalonMetni(liste, simdi));
        }

        [TestMethod]
        public void GirdiHatasi()
        {
            Assert.AreEqual("Önce bir ders seç (yoksa Karne'den ekle).", OdevKurallari.GirdiHatasi(null, "x"));
            Assert.AreEqual("Ödevin ne olduğunu yaz.", OdevKurallari.GirdiHatasi(1, "  "));
            Assert.IsNull(OdevKurallari.GirdiHatasi(1, "x"));
        }
    }
}
