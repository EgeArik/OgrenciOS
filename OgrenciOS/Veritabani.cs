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

        // copteOlanlar true ise sadece çöp kutusundakiler gelir
        public static List<Odev> OdevleriGetir(bool copteOlanlar)
        {
            List<Odev> odevler = new List<Odev>();
            string sql = "SELECT Odevler.*, Dersler.Ad AS DersAdi FROM Odevler " +
                         "LEFT JOIN Dersler ON Dersler.Id = Odevler.DersId " +
                         "WHERE Odevler.Copte = @copte ORDER BY Odevler.SonTeslim";
            using (SQLiteConnection baglanti = BaglantiAc())
            using (SQLiteCommand komut = new SQLiteCommand(sql, baglanti))
            {
                komut.Parameters.AddWithValue("@copte", copteOlanlar ? 1 : 0);
                using (SQLiteDataReader okuyucu = komut.ExecuteReader())
                {
                    while (okuyucu.Read())
                    {
                        Odev odev = new Odev();
                        odev.Id = Convert.ToInt32(okuyucu["Id"]);
                        odev.DersId = Convert.ToInt32(okuyucu["DersId"]);
                        odev.DersAdi = okuyucu["DersAdi"] == DBNull.Value ? "(silinmiş ders)" : okuyucu["DersAdi"].ToString();
                        odev.Aciklama = okuyucu["Aciklama"].ToString();
                        odev.SonTeslim = TarihOku(okuyucu["SonTeslim"]).Value;
                        odev.Zorluk = Convert.ToInt32(okuyucu["Zorluk"]);
                        odev.HatirlatmaTipi = (HatirlatmaTipi)Convert.ToInt32(okuyucu["HatirlatmaTipi"]);
                        odev.HatirlatmaSaati = TimeSpan.Parse(okuyucu["HatirlatmaSaati"].ToString(), CultureInfo.InvariantCulture);
                        odev.HatirlatmaAraligiSaat = Convert.ToInt32(okuyucu["HatirlatmaAraligiSaat"]);
                        odev.SonHatirlatma = TarihOku(okuyucu["SonHatirlatma"]);
                        odev.Tamamlandi = Convert.ToInt32(okuyucu["Tamamlandi"]) == 1;
                        odev.TamamlanmaZamani = TarihOku(okuyucu["TamamlanmaZamani"]);
                        odev.SeriIslendi = Convert.ToInt32(okuyucu["SeriIslendi"]) == 1;
                        odev.Copte = Convert.ToInt32(okuyucu["Copte"]) == 1;
                        odev.CopeGidisZamani = TarihOku(okuyucu["CopeGidisZamani"]);
                        odev.GeriAlinmaZamani = TarihOku(okuyucu["GeriAlinmaZamani"]);
                        odevler.Add(odev);
                    }
                }
            }
            return odevler;
        }

        // SonHatirlatma şimdiki zaman olarak kaydedilir, yoksa hemen eski bir bildirim çıkabiliyor
        public static int OdevEkle(Odev odev)
        {
            string sql = "INSERT INTO Odevler (DersId, Aciklama, SonTeslim, Zorluk, HatirlatmaTipi, HatirlatmaSaati, HatirlatmaAraligiSaat, " +
                         "SonHatirlatma, Tamamlandi, SeriIslendi, Copte) VALUES (@ders, @aciklama, @teslim, @zorluk, @tip, @saat, @aralik, " +
                         "@simdi, 0, 0, 0); SELECT last_insert_rowid();";
            using (SQLiteConnection baglanti = BaglantiAc())
            using (SQLiteCommand komut = new SQLiteCommand(sql, baglanti))
            {
                OdevParametreleri(komut, odev);
                return Convert.ToInt32(komut.ExecuteScalar());
            }
        }

        public static void OdevGuncelle(Odev odev)
        {
            string sql = "UPDATE Odevler SET DersId = @ders, Aciklama = @aciklama, SonTeslim = @teslim, Zorluk = @zorluk, " +
                         "HatirlatmaTipi = @tip, HatirlatmaSaati = @saat, HatirlatmaAraligiSaat = @aralik, SonHatirlatma = @simdi WHERE Id = @id";
            using (SQLiteConnection baglanti = BaglantiAc())
            using (SQLiteCommand komut = new SQLiteCommand(sql, baglanti))
            {
                OdevParametreleri(komut, odev);
                komut.Parameters.AddWithValue("@id", odev.Id);
                komut.ExecuteNonQuery();
            }
        }

        // ekle ve güncelle aynı parametreleri kullanıyor
        private static void OdevParametreleri(SQLiteCommand komut, Odev odev)
        {
            komut.Parameters.AddWithValue("@ders", odev.DersId);
            komut.Parameters.AddWithValue("@aciklama", odev.Aciklama);
            komut.Parameters.AddWithValue("@teslim", TarihYaz(odev.SonTeslim));
            komut.Parameters.AddWithValue("@zorluk", odev.Zorluk);
            komut.Parameters.AddWithValue("@tip", (int)odev.HatirlatmaTipi);
            komut.Parameters.AddWithValue("@saat", odev.HatirlatmaSaati.ToString(@"hh\:mm"));
            komut.Parameters.AddWithValue("@aralik", odev.HatirlatmaAraligiSaat);
            komut.Parameters.AddWithValue("@simdi", TarihYaz(DateTime.Now));
        }

        public static void OdevCopeGonder(int id)
        {
            OdevKomutu("UPDATE Odevler SET Copte = 1, CopeGidisZamani = @zaman WHERE Id = @id", id, DateTime.Now);
        }

        // dersi silinmişse geri alınamaz, false döner
        public static bool OdevGeriAl(int id)
        {
            using (SQLiteConnection baglanti = BaglantiAc())
            using (SQLiteCommand komut = new SQLiteCommand("SELECT COUNT(*) FROM Odevler JOIN Dersler ON Dersler.Id = Odevler.DersId WHERE Odevler.Id = @id", baglanti))
            {
                komut.Parameters.AddWithValue("@id", id);
                if (Convert.ToInt32(komut.ExecuteScalar()) == 0)
                {
                    return false;
                }
            }
            OdevKomutu("UPDATE Odevler SET Copte = 0, CopeGidisZamani = NULL, GeriAlinmaZamani = @zaman WHERE Id = @id", id, DateTime.Now);
            return true;
        }

        public static void OdevKaliciSil(int id)
        {
            OdevKomutu("DELETE FROM Odevler WHERE Id = @id", id, DateTime.Now);
        }

        public static void CopuBosalt()
        {
            using (SQLiteConnection baglanti = BaglantiAc())
            using (SQLiteCommand komut = new SQLiteCommand("DELETE FROM Odevler WHERE Copte = 1", baglanti))
            {
                komut.ExecuteNonQuery();
            }
        }

        public static void OdevTamamla(int id, DateTime zaman)
        {
            OdevKomutu("UPDATE Odevler SET Tamamlandi = 1, TamamlanmaZamani = @zaman WHERE Id = @id", id, zaman);
        }

        public static void SeriIslendiIsaretle(int id)
        {
            OdevKomutu("UPDATE Odevler SET SeriIslendi = 1 WHERE Id = @id", id, DateTime.Now);
        }

        public static void SonHatirlatmaKaydet(int id, DateTime zaman)
        {
            OdevKomutu("UPDATE Odevler SET SonHatirlatma = @zaman WHERE Id = @id", id, zaman);
        }

        public static int CoptekiSayi()
        {
            using (SQLiteConnection baglanti = BaglantiAc())
            using (SQLiteCommand komut = new SQLiteCommand("SELECT COUNT(*) FROM Odevler WHERE Copte = 1", baglanti))
            {
                return Convert.ToInt32(komut.ExecuteScalar());
            }
        }

        // tek ödev üzerinde @id ve @zaman ile çalışan kısa komutlar için
        private static void OdevKomutu(string sql, int id, DateTime zaman)
        {
            using (SQLiteConnection baglanti = BaglantiAc())
            using (SQLiteCommand komut = new SQLiteCommand(sql, baglanti))
            {
                komut.Parameters.AddWithValue("@id", id);
                komut.Parameters.AddWithValue("@zaman", TarihYaz(zaman));
                komut.ExecuteNonQuery();
            }
        }

        public static List<DefterNotu> DefterNotlariGetir(int dersId)
        {
            List<DefterNotu> notlar = new List<DefterNotu>();
            using (SQLiteConnection baglanti = BaglantiAc())
            using (SQLiteCommand komut = new SQLiteCommand("SELECT * FROM DefterNotlari WHERE DersId = @ders ORDER BY Tarih DESC", baglanti))
            {
                komut.Parameters.AddWithValue("@ders", dersId);
                using (SQLiteDataReader okuyucu = komut.ExecuteReader())
                {
                    while (okuyucu.Read())
                    {
                        DefterNotu not = new DefterNotu();
                        not.Id = Convert.ToInt32(okuyucu["Id"]);
                        not.DersId = Convert.ToInt32(okuyucu["DersId"]);
                        not.Baslik = okuyucu["Baslik"].ToString();
                        not.Metin = okuyucu["Metin"].ToString();
                        not.Tarih = TarihOku(okuyucu["Tarih"]).Value;
                        notlar.Add(not);
                    }
                }
            }
            return notlar;
        }

        public static int DefterNotuEkle(DefterNotu not)
        {
            using (SQLiteConnection baglanti = BaglantiAc())
            using (SQLiteCommand komut = new SQLiteCommand("INSERT INTO DefterNotlari (DersId, Baslik, Metin, Tarih) VALUES (@ders, @baslik, @metin, @tarih); SELECT last_insert_rowid();", baglanti))
            {
                komut.Parameters.AddWithValue("@ders", not.DersId);
                komut.Parameters.AddWithValue("@baslik", not.Baslik);
                komut.Parameters.AddWithValue("@metin", not.Metin);
                komut.Parameters.AddWithValue("@tarih", TarihYaz(DateTime.Now));
                return Convert.ToInt32(komut.ExecuteScalar());
            }
        }

        public static void DefterNotuGuncelle(DefterNotu not)
        {
            using (SQLiteConnection baglanti = BaglantiAc())
            using (SQLiteCommand komut = new SQLiteCommand("UPDATE DefterNotlari SET Baslik = @baslik, Metin = @metin, Tarih = @tarih WHERE Id = @id", baglanti))
            {
                komut.Parameters.AddWithValue("@baslik", not.Baslik);
                komut.Parameters.AddWithValue("@metin", not.Metin);
                komut.Parameters.AddWithValue("@tarih", TarihYaz(DateTime.Now));
                komut.Parameters.AddWithValue("@id", not.Id);
                komut.ExecuteNonQuery();
            }
        }

        public static void DefterNotuSil(int id)
        {
            using (SQLiteConnection baglanti = BaglantiAc())
            using (SQLiteCommand komut = new SQLiteCommand("DELETE FROM DefterNotlari WHERE Id = @id", baglanti))
            {
                komut.Parameters.AddWithValue("@id", id);
                komut.ExecuteNonQuery();
            }
        }

        // boşsa null
        public static DateTime? TarihOku(object deger)
        {
            if (deger == null || deger == DBNull.Value || deger.ToString() == "")
            {
                return null;
            }
            return DateTime.ParseExact(deger.ToString(), TarihBicimi, CultureInfo.InvariantCulture);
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
