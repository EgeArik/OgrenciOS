using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Drawing;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace OgrenciOS.Testler
{
    [TestClass]
    public class VeritabaniTestleri
    {
        // her test boş bir veritabanıyla başlasın
        [TestInitialize]
        public void Baslat()
        {
            string yol = Path.GetTempFileName();
            File.Delete(yol);
            Veritabani.DosyaYolu = yol;
            Veritabani.Hazirla();
        }

        [TestCleanup]
        public void Bitir()
        {
            SQLiteConnection.ClearAllPools();
            File.Delete(Veritabani.DosyaYolu);
        }

        [TestMethod]
        public void Hazirla_IkiKezCagrilinca_HataVermez()
        {
            Veritabani.Hazirla();
            Veritabani.Hazirla();
        }

        [TestMethod]
        public void AyarGetir_YoksaVarsayilanDoner()
        {
            Assert.AreEqual("20:00", Veritabani.AyarGetir("AksamSaati", "20:00"));
        }

        [TestMethod]
        public void AyarKaydet_SonraGetir_AyniDeger()
        {
            Veritabani.AyarKaydet("Ad", "Ege");
            Veritabani.AyarKaydet("Ad", "Ege2");
            Assert.AreEqual("Ege2", Veritabani.AyarGetir("Ad", ""));
        }

        [TestMethod]
        public void ResimKaydet_SonraGetir_AyniByte()
        {
            byte[] veri = new byte[] { 1, 2, 3 };
            Veritabani.ResimKaydet("DersProgrami", veri);
            CollectionAssert.AreEqual(veri, Veritabani.ResimGetir("DersProgrami"));
        }

        [TestMethod]
        public void ResimSil_SonraGetir_Null()
        {
            Veritabani.ResimKaydet("X", new byte[] { 1 });
            Veritabani.ResimSil("X");
            Assert.IsNull(Veritabani.ResimGetir("X"));
        }

        [TestMethod]
        public void ResimToByte_ByteToResim_BoyutKorunur()
        {
            Bitmap resim = new Bitmap(30, 20);
            Image geriGelen = Veritabani.ByteToResim(Veritabani.ResimToByte(resim));
            Assert.AreEqual(30, geriGelen.Width);
            Assert.AreEqual(20, geriGelen.Height);
        }


        [TestMethod]
        public void DersEkle_SonraGetir_ListedeVar()
        {
            int id = Veritabani.DersEkle("Matematik", 6);
            List<Ders> dersler = Veritabani.DersleriGetir();
            Assert.AreEqual(1, dersler.Count);
            Assert.AreEqual(id, dersler[0].Id);
            Assert.AreEqual("Matematik", dersler[0].Ad);
            Assert.AreEqual(6, dersler[0].Kredi);
        }

        [TestMethod]
        public void DersEkle_AyniAdTurkceBuyukKucuk_Reddedilir()
        {
            Assert.IsTrue(Veritabani.DersEkle("İngilizce", 4) > 0);
            Assert.AreEqual(-1, Veritabani.DersEkle("ingilizce", 4));
            Assert.AreEqual(1, Veritabani.DersleriGetir().Count);
        }

        [TestMethod]
        public void DersGuncelle_BaskaDersinAdi_False()
        {
            Veritabani.DersEkle("Matematik", 6);
            int fizik = Veritabani.DersEkle("Fizik", 4);
            Assert.IsFalse(Veritabani.DersGuncelle(fizik, "matematik", 4));
            Assert.IsTrue(Veritabani.DersGuncelle(fizik, "Fizik", 5));
            Assert.AreEqual(5, Veritabani.DersleriGetir().Find(d => d.Id == fizik).Kredi);
        }

        [TestMethod]
        public void NotKaydet_SonraKarneGetir_DogruHucrede()
        {
            int id = Veritabani.DersEkle("Matematik", 6);
            Veritabani.NotKaydet(id, 2, "P1", 77);
            List<DersNotlari> karne = Veritabani.KarneGetir();
            Assert.AreEqual(77, karne[0].Donem2[2]);
            Assert.IsNull(karne[0].Donem1[0]);
            Assert.AreEqual(6, karne[0].Kredi);
        }

        [TestMethod]
        public void NotKaydet_IkiKez_SonDegerKalir()
        {
            int id = Veritabani.DersEkle("Matematik", 6);
            Veritabani.NotKaydet(id, 1, "Y1", 40);
            Veritabani.NotKaydet(id, 1, "Y1", 85);
            Assert.AreEqual(85, Veritabani.KarneGetir()[0].Donem1[0]);
        }

        [TestMethod]
        public void NotKaydet_Null_NotuSiler()
        {
            int id = Veritabani.DersEkle("Matematik", 6);
            Veritabani.NotKaydet(id, 1, "Y2", 40);
            Veritabani.NotKaydet(id, 1, "Y2", null);
            Assert.IsNull(Veritabani.KarneGetir()[0].Donem1[1]);
        }

        [TestMethod]
        public void DersSil_NotlariDaSilinir_OdevleriCopeGider()
        {
            int id = Veritabani.DersEkle("Matematik", 6);
            Veritabani.NotKaydet(id, 1, "Y1", 40);
            using (SQLiteConnection b = Veritabani.BaglantiAc())
            using (SQLiteCommand k = new SQLiteCommand("INSERT INTO Odevler (DersId, Aciklama, Copte) VALUES (" + id + ", 'x', 0)", b))
            {
                k.ExecuteNonQuery();
            }

            Veritabani.DersSil(id);

            Assert.AreEqual(0, Veritabani.DersleriGetir().Count);
            Assert.AreEqual(0, Veritabani.KarneGetir().Count);
            using (SQLiteConnection b = Veritabani.BaglantiAc())
            {
                using (SQLiteCommand k = new SQLiteCommand("SELECT COUNT(*) FROM Notlar", b))
                {
                    Assert.AreEqual(0L, k.ExecuteScalar());
                }
                using (SQLiteCommand k = new SQLiteCommand("SELECT Copte FROM Odevler", b))
                {
                    Assert.AreEqual(1L, k.ExecuteScalar());
                }
            }
        }

        private Odev OrnekOdev(int dersId)
        {
            Odev o = new Odev();
            o.DersId = dersId;
            o.Aciklama = "Türev kâğıdı";
            o.SonTeslim = new DateTime(2026, 12, 5, 9, 30, 0);
            o.Zorluk = 2;
            o.HatirlatmaTipi = HatirlatmaTipi.HerNSaat;
            o.HatirlatmaSaati = new TimeSpan(21, 15, 0);
            o.HatirlatmaAraligiSaat = 3;
            return o;
        }

        [TestMethod]
        public void OdevEkle_SonraGetir_AlanlarAyni()
        {
            int ders = Veritabani.DersEkle("Matematik", 6);
            int id = Veritabani.OdevEkle(OrnekOdev(ders));
            Odev o = Veritabani.OdevleriGetir(false)[0];
            Assert.AreEqual(id, o.Id);
            Assert.AreEqual("Matematik", o.DersAdi);
            Assert.AreEqual("Türev kâğıdı", o.Aciklama);
            Assert.AreEqual(new DateTime(2026, 12, 5, 9, 30, 0), o.SonTeslim);
            Assert.AreEqual(2, o.Zorluk);
            Assert.AreEqual(HatirlatmaTipi.HerNSaat, o.HatirlatmaTipi);
            Assert.AreEqual(new TimeSpan(21, 15, 0), o.HatirlatmaSaati);
            Assert.AreEqual(3, o.HatirlatmaAraligiSaat);
            Assert.IsFalse(o.Tamamlandi);
            Assert.IsFalse(o.Copte);
        }

        [TestMethod]
        public void OdevEkle_SonHatirlatmaSimdiyeAyarlanir()
        {
            int ders = Veritabani.DersEkle("Matematik", 6);
            DateTime once = DateTime.Now.AddSeconds(-2);
            Veritabani.OdevEkle(OrnekOdev(ders));
            Odev o = Veritabani.OdevleriGetir(false)[0];
            Assert.IsNotNull(o.SonHatirlatma);
            Assert.IsTrue(o.SonHatirlatma.Value >= once);
        }

        [TestMethod]
        public void OdevGuncelle_AlanlarDegisir()
        {
            int ders = Veritabani.DersEkle("Matematik", 6);
            Veritabani.OdevEkle(OrnekOdev(ders));
            Odev o = Veritabani.OdevleriGetir(false)[0];
            o.Aciklama = "İntegral";
            o.HatirlatmaTipi = HatirlatmaTipi.Yok;
            Veritabani.OdevGuncelle(o);
            Odev yeni = Veritabani.OdevleriGetir(false)[0];
            Assert.AreEqual("İntegral", yeni.Aciklama);
            Assert.AreEqual(HatirlatmaTipi.Yok, yeni.HatirlatmaTipi);
        }

        [TestMethod]
        public void OdevCopeGonder_NormalListedeYok_CopListesindeVar()
        {
            int ders = Veritabani.DersEkle("Matematik", 6);
            int id = Veritabani.OdevEkle(OrnekOdev(ders));
            Veritabani.OdevCopeGonder(id);
            Assert.AreEqual(0, Veritabani.OdevleriGetir(false).Count);
            Assert.AreEqual(1, Veritabani.OdevleriGetir(true).Count);
            Assert.IsNotNull(Veritabani.OdevleriGetir(true)[0].CopeGidisZamani);
            Assert.AreEqual(1, Veritabani.CoptekiSayi());
        }

        [TestMethod]
        public void OdevGeriAl_DersVar_TrueVeListeyeDoner()
        {
            int ders = Veritabani.DersEkle("Matematik", 6);
            int id = Veritabani.OdevEkle(OrnekOdev(ders));
            Veritabani.OdevCopeGonder(id);
            Assert.IsTrue(Veritabani.OdevGeriAl(id));
            Odev o = Veritabani.OdevleriGetir(false)[0];
            Assert.IsFalse(o.Copte);
            Assert.IsNotNull(o.GeriAlinmaZamani);
        }

        [TestMethod]
        public void OdevGeriAl_DersiSilinmis_FalseDoner()
        {
            int ders = Veritabani.DersEkle("Matematik", 6);
            int id = Veritabani.OdevEkle(OrnekOdev(ders));
            Veritabani.DersSil(ders);
            Assert.IsFalse(Veritabani.OdevGeriAl(id));
            Assert.AreEqual(1, Veritabani.OdevleriGetir(true).Count);
            Assert.AreEqual("(silinmiş ders)", Veritabani.OdevleriGetir(true)[0].DersAdi);
        }

        [TestMethod]
        public void CopuBosalt_CoptekilerSilinir_DigerleriKalir()
        {
            int ders = Veritabani.DersEkle("Matematik", 6);
            int a = Veritabani.OdevEkle(OrnekOdev(ders));
            Veritabani.OdevEkle(OrnekOdev(ders));
            Veritabani.OdevCopeGonder(a);
            Veritabani.CopuBosalt();
            Assert.AreEqual(0, Veritabani.OdevleriGetir(true).Count);
            Assert.AreEqual(1, Veritabani.OdevleriGetir(false).Count);
        }

        [TestMethod]
        public void OdevKaliciSil_Silinir()
        {
            int ders = Veritabani.DersEkle("Matematik", 6);
            int id = Veritabani.OdevEkle(OrnekOdev(ders));
            Veritabani.OdevKaliciSil(id);
            Assert.AreEqual(0, Veritabani.OdevleriGetir(false).Count);
        }

        [TestMethod]
        public void OdevTamamla_TamamlandiVeZamanKaydedilir()
        {
            int ders = Veritabani.DersEkle("Matematik", 6);
            int id = Veritabani.OdevEkle(OrnekOdev(ders));
            DateTime zaman = new DateTime(2026, 12, 4, 18, 0, 0);
            Veritabani.OdevTamamla(id, zaman);
            Veritabani.SeriIslendiIsaretle(id);
            Veritabani.SonHatirlatmaKaydet(id, zaman);
            Odev o = Veritabani.OdevleriGetir(false)[0];
            Assert.IsTrue(o.Tamamlandi);
            Assert.AreEqual(zaman, o.TamamlanmaZamani);
            Assert.IsTrue(o.SeriIslendi);
            Assert.AreEqual(zaman, o.SonHatirlatma);
        }

        [TestMethod]
        public void DefterNotu_EkleGuncelleSil()
        {
            int ders = Veritabani.DersEkle("Fizik", 4);
            DefterNotu n = new DefterNotu();
            n.DersId = ders;
            n.Baslik = "Newton";
            n.Metin = "F = m.a";
            n.Id = Veritabani.DefterNotuEkle(n);

            List<DefterNotu> notlar = Veritabani.DefterNotlariGetir(ders);
            Assert.AreEqual(1, notlar.Count);
            Assert.AreEqual("F = m.a", notlar[0].Metin);

            n.Baslik = "Newton yasaları";
            Veritabani.DefterNotuGuncelle(n);
            Assert.AreEqual("Newton yasaları", Veritabani.DefterNotlariGetir(ders)[0].Baslik);

            Veritabani.DefterNotuSil(n.Id);
            Assert.AreEqual(0, Veritabani.DefterNotlariGetir(ders).Count);
        }
    }
}
