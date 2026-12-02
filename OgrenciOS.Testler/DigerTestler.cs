using System.Drawing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace OgrenciOS.Testler
{
    [TestClass]
    public class DigerTestler
    {
        [TestMethod]
        public void Bahaneler_EnAz20()
        {
            Assert.IsTrue(Bahaneler.Liste.Count >= 20);
        }

        [TestMethod]
        public void Bahaneler_DersAdiYerlestirilir()
        {
            for (int i = 0; i <= 50; i++)
            {
                string bahane = Bahaneler.Rastgele("Fizik", new System.Random(i));
                Assert.IsFalse(bahane.Contains("{ders}"), bahane);
                Assert.IsTrue(bahane.Length > 10);
            }
        }

        [TestMethod]
        public void Bahaneler_BazilariDersAdiIcerir()
        {
            int sayi = 0;
            foreach (string b in Bahaneler.Liste)
            {
                if (b.Contains("{ders}"))
                {
                    sayi++;
                }
            }
            Assert.IsTrue(sayi >= 5);
        }

        [TestMethod]
        public void Tema_SiyahBeyazKontrast21()
        {
            Assert.AreEqual(21.0, Tema.KontrastOrani(Color.Black, Color.White), 0.01);
        }

        [TestMethod]
        public void Tema_KontrastAA_IkiTemada()
        {
            bool eski = Tema.Koyu;
            try
            {
                foreach (bool koyu in new bool[] { false, true })
                {
                    Tema.Koyu = koyu;
                    string ad = koyu ? "koyu" : "açık";
                    Assert.IsTrue(Tema.KontrastOrani(Tema.Yazi, Tema.Arka) >= 4.5, ad + ": Yazi/Arka");
                    Assert.IsTrue(Tema.KontrastOrani(Tema.Yazi, Tema.PencereArka) >= 4.5, ad + ": Yazi/PencereArka");
                    Assert.IsTrue(Tema.KontrastOrani(Tema.Soluk, Tema.Arka) >= 4.5, ad + ": Soluk/Arka");
                    Assert.IsTrue(Tema.KontrastOrani(Tema.GorevCubuguYazi, Tema.GorevCubugu) >= 4.5, ad + ": GorevCubugu");
                    Assert.IsTrue(Tema.KontrastOrani(Tema.VurguYazi, Tema.Vurgu) >= 4.5, ad + ": Vurgu");
                    Assert.IsTrue(Tema.KontrastOrani(Tema.Tehlike, Tema.Arka) >= 4.5, ad + ": Tehlike/Arka");
                    Assert.IsTrue(Tema.KontrastOrani(Tema.Basari, Tema.Arka) >= 4.5, ad + ": Basari/Arka");
                }
            }
            finally
            {
                Tema.Koyu = eski;
            }
        }
    }
}
