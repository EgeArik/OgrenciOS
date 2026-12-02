using System;
using System.Data.SQLite;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace OgrenciOS
{
    // Bütün veritabanı işleri bu sınıfta (SQLite)
    public static class Veritabani
    {
        // Veritabanı dosyasının yeri: %AppData%\OgrenciOS\ogrencios.db
        public static string DosyaYolu = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "OgrenciOS", "ogrencios.db");

        // Tarihleri veritabanına hep bu biçimde yazarız
        public const string TarihBicimi = "yyyy-MM-dd HH:mm:ss";

        // Klasörü, dosyayı ve tabloları (yoksa) oluşturur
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

        // Veritabanına açık bir bağlantı verir (using ile kullanılmalı)
        public static SQLiteConnection BaglantiAc()
        {
            SQLiteConnection baglanti = new SQLiteConnection("Data Source=" + DosyaYolu);
            baglanti.Open();
            return baglanti;
        }

        // Bir ayarı okur, yoksa varsayılan değeri döner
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

        // Bir ayarı kaydeder (varsa üzerine yazar)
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

        // Kayıtlı bir resmi byte dizisi olarak okur, yoksa null döner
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

        // Bir resmi (byte dizisi) kaydeder, varsa eskisinin yerine geçer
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

        // Kayıtlı bir resmi siler
        public static void ResimSil(string anahtar)
        {
            using (SQLiteConnection baglanti = BaglantiAc())
            using (SQLiteCommand komut = new SQLiteCommand("DELETE FROM Resimler WHERE Anahtar = @anahtar", baglanti))
            {
                komut.Parameters.AddWithValue("@anahtar", anahtar);
                komut.ExecuteNonQuery();
            }
        }

        // Byte dizisini resme çevirir (akış kapanınca bozulmasın diye kopyasını alır)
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

        // Resmi PNG olarak byte dizisine çevirir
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
