using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;

namespace OgrenciOS
{
    // veritabanı işlemleri
    public static class Veritabani
    {
        // %AppData%\OgrenciOS\ogrencios.db
        public static string DosyaYolu = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "OgrenciOS", "ogrencios.db");

        public const string TarihBicimi = "yyyy-MM-dd HH:mm:ss";

        // İ/i karşılaştırması düzgün olsun diye
        private static readonly CultureInfo Turkce = new CultureInfo("tr-TR");

        // tablolar yoksa oluşturur
        public static void Hazirla()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(DosyaYolu));

            string[] tablolar =
            {
                "CREATE TABLE IF NOT EXISTS Dersler (Id INTEGER PRIMARY KEY AUTOINCREMENT, Ad TEXT NOT NULL, Kredi INTEGER NOT NULL)",
                "CREATE TABLE IF NOT EXISTS Notlar (Id INTEGER PRIMARY KEY AUTOINCREMENT, DersId INTEGER, Donem INTEGER, Tur TEXT, Puan INTEGER, UNIQUE(DersId, Donem, Tur))",
                "CREATE TABLE IF NOT EXISTS Odevler (Id INTEGER PRIMARY KEY AUTOINCREMENT, DersId INTEGER, Aciklama TEXT, SonTeslim TEXT, Zorluk INTEGER, " +
                    "HatirlatmaTipi INTEGER, HatirlatmaSaati TEXT, HatirlatmaAraligiSaat INTEGER, SonHatirlatma TEXT, Tamamlandi INTEGER, " +
                    "TamamlanmaZamani TEXT, SeriIslendi INTEGER, Copte INTEGER, CopeGidisZamani TEXT, GeriAlinmaZamani TEXT)",
                "CREATE TABLE IF NOT EXISTS DefterNotlari (Id INTEGER PRIMARY KEY AUTOINCREMENT, DersId INTEGER, Baslik TEXT, Metin TEXT, Tarih TEXT)",
                "CREATE TABLE IF NOT EXISTS Ayarlar (Anahtar TEXT PRIMARY KEY, Deger TEXT)",
                "CREATE TABLE IF NOT EXISTS Resimler (Anahtar TEXT PRIMARY KEY, Veri BLOB)"
            };

            using (SQLiteConnection baglanti = BaglantiAc())
            {
                foreach (string sql in tablolar)
                {
                    using (SQLiteCommand komut = new SQLiteCommand(sql, baglanti))
                    {
                        komut.ExecuteNonQuery();
                    }
                }
            }
        }

        public static SQLiteConnection BaglantiAc()
        {
            SQLiteConnection baglanti = new SQLiteConnection("Data Source=" + DosyaYolu);
            baglanti.Open();
            return baglanti;
        }

        public static string AyarGetir(string anahtar, string varsayilan)
        {
            using (SQLiteConnection baglanti = BaglantiAc())
            using (SQLiteCommand komut = new SQLiteCommand("SELECT Deger FROM Ayarlar WHERE Anahtar = @anahtar", baglanti))
            {
                komut.Parameters.AddWithValue("@anahtar", anahtar);
                object sonuc = komut.ExecuteScalar();
                if (sonuc == null || sonuc == DBNull.Value)
                {
                    return varsayilan;
                }
                return sonuc.ToString();
            }
        }

        public static void AyarKaydet(string anahtar, string deger)
        {
            using (SQLiteConnection baglanti = BaglantiAc())
            using (SQLiteCommand komut = new SQLiteCommand("INSERT OR REPLACE INTO Ayarlar (Anahtar, Deger) VALUES (@anahtar, @deger)", baglanti))
            {
                komut.Parameters.AddWithValue("@anahtar", anahtar);
                komut.Parameters.AddWithValue("@deger", deger);
                komut.ExecuteNonQuery();
            }
        }

        // resim yoksa null
        public static byte[] ResimGetir(string anahtar)
        {
            using (SQLiteConnection baglanti = BaglantiAc())
            using (SQLiteCommand komut = new SQLiteCommand("SELECT Veri FROM Resimler WHERE Anahtar = @anahtar", baglanti))
            {
                komut.Parameters.AddWithValue("@anahtar", anahtar);
                object sonuc = komut.ExecuteScalar();
                if (sonuc == null || sonuc == DBNull.Value)
                {
                    return null;
                }
                return (byte[])sonuc;
            }
        }

        public static void ResimKaydet(string anahtar, byte[] veri)
        {
            using (SQLiteConnection baglanti = BaglantiAc())
            using (SQLiteCommand komut = new SQLiteCommand("INSERT OR REPLACE INTO Resimler (Anahtar, Veri) VALUES (@anahtar, @veri)", baglanti))
            {
                komut.Parameters.AddWithValue("@anahtar", anahtar);
                komut.Parameters.AddWithValue("@veri", veri);
                komut.ExecuteNonQuery();
            }
        }

        public static void ResimSil(string anahtar)
        {
            using (SQLiteConnection baglanti = BaglantiAc())
            using (SQLiteCommand komut = new SQLiteCommand("DELETE FROM Resimler WHERE Anahtar = @anahtar", baglanti))
            {
                komut.Parameters.AddWithValue("@anahtar", anahtar);
                komut.ExecuteNonQuery();
            }
        }

        public static List<Ders> DersleriGetir()
        {
            List<Ders> dersler = new List<Ders>();
            using (SQLiteConnection baglanti = BaglantiAc())
            using (SQLiteCommand komut = new SQLiteCommand("SELECT Id, Ad, Kredi FROM Dersler", baglanti))
            using (SQLiteDataReader okuyucu = komut.ExecuteReader())
            {
                while (okuyucu.Read())
                {
                    Ders ders = new Ders();
                    ders.Id = Convert.ToInt32(okuyucu["Id"]);
                    ders.Ad = okuyucu["Ad"].ToString();
                    ders.Kredi = Convert.ToInt32(okuyucu["Kredi"]);
                    dersler.Add(ders);
                }
            }
            dersler.Sort((a, b) => string.Compare(a.Ad, b.Ad, true, Turkce));
            return dersler;
        }

        // aynı isimde ders var mı (büyük küçük harf önemsiz)
        private static bool AdKullaniliyorMu(string ad, int haricTutulanId)
        {
            foreach (Ders ders in DersleriGetir())
            {
                if (ders.Id != haricTutulanId && ders.Ad.ToLower(Turkce) == ad.Trim().ToLower(Turkce))
                {
                    return true;
                }
            }
            return false;
        }

        // aynı isim varsa -1 döner
        public static int DersEkle(string ad, int kredi)
        {
            if (AdKullaniliyorMu(ad, 0))
            {
                return -1;
            }
            using (SQLiteConnection baglanti = BaglantiAc())
            using (SQLiteCommand komut = new SQLiteCommand("INSERT INTO Dersler (Ad, Kredi) VALUES (@ad, @kredi); SELECT last_insert_rowid();", baglanti))
            {
                komut.Parameters.AddWithValue("@ad", ad.Trim());
                komut.Parameters.AddWithValue("@kredi", kredi);
                return Convert.ToInt32(komut.ExecuteScalar());
            }
        }

        public static bool DersGuncelle(int id, string ad, int kredi)
        {
            if (AdKullaniliyorMu(ad, id))
            {
                return false;
            }
            using (SQLiteConnection baglanti = BaglantiAc())
            using (SQLiteCommand komut = new SQLiteCommand("UPDATE Dersler SET Ad = @ad, Kredi = @kredi WHERE Id = @id", baglanti))
            {
                komut.Parameters.AddWithValue("@ad", ad.Trim());
                komut.Parameters.AddWithValue("@kredi", kredi);
                komut.Parameters.AddWithValue("@id", id);
                komut.ExecuteNonQuery();
            }
            return true;
        }

        // dersin ödevleri silinmez, çöp kutusuna gider
        public static void DersSil(int id)
        {
            string[] komutlar =
            {
                "DELETE FROM Notlar WHERE DersId = @id",
                "DELETE FROM DefterNotlari WHERE DersId = @id",
                "UPDATE Odevler SET Copte = 1, CopeGidisZamani = @simdi WHERE DersId = @id AND Copte = 0",
                "DELETE FROM Dersler WHERE Id = @id"
            };
            using (SQLiteConnection baglanti = BaglantiAc())
            {
                foreach (string sql in komutlar)
                {
                    using (SQLiteCommand komut = new SQLiteCommand(sql, baglanti))
                    {
                        komut.Parameters.AddWithValue("@id", id);
                        komut.Parameters.AddWithValue("@simdi", TarihYaz(DateTime.Now));
                        komut.ExecuteNonQuery();
                    }
                }
            }
        }

        // puan null gelirse not silinir
        public static void NotKaydet(int dersId, int donem, string tur, int? puan)
        {
            string sql;
            if (puan == null)
            {
                sql = "DELETE FROM Notlar WHERE DersId = @ders AND Donem = @donem AND Tur = @tur";
            }
            else
            {
                sql = "INSERT OR REPLACE INTO Notlar (DersId, Donem, Tur, Puan) VALUES (@ders, @donem, @tur, @puan)";
            }
            using (SQLiteConnection baglanti = BaglantiAc())
            using (SQLiteCommand komut = new SQLiteCommand(sql, baglanti))
            {
                komut.Parameters.AddWithValue("@ders", dersId);
                komut.Parameters.AddWithValue("@donem", donem);
                komut.Parameters.AddWithValue("@tur", tur);
                komut.Parameters.AddWithValue("@puan", puan);
                komut.ExecuteNonQuery();
            }
        }

        public static List<DersNotlari> KarneGetir()
        {
            List<DersNotlari> karne = new List<DersNotlari>();
            foreach (Ders ders in DersleriGetir())
            {
                DersNotlari satir = new DersNotlari();
                satir.DersId = ders.Id;
                satir.Ad = ders.Ad;
                satir.Kredi = ders.Kredi;
                karne.Add(satir);
            }

            using (SQLiteConnection baglanti = BaglantiAc())
            using (SQLiteCommand komut = new SQLiteCommand("SELECT DersId, Donem, Tur, Puan FROM Notlar", baglanti))
            using (SQLiteDataReader okuyucu = komut.ExecuteReader())
            {
                while (okuyucu.Read())
                {
                    int dersId = Convert.ToInt32(okuyucu["DersId"]);
                    int donem = Convert.ToInt32(okuyucu["Donem"]);
                    int sira = NotTurleri.IndexOf(okuyucu["Tur"].ToString());
                    foreach (DersNotlari satir in karne)
                    {
                        if (satir.DersId == dersId && sira >= 0)
                        {
                            satir.DonemNotlari(donem)[sira] = Convert.ToInt32(okuyucu["Puan"]);
                        }
                    }
                }
            }
            return karne;
        }

        public static readonly List<string> NotTurleri = new List<string> { "Y1", "Y2", "P1", "P2" };

        public static string TarihYaz(DateTime tarih)
        {
            return tarih.ToString(TarihBicimi, CultureInfo.InvariantCulture);
        }

        // stream kapanınca resim bozuluyor, o yüzden kopyasını alıyoruz
        public static Image ByteToResim(byte[] veri)
        {
            if (veri == null)
            {
                return null;
            }
            using (MemoryStream akis = new MemoryStream(veri))
            using (Image gecici = Image.FromStream(akis))
            {
                return new Bitmap(gecici);
            }
        }

        public static byte[] ResimToByte(Image resim)
        {
            using (MemoryStream akis = new MemoryStream())
            {
                resim.Save(akis, ImageFormat.Png);
                return akis.ToArray();
            }
        }
    }
}
