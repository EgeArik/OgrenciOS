using System.Data.SQLite;
using System.Drawing;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace OgrenciOS.Testler
{
    [TestClass]
    public class VeritabaniTestleri
    {
        // Her testten önce boş, geçici bir veritabanı hazırlar
        [TestInitialize]
        public void Baslat()
        {
            string yol = Path.GetTempFileName();
            File.Delete(yol);
            Veritabani.DosyaYolu = yol;
            Veritabani.Hazirla();
        }

        // Her testten sonra geçici veritabanını siler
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
    }
}
