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
    }
}
