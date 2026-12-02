# ÖğrenciOS Uygulama Planı

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Amaç:** Tasarım belgesinde anlatılan ÖğrenciOS'u yapmak: MDI masaüstü, tepside bekleyen ödev hatırlatıcısı, Karne Hesaplayıcı ve yardımcı uygulamalar.

**Mimari:** Tek bir WinForms uygulaması (klasik Visual Studio "Windows Forms App (.NET Framework)" projesi). `MasaustuForm` MDI parent'tır, diğer uygulamalar onun MDI child'larıdır. Hesap kuralları, formlardan bağımsız iki statik sınıfta durur (`Hesaplama`, `OdevKurallari`). Böylece bir MSTest projesiyle test edilebilirler. Bütün SQL işleri tek bir statik `Veritabani` sınıfındadır.

**Teknolojiler:** C#, .NET Framework 4.8, WinForms, `System.Data.SQLite.Core` (NuGet, PackageReference), MSTest (test projesi), Visual Studio Community 2026.

**Tasarım belgesi:** `docs/superpowers/specs/2026-12-02-ogrencios-design.md`. Her görevin uygulayıcısı ilgili bölümü de okur.

## Genel Kurallar

- Hedef çatı: .NET Framework 4.8. Klasik (SDK-style olmayan) `.csproj`. NuGet paketleri `PackageReference` ile eklenir.
- Uygulamada tek NuGet paketi `System.Data.SQLite.Core`. Test projesine ek olarak sadece `MSTest.TestFramework` ve `MSTest.TestAdapter` eklenir.
- Arayüz metinleri Türkçe. Sayılar `tr-TR` kültürüyle yazılır (`62,0`).
- **Kod sade olmalı, Ege her satırı açıklayabilmeli:**
  - Kod, gerçek bir öğrencinin yazdığı gibi doğal görünmeli, yapay zekâ çıktısı gibi durmamalı. Yorumlar kısa, sade, küçük harfle ve sadece gerekli yerlerde olur ("neden" açıklanır, apaçık satırlara yorum yazılmaz). Kod yorumlarında süslü ayraçlar (`// ----`) ve emoji kullanılmaz. Commit mesajları kısa, doğal Türkçe olur.
  - async/await, interface, kendi yazdığımız generic sınıflar, event aggregator, reflection, karmaşık LINQ zincirleri kullanılmaz. Basit `Where`/`OrderBy`/`Count` serbest.
  - Her form kendi işini kendi `.cs` dosyasında yapar.
- Veritabanı dosyası `%AppData%\OgrenciOS\ogrencios.db`. Bütün SQL'ler parametrelidir (`@ad`).
- Resimler (ders programı, duvar kâğıdı) `Resimler` tablosunda BLOB olarak saklanır.
- Görünüm: `Tema` sınıfındaki tek renk paleti kullanılır. Yazı tipi Segoe UI. Düğmeler `FlatStyle.Flat`, fareyle üstüne gelince renk değiştirir.
- Silme işlemleri hep onay ister (`MessageBox` + `YesNo`).
- Commit'ler her görevin sonunda otomatik atılır. **`git push` yapılmaz, push'tan önce Ege'ye sorulur.**
- Commit mesajlarının sonuna şu satır eklenir: `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`

## UI/UX Kuralları

Eklenen UI/UX skilllerinden (`ui-states-and-feedback`, `design-system-structure`) WinForms'a uyarlanarak alındı. Sade tutuldu, yani token katmanları ya da tema eklentileri yok.

1. **Renkler tek yerde.** Formlarda `Color.FromArgb(...)` ya da `Color.Red` yazılmaz. Bütün renkler `Tema.cs`'te **görevine göre adlandırılır** (`Tema.Arka`, `Tema.Yazi`, `Tema.Vurgu`, `Tema.Tehlike`, `Tema.Basari`, `Tema.Uyari`, `Tema.Soluk`). Açık ve koyu tema için iki ayrı değer seti elle yazılır. Kontrol: `grep -rn "Color\.\(FromArgb\|[A-Z][a-z]*\b\)" OgrenciOS/Formlar` sadece `Color.Transparent` döndürmeli.
2. **Okunabilir kontrast.** Her yazı/arka plan çifti, iki temada da WCAG AA'yı (normal yazı için en az 4.5:1) geçer. Bu, bir birim testle doğrulanır (Görev 6).
3. **Renk tek başına bilgi taşımaz.** Ödev aciliyeti renk + "Kalan" yazısı + işaretle gösterilir (kırmızı satırda "⏰", gecikmişte üstü çizili + "gecikti", tamamlananda "✔"). Karne'de riskli ders kırmızı + "⚠" + "Kaldı" yazısı. Gri tonlamada bile durum anlaşılmalı.
4. **Boş, filtreli boş ve hata ayrı ekranlardır.**
   - Hiç kayıt yoksa: ne yapılacağını söyleyen bir yazı + ana eylem düğmesi ("Henüz ödev yok 🎉 · ➕ İlk ödevini ekle").
   - Filtre yüzünden boşsa: "Bu filtrede ödev yok · Filtreyi temizle".
   - Bu kural Ödevler, Karne, Not Defteri ve Çöp Kutusu için geçerli.
5. **Doğru yüzey (en hafiften ağıra):** satır içi < küçük bildirim şeridi < `MessageBox`.
   - Form doğrulaması **satır içinde** yapılır: WinForms'un hazır `ErrorProvider` bileşeni ile, ilgili kutunun yanında kırmızı ünlem ve açıklama. Doğrulama için `MessageBox` kullanılmaz.
   - "Kaydedildi!" gibi sonuçlar için `MessageBox` kullanılmaz. Formun altındaki bir durum etiketi 3 saniye gösterir.
   - `MessageBox` sadece geri alınamaz bir karar için kullanılır.
6. **Geri alınabilir silme + "Geri Al".** Ödev silmek onay sormaz: ödevi Çöp Kutusu'na taşır ve formun altında 6 saniyelik bir şerit gösterir: "🗑️ Ödev Çöp Kutusu'na taşındı · [Geri Al]".
7. **Geri alınamaz işlemler sonucu ve sayıyı söyler.** "Emin misin?" yerine örneğin *"Matematik dersi, 5 notu ve 2 ödevi kalıcı olarak silinecek. Ödevler Çöp Kutusu'na gider."* `MessageBoxDefaultButton.Button2` (varsayılan "Hayır") kullanılır. Pencereyi X ile kapatmak "Hayır" sayılır, yani sadece `DialogResult.Yes` silme yapar.
8. **Hata metni hiçbir zaman ekrana basılmaz.** `Program.cs`'te `Application.ThreadException` ve `AppDomain.UnhandledException` yakalanır. Kullanıcıya Türkçe ve dostça bir mesaj gösterilir ("Bir şeyler ters gitti 😅 Program çalışmaya devam ediyor."). Ayrıntı `%AppData%\OgrenciOS\hata.log` dosyasına yazılır. `ex.Message` ya da yığın izi ekrana gelmez.
9. **Animasyonlar kapatılabilir.** Windows'ta animasyonlar kapalıysa (`SystemInformation.UIEffectsEnabled == false`) kutlama konfetisi ve Kâğıt Top dışındaki süs animasyonları atlanır, son durum doğrudan gösterilir. Animasyon hiçbir zaman tek bilgi kaynağı değildir: kutlamanın yanında durum etiketinde "✔ Tamamlandı! 🔥 4'lü seri" de yazar.
10. **Uzun süren işlemde sadece o düğme kilitlenir.** Örneğin fotoğraf yüklenirken düğme "Yükleniyor..." olur ve devre dışı kalır. Bütün formu kilitleyen bir bekleme ekranı yoktur.

**Komutlar** (PowerShell, repo kökünden):
```powershell
$msbuild = "C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe"
$vstest  = "C:\Program Files\Microsoft Visual Studio\18\Community\Common7\IDE\Extensions\TestPlatform\vstest.console.exe"
& $msbuild OgrenciOS.sln /restore /p:Configuration=Debug /v:m          # derle
& $vstest OgrenciOS.Testler\bin\Debug\OgrenciOS.Testler.dll            # testleri çalıştır
& $vstest OgrenciOS.Testler\bin\Debug\OgrenciOS.Testler.dll /Tests:KarneTestleri   # tek sınıf
```

## İnceleme Odağı

Spec'in ima ettiği, ama hiçbir görevin ana testleri tarafından denenmeyen ve kullanıcıyı en çok etkileyebilecek beş durum:

1. **Not kutusuna geçersiz giriş** ("abc", "105", "-3", boş): Not kaydedilmez, Türkçe bir uyarı çıkar. Boş kutu, Güncelle'de o notu siler. → Test: Görev 2 `NotGecerliMi_*`
2. **Aynı dersin iki kez eklenmesi**, Türkçe harflerle büyük-küçük farkı da dahil ("İngilizce" ve "ingilizce"): İkinci ekleme reddedilir. → Test: Görev 3 `DersEkle_AyniAdTurkceBuyukKucuk_Reddedilir`
3. **Proje yolunda boşluk ve Türkçe harf** (`My projects\ÖğrenciOS\...`): "Windows açılınca başlat" kaydı tırnaklı yol yazmazsa çalışmaz. → Test: Görev 11 `BaslangicKomutu_BoslukluYol_TirnakIcinde`
4. **Silinen dersin ödevini Çöp Kutusu'ndan geri almak:** Program çökmez, "Bu ödevin dersi silinmiş" uyarısı çıkar. → Test: Görev 5 `OdevGeriAl_DersiSilinmis_FalseDoner`
5. **Ondalık gösterim:** Ortalamalar her yerde virgülle ve tek haneyle yazılır, not yoksa "–" yazılır. → Test: Görev 2 `Yaz_*`

Ek tuzak (testi yok, uygulayıcı dikkat etsin): `Image.FromStream` ile yüklenen resim, akış (stream) kapanınca bozulur. Byte dizisinden resim üretirken `new Bitmap(Image.FromStream(ms))` ile kopya alınmalıdır (Görev 1, `Veritabani.ByteToResim`).

---

## Dosya Yapısı

```
OgrenciOS.sln
OgrenciOS/                      WinForms uygulaması (RootNamespace: OgrenciOS)
  Program.cs                    giriş noktası, tek kopya (Mutex), --tepsi
  Veritabani.cs                 bütün SQL işleri
  Hesaplama.cs                  Karne formülleri (saf, test edilir)
  OdevKurallari.cs              renk, kalan süre, hatırlatma, seri, çöp kuralları (saf, test edilir)
  Bahaneler.cs                  bahane listesi + rastgele seçim
  BaslangicKaydi.cs             HKCU\...\Run kaydı
  Tema.cs                       renk paleti, düğme stili, açık/koyu tema
  Modeller/Ders.cs, DersNotlari.cs, Odev.cs, DefterNotu.cs
  Formlar/<FormAdi>.cs + .Designer.cs (+ .resx)
  Resources/ikon_*.png          renkli ikonlar (araclar/ikon-uret.ps1 üretir)
araclar/ikon-uret.ps1           ikon PNG'lerini bir kerelik üreten script
OgrenciOS.Testler/              MSTest (.NET Framework 4.8), OgrenciOS'a proje referansı
  KarneTestleri.cs, OdevKurallariTestleri.cs, VeritabaniTestleri.cs, DigerTestler.cs
```

---

### Task 1 (Görev 1): Çözüm iskeleti, veritabanı çekirdeği, test projesi

**Dosyalar:**
- Oluştur: `OgrenciOS.sln`, `OgrenciOS/OgrenciOS.csproj`, `OgrenciOS/Program.cs` (şimdilik boş bir `Form` açar), `OgrenciOS/Veritabani.cs`
- Oluştur: `OgrenciOS.Testler/OgrenciOS.Testler.csproj`, `OgrenciOS.Testler/VeritabaniTestleri.cs`

**Arayüzler:**
- Üretir:
  - `public static class Veritabani`
    - `public static string DosyaYolu` (varsayılan `%AppData%\OgrenciOS\ogrencios.db`, testler değiştirir)
    - `public static void Hazirla()`: klasörü ve dosyayı oluşturur, tablolar yoksa `CREATE TABLE IF NOT EXISTS` ile oluşturur
    - `public static SQLiteConnection BaglantiAc()`
    - `public static string AyarGetir(string anahtar, string varsayilan)`
    - `public static void AyarKaydet(string anahtar, string deger)` (`INSERT OR REPLACE`)
    - `public static byte[] ResimGetir(string anahtar)` (yoksa `null`)
    - `public static void ResimKaydet(string anahtar, byte[] veri)`
    - `public static void ResimSil(string anahtar)`
    - `public static Image ByteToResim(byte[] veri)` (`null` → `null`, kopya Bitmap döner)
    - `public static byte[] ResimToByte(Image resim)` (PNG olarak)
  - Tablolar (bu görevde **hepsi** oluşturulur):
    - `Dersler(Id INTEGER PK AUTOINCREMENT, Ad TEXT NOT NULL, Kredi INTEGER NOT NULL)`
    - `Notlar(Id PK, DersId INTEGER, Donem INTEGER, Tur TEXT, Puan INTEGER, UNIQUE(DersId,Donem,Tur))`
    - `Odevler(Id PK, DersId INTEGER, Aciklama TEXT, SonTeslim TEXT, Zorluk INTEGER, HatirlatmaTipi INTEGER, HatirlatmaSaati TEXT, HatirlatmaAraligiSaat INTEGER, SonHatirlatma TEXT, Tamamlandi INTEGER, TamamlanmaZamani TEXT, SeriIslendi INTEGER, Copte INTEGER, CopeGidisZamani TEXT, GeriAlinmaZamani TEXT)`
    - `DefterNotlari(Id PK, DersId INTEGER, Baslik TEXT, Metin TEXT, Tarih TEXT)`
    - `Ayarlar(Anahtar TEXT PRIMARY KEY, Deger TEXT)`
    - `Resimler(Anahtar TEXT PRIMARY KEY, Veri BLOB)`
  - Tarihler TEXT olarak `"yyyy-MM-dd HH:mm:ss"` (InvariantCulture) biçiminde saklanır.

- [ ] **Adım 1:** `OgrenciOS` WinForms projesini (.NET Framework 4.8, klasik csproj) ve `OgrenciOS.Testler` MSTest projesini oluştur. İkisine de `System.Data.SQLite.Core` ekle (test projesi SQLite.Interop.dll'i kendi bin klasörüne kopyalasın diye), test projesine MSTest paketlerini ve `OgrenciOS`'a proje referansını ekle. Derle → hata yok.
- [ ] **Adım 2:** Başarısız testleri yaz. `[TestInitialize]`, `Veritabani.DosyaYolu`'nu `Path.GetTempFileName()` ile oluşturulmuş boş bir yola ayarlar, dosyayı siler ve `Hazirla()` çağırır. `[TestCleanup]` dosyayı siler (önce `SQLiteConnection.ClearAllPools()`).
```csharp
[TestMethod] public void Hazirla_IkiKezCagrilinca_HataVermez() { Veritabani.Hazirla(); Veritabani.Hazirla(); }
[TestMethod] public void AyarGetir_YoksaVarsayilanDoner() { Assert.AreEqual("20:00", Veritabani.AyarGetir("AksamSaati", "20:00")); }
[TestMethod] public void AyarKaydet_SonraGetir_AyniDeger() { Veritabani.AyarKaydet("Ad", "Ege"); Veritabani.AyarKaydet("Ad", "Ege2"); Assert.AreEqual("Ege2", Veritabani.AyarGetir("Ad", "")); }
[TestMethod] public void ResimKaydet_SonraGetir_AyniByte() { var b = new byte[] {1,2,3}; Veritabani.ResimKaydet("DersProgrami", b); CollectionAssert.AreEqual(b, Veritabani.ResimGetir("DersProgrami")); }
[TestMethod] public void ResimSil_SonraGetir_Null() { Veritabani.ResimKaydet("X", new byte[]{1}); Veritabani.ResimSil("X"); Assert.IsNull(Veritabani.ResimGetir("X")); }
[TestMethod] public void ResimToByte_ByteToResim_BoyutKorunur() { var r = new Bitmap(30, 20); var r2 = Veritabani.ByteToResim(Veritabani.ResimToByte(r)); Assert.AreEqual(30, r2.Width); Assert.AreEqual(20, r2.Height); }
```
- [ ] **Adım 3:** Testleri çalıştır → derleme hatası / FAIL.
- [ ] **Adım 4:** `Veritabani.cs`'i yaz.
- [ ] **Adım 5:** Testleri çalıştır → 6 test PASS.
- [ ] **Adım 6:** Commit: `Proje iskeleti ve veritabanı çekirdeği`

---

### Task 2 (Görev 2): Karne hesapları (Hesaplama)

**Dosyalar:**
- Oluştur: `OgrenciOS/Modeller/DersNotlari.cs`, `OgrenciOS/Hesaplama.cs`
- Test: `OgrenciOS.Testler/KarneTestleri.cs`

**Arayüzler:**
- Üretir:
  - `public class DersNotlari { public int DersId; public string Ad; public int Kredi; public int?[] Donem1 = new int?[4]; public int?[] Donem2 = new int?[4]; }` Dizi sırası: 0=Y1, 1=Y2, 2=P1, 3=P2.
  - `public enum SinifDurumu { Gecti, Sorumlu, Kaldi }`
  - `public static class Hesaplama`:
    - `double? DonemOrtalamasi(int?[] notlar)`: girilmiş notların ortalaması, hiç yoksa `null`
    - `double? YilSonu(DersNotlari d)`: iki dönem ortalamasının ortalaması. Biri `null` ise diğeri, ikisi de `null` ise `null`
    - `double? KrediliDonemOrtalamasi(List<DersNotlari> dersler, int donem)`: ortalaması `null` olan dersler hariç
    - `double? KrediliYilSonu(List<DersNotlari> dersler)`
    - `string BelgeDurumu(double? ortalama)`: `"Takdir"` (≥ 85,00), `"Teşekkür"` (70,00–84,99), `""` (diğer). Yuvarlama yok.
    - `double? GecmekIcinGereken(DersNotlari d)`: `(50 × 8 − toplam) / boşSayısı`, boş not yoksa `null`
    - `double? BelgeIcinGereken(List<DersNotlari> dersler, int donem, double hedef)`: `(hedef × 4 × ΣKredi − Σ(Kredi_i × girilmişToplam_i)) / Σ(Kredi_i × boşSayısı_i)`, Σ **bütün** dersler üzerinden. Boş not yoksa `null`. Ders yoksa `null`.
    - `double YukariYuvarla(double x)`: 1 haneye yukarı (`Math.Ceiling(x*10)/10`)
    - `string GerekenMesaji(double? x)`: `null` → `""`; `x ≤ 0` → `"✅ Garanti! Sıfır alsan bile tutuyor."`; `0 < x ≤ 100` → `"🎯 Kalan notlardan ortalama {YukariYuvarla(x):0.0} lazım."`; `x > 100` → `"💀 İmkânsız."`
    - `int RiskliDersSayisi(List<DersNotlari> dersler)`: yıl sonu `null` olmayan ve `< 50` olan ders sayısı
    - `SinifDurumu SinifDurumunuBul(int riskliSayi)`: 0 → Gecti, 1–3 → Sorumlu, ≥4 → Kaldi
    - `string Yaz(double? x)`: `null` → `"–"`, değilse `x.ToString("0.0", tr-TR)`
    - `bool NotGecerliMi(string metin, out int puan)`: tam sayı ve 0–100 arasıysa `true`

- [ ] **Adım 1:** Başarısız testleri yaz. Örnek veri: Matematik (Kredi 6, D1 = {60, null, 90, null}), Fizik (Kredi 4, D1 = {45, 40, null, null}).
```csharp
DonemOrtalamasi_BosDegerleriSaymaz:          {60,null,90,null} → 75.0
DonemOrtalamasi_HicNotYok_Null:              {null×4} → null
YilSonu_SadeceBirDonem_ODonemOrtalamasi:     Matematik → 75.0
YilSonu_IkiDonem_Ortalamasi:                 D1 ort 70, D2 ort 90 → 80.0
KrediliDonemOrtalamasi_OrnekVeri:            [Mat, Fiz], 1 → 62.0   // (6×75 + 4×42,5)/10
KrediliDonemOrtalamasi_NotsuzDersHaricTutulur: + Kimya(Kredi 2, notsuz) → yine 62.0
BelgeDurumu_Sinirlar:                        84.99 → "Teşekkür"; 85.0 → "Takdir"; 70.0 → "Teşekkür"; 69.99 → ""
GecmekIcinGereken_Matematik:                 (400−150)/6 → 41.666…  (delta 0.01)
GecmekIcinGereken_BosYok_Null
BelgeIcinGereken_Takdir_OrnekVeri:           [Mat, Fiz], 1, 85 → 108.0   // (3400−1240)/20
BelgeIcinGereken_Tesekkur_OrnekVeri:         [Mat, Fiz], 1, 70 → 78.0
BelgeIcinGereken_NotsuzDersDahil:            + Kimya(Kredi 2, notsuz), 1, 70 → (70×4×12 − 1240)/(20+8) = 75.71… (delta 0.01)
GerekenMesaji_Garanti:   -5 → "✅ Garanti! Sıfır alsan bile tutuyor."
GerekenMesaji_Normal:    41.666 → "🎯 Kalan notlardan ortalama 41,7 lazım."
GerekenMesaji_Imkansiz:  108 → "💀 İmkânsız."
RiskliDersSayisi_OrnekVeri:  [Mat, Fiz] → 1
SinifDurumu_Sinirlar:        0→Gecti, 1→Sorumlu, 3→Sorumlu, 4→Kaldi
Yaz_Null_Tire:               null → "–"
Yaz_VirgulTekHane:           62 → "62,0"; 42.5 → "42,5"
NotGecerliMi_Gecerli:        "0"→true(0), "100"→true(100), " 85 "→true(85)
NotGecerliMi_Gecersiz:       "abc", "105", "-3", "", "85,5" → false
```
- [ ] **Adım 2:** Testleri çalıştır → FAIL.
- [ ] **Adım 3:** `Hesaplama.cs`'i yaz.
- [ ] **Adım 4:** Testleri çalıştır → PASS.
- [ ] **Adım 5:** Commit: `Karne hesaplama kuralları`

---

### Task 3 (Görev 3): Dersler ve notlar için veritabanı metotları

**Dosyalar:**
- Oluştur: `OgrenciOS/Modeller/Ders.cs` (`public class Ders { public int Id; public string Ad; public int Kredi; public override string ToString() => Ad; }`)
- Değiştir: `OgrenciOS/Veritabani.cs`
- Test: `OgrenciOS.Testler/VeritabaniTestleri.cs`

**Arayüzler:**
- Tüketir: Görev 1 `Veritabani`, Görev 2 `DersNotlari`
- Üretir (hepsi `Veritabani` içinde):
  - `List<Ders> DersleriGetir()` (Ad'a göre sıralı)
  - `int DersEkle(string ad, int kredi)`: yeni Id döner. Aynı ad varsa (`ToLower(new CultureInfo("tr-TR"))` ile karşılaştırılır) `-1` döner.
  - `bool DersGuncelle(int id, string ad, int kredi)`: başka bir dersle aynı ad olursa `false`
  - `void DersSil(int id)`: dersin notlarını ve defter notlarını siler. Ödevlerini çöpe gönderir (`Copte=1`, `CopeGidisZamani=şimdi`). Dersi siler.
  - `void NotKaydet(int dersId, int donem, string tur, int? puan)`: `tur` ∈ {"Y1","Y2","P1","P2"}, `puan == null` ise o notu siler
  - `List<DersNotlari> KarneGetir()`: her ders için doldurulmuş `DersNotlari`

- [ ] **Adım 1:** Başarısız testleri yaz:
```csharp
DersEkle_SonraGetir_ListedeVar
DersEkle_AyniAdTurkceBuyukKucuk_Reddedilir:   DersEkle("İngilizce",4) > 0; DersEkle("ingilizce",4) == -1
DersGuncelle_BaskaDersinAdi_False
NotKaydet_SonraKarneGetir_DogruHucrede:       NotKaydet(id,2,"P1",77) → KarneGetir()[0].Donem2[2] == 77
NotKaydet_IkiKez_SonDegerKalir
NotKaydet_Null_NotuSiler
DersSil_NotlariDaSilinir_OdevleriCopeGider:   ödev tablosuna doğrudan SQL ile 1 satır ekle → DersSil → o satırda Copte == 1
```
- [ ] **Adım 2:** Çalıştır → FAIL. **Adım 3:** Uygula. **Adım 4:** Çalıştır → PASS.
- [ ] **Adım 5:** Commit: `Ders ve not veritabanı metotları`

---

### Task 4 (Görev 4): Ödev kuralları (OdevKurallari)

**Dosyalar:**
- Oluştur: `OgrenciOS/Modeller/Odev.cs`, `OgrenciOS/OdevKurallari.cs`
- Test: `OgrenciOS.Testler/OdevKurallariTestleri.cs`

**Arayüzler:**
- Üretir:
  - `public enum HatirlatmaTipi { OncekiAksam = 0, HerGun = 1, HerNSaat = 2, Yok = 3 }`
  - `public enum Aciliyet { Yesil, Turuncu, Kirmizi, Gecikmis, Tamamlandi }`
  - `public class Odev { public int Id; public int DersId; public string DersAdi; public string Aciklama; public DateTime SonTeslim; public int Zorluk /*0 Kolay,1 Orta,2 Zor*/; public HatirlatmaTipi HatirlatmaTipi; public TimeSpan HatirlatmaSaati; public int HatirlatmaAraligiSaat; public DateTime? SonHatirlatma; public bool Tamamlandi; public DateTime? TamamlanmaZamani; public bool SeriIslendi; public bool Copte; public DateTime? CopeGidisZamani; public DateTime? GeriAlinmaZamani; }`
  - `public static class OdevKurallari`:
    - `Aciliyet AciliyetBul(Odev o, DateTime simdi)`: Tamamlandi → Tamamlandi; simdi > SonTeslim → Gecikmis; kalan < 24 sa → Kirmizi; kalan ≤ 72 sa → Turuncu; değilse Yesil
    - `string KalanSureYazisi(DateTime sonTeslim, DateTime simdi)`: `"2 gün 4 saat"`, `"3 saat 10 dk"`, `"45 dk"`, gecikmişse `"1 gün gecikti"` / `"5 saat gecikti"`
    - `bool SessizSaatMi(DateTime simdi)`: saat ≥ 23 veya < 8
    - `bool HatirlatmaZamaniMi(Odev o, DateTime simdi, TimeSpan aksamSaati)`, kurallar:
      - Tamamlandi, Copte, `simdi >= SonTeslim`, sessiz saat veya tip Yok → `false`
      - `SonHatirlatma` ödev kaydedilirken "şimdi" olarak ayarlanır (Görev 5), yani hiçbir zaman eski bir hedef için hemen balon çıkmaz
      - OncekiAksam: `hedef = SonTeslim.Date.AddDays(-1) + aksamSaati`; `simdi >= hedef && SonHatirlatma < hedef`
      - HerGun: `sonHedef` = bugünün `HatirlatmaSaati`'i geçildiyse bugün, geçilmediyse dün; `SonHatirlatma < sonHedef`
      - HerNSaat: `simdi >= SonHatirlatma + HatirlatmaAraligiSaat saat`
    - `bool CopeGitmeliMi(Odev o, DateTime simdi)`: `!Copte && simdi >= SonTeslim.AddDays(3) && (GeriAlinmaZamani == null || simdi >= GeriAlinmaZamani.Value.AddDays(3))`. Çöpten geri alınan eski bir ödev hemen tekrar çöpe gitmesin, 3 gün daha beklesin diye.
    - `bool SeriyiBozarMi(Odev o, DateTime simdi)`: `!Tamamlandi && !SeriIslendi && !Copte && simdi > SonTeslim`
    - `int TamamlaninceYeniSeri(int mevcutSeri, DateTime tamamlanma, DateTime sonTeslim)`: zamanında ise +1, değilse 0
    - `int RozetSayisi(List<Odev> odevler, DateTime simdi)`: tamamlanmamış, çöpte olmayan, `SonTeslim.Date == simdi.Date` veya `SonTeslim < simdi` olanlar
    - `string BalonMetni(List<Odev> hatirlatilacaklar, DateTime simdi)`: 1 ödev → `"🔔 {Yarın|Bugün|dd.MM} teslim: {DersAdi} – {Aciklama}"`; birden çok → `"🔔 Yaklaşan {n} ödev: {DersAdi1}, {DersAdi2}..."`
    - `string GirdiHatasi(int? dersId, string aciklama)`: ders yoksa `"Önce bir ders seç (yoksa Karne'den ekle)."`, açıklama boşsa `"Ödevin ne olduğunu yaz."`, değilse `null`

- [ ] **Adım 1:** Başarısız testleri yaz. `simdi = new DateTime(2026,12,2,12,0,0)`:
```csharp
Aciliyet_Esikler:          SonTeslim simdi+4g → Yesil; +2g → Turuncu; +72sa → Turuncu; +23sa → Kirmizi; −1sa → Gecikmis; Tamamlandi=true → Tamamlandi
KalanSure_Yazilari:        +2g4sa → "2 gün 4 saat"; +3sa10dk → "3 saat 10 dk"; +45dk → "45 dk"; −26sa → "1 gün gecikti"
SessizSaat:                23:00 → true; 07:59 → true; 08:00 → false; 22:59 → false
OncekiAksam_HedefeGelmeden_False:   SonTeslim 03.12 09:00, simdi 02.12 19:59, SonHatirlatma 01.12 → false
OncekiAksam_HedefGecti_True:        aynı, simdi 02.12 20:00 → true
OncekiAksam_ZatenHatirlatildi_False: aynı, SonHatirlatma 02.12 20:01, simdi 02.12 21:00 → false
OncekiAksam_PcKapaliydiSabahAcildi_True: aynı, simdi 03.12 08:05 → true
OncekiAksam_SessizSaatte_False:     aynı, simdi 02.12 23:30 → false
OncekiAksam_OdevHedeftenSonraEklendi_False: SonHatirlatma 02.12 21:00 (kayıt anı), simdi 02.12 21:30 → false
HerGun_BugununSaatiGecti_True / HerGun_BugunZatenHatirlatildi_False
HerNSaat_AralikDoldu_True / HerNSaat_AralikDolmadi_False   (aralık 2 saat)
TeslimGecti_False / Tamamlandi_False / TipYok_False
CopeGitmeli:               SonTeslim simdi−3g → true; simdi−2g23sa → false; Copte → false
CopeGitmeli_GeriAlindiktan3GunGecmeden_False: SonTeslim simdi−10g, GeriAlinmaZamani simdi−1g → false; GeriAlinmaZamani simdi−3g → true
SeriyiBozar:               gecikmiş+tamamlanmamış+SeriIslendi=false → true; SeriIslendi=true → false
TamamlaninceYeniSeri:      (4, teslimden önce) → 5; (4, teslimden sonra) → 0
RozetSayisi:               [bugün teslim, gecikmiş, yarın, bugün ama tamamlanmış, gecikmiş ama çöpte] → 2
BalonMetni_TekOdev:        "🔔 Yarın teslim: Matematik – Türev kâğıdı"
BalonMetni_IkiOdev:        "🔔 Yaklaşan 2 ödev: Matematik, Fizik"
GirdiHatasi:               (null,"x") → ders mesajı; (1,"  ") → açıklama mesajı; (1,"x") → null
```
- [ ] **Adım 2:** Çalıştır → FAIL. **Adım 3:** Uygula. **Adım 4:** Çalıştır → PASS.
- [ ] **Adım 5:** Commit: `Ödev kuralları: aciliyet, hatırlatma, seri, çöp`

---

### Task 5 (Görev 5): Ödev, çöp ve defter notu veritabanı metotları

**Dosyalar:**
- Oluştur: `OgrenciOS/Modeller/DefterNotu.cs` (`Id, DersId, Baslik, Metin, Tarih`)
- Değiştir: `OgrenciOS/Veritabani.cs`
- Test: `OgrenciOS.Testler/VeritabaniTestleri.cs`

**Arayüzler:**
- Tüketir: Görev 4 `Odev`
- Üretir (hepsi `Veritabani` içinde):
  - `List<Odev> OdevleriGetir(bool copteOlanlar)`: `Dersler` ile LEFT JOIN, `DersAdi` yoksa `"(silinmiş ders)"`, SonTeslim'e göre sıralı
  - `int OdevEkle(Odev o)`: `SonHatirlatma = DateTime.Now` olarak kaydeder
  - `void OdevGuncelle(Odev o)`: Son teslim ya da hatırlatma ayarı değiştiyse `SonHatirlatma = DateTime.Now`
  - `void OdevCopeGonder(int id)` (`Copte=1`, `CopeGidisZamani=şimdi`)
  - `bool OdevGeriAl(int id)`: dersi silinmişse `false` döner, hiçbir şey değişmez. Değilse `Copte=0`, `CopeGidisZamani=null`, `GeriAlinmaZamani=şimdi`, `true` döner.
  - `void OdevKaliciSil(int id)`, `void CopuBosalt()`
  - `void OdevTamamla(int id, DateTime zaman)`, `void SeriIslendiIsaretle(int id)`, `void SonHatirlatmaKaydet(int id, DateTime zaman)`
  - `int CoptekiSayi()`
  - `List<DefterNotu> DefterNotlariGetir(int dersId)`, `int DefterNotuEkle(DefterNotu n)`, `void DefterNotuGuncelle(DefterNotu n)`, `void DefterNotuSil(int id)`

- [ ] **Adım 1:** Başarısız testleri yaz:
```csharp
OdevEkle_SonraGetir_AlanlarAyni      (SonTeslim, HatirlatmaTipi, HatirlatmaSaati, Zorluk dahil)
OdevEkle_SonHatirlatmaSimdiyeAyarlanir
OdevCopeGonder_NormalListedeYok_CopListesindeVar
OdevGeriAl_DersVar_TrueVeListeyeDoner
OdevGeriAl_DersiSilinmis_FalseDoner
CopuBosalt_CoptekilerSilinir_DigerleriKalir
OdevTamamla_TamamlandiVeZamanKaydedilir
DefterNotu_EkleGuncelleSil
```
- [ ] **Adım 2:** Çalıştır → FAIL. **Adım 3:** Uygula. **Adım 4:** Bütün testleri çalıştır → PASS.
- [ ] **Adım 5:** Commit: `Ödev, çöp ve defter notu veritabanı metotları`

---

### Task 6 (Görev 6): Tema, ikonlar, açılış ekranı, masaüstü ve tepsi

**Dosyalar:**
- Oluştur: `araclar/ikon-uret.ps1`, `OgrenciOS/Resources/ikon_*.png`, `OgrenciOS/Tema.cs`, `OgrenciOS/Formlar/AcilisForm.*`, `OgrenciOS/Formlar/MasaustuForm.*`
- Değiştir: `OgrenciOS/Program.cs`

**Arayüzler:**
- Tüketir: `Veritabani.Hazirla/AyarGetir/ResimGetir`, `OdevKurallari.RozetSayisi`
- Üretir:
  - `public static class Tema`: renk sabitleri (`GorevCubugu`, `Vurgu`, `PencereArka`, `Yazi`), `bool Koyu`, `void Uygula(Form f)` (form ve içindeki kontrollerin arka/yazı rengini ve düğme stilini ayarlar, düğmelere `MouseEnter/MouseLeave` hover rengi ekler)
  - `MasaustuForm`: `public void UygulamaAc(Form f)` (aynı türden açık bir pencere varsa onu öne getirir, yoksa `MdiParent = this; Show()`), `public void GorevCubugunuYenile()`, `public void DuvarKagidiniYenile()`, `public void SelamiYenile()`, `public NotifyIcon Tepsi`
  - Ayarlar anahtarları: `"KullaniciAdi"`, `"Avatar"`, `"Tema"` (`"Acik"/"Koyu"`), `"AksamSaati"` (`"20:00"`), `"DuvarKagidiRengi"`, `"Seri"`, `"EnIyiSeri"`, `"Skor_KagitTop"`, `"Skor_HizliIslem"`. Duvar kâğıdı resmi `Resimler`'de `"DuvarKagidi"` anahtarıyla saklanır.

- [ ] **Adım 0 (test önce):** `OgrenciOS.Testler/DigerTestler.cs`'e `Tema_KontrastAA_IkiTemada` testini ekle. `Tema.KontrastOrani(Color yazi, Color arka)` metodu (WCAG göreli parlaklık formülü) ile her iki temada `(Yazi, Arka)`, `(Yazi, PencereArka)`, `(GorevCubuguYazi, GorevCubugu)`, `(VurguYazi, Vurgu)` çiftlerinin oranı ≥ 4.5 olmalı. Ayrıca `KontrastOrani(Color.Black, Color.White)` 21.0 olmalı (delta 0.01). Önce FAIL, `Tema.cs` yazıldıktan sonra PASS.
- [ ] **Adım 1:** `araclar/ikon-uret.ps1`: System.Drawing ile 64×64 PNG'ler üretir: yuvarlak köşeli renkli kare, ortada beyaz "Segoe Fluent Icons" glifi. Her uygulama için bir ikon: odevler, karne, dersprogrami, pomodoro, notdefteri, oyunlar, ayarlar, supheli, cop (boş), cop_dolu, ogrencios (logo). Scripti çalıştır, PNG'leri `Properties.Resources`'a ekle. Kontrol: PNG'leri aç ve gözle bak.
- [ ] **Adım 2:** `Program.cs`:
  - `Mutex("OgrenciOS_TekKopya")`. Program zaten çalışıyorsa sessizce çık.
  - `Veritabani.Hazirla()`.
  - Hata yakalayıcılar (UI/UX Kuralı 8): `Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException)`, `ThreadException` ve `UnhandledException` → `hata.log` dosyasına yaz + dostça mesaj.
  - Argümanlarda `--tepsi` varsa açılış ekranını atla, masaüstünü gizli başlat.
  - Yoksa `AcilisForm`'u göster (logo, dolan ProgressBar, ~2,5 sn boyunca değişen komik yazılar: "Bahaneler yükleniyor...", "Motivasyon aranıyor...", "Ödevler sayılıyor..."), sonra `MasaustuForm`'u aç.
- [ ] **Adım 3:** `MasaustuForm` (IsMdiContainer = true):
  - **Duvar kâğıdı:** MDI istemci alanı (`MdiClient` kontrolü) bulunur, `BackColor`/`BackgroundImage` ona verilir.
  - **Masaüstü ikonları:** Solda dikey sırada, PictureBox + Label'dan oluşan küçük paneller. Çift tıklayınca ilgili form açılır. Henüz yazılmamış formlar için şimdilik `MessageBox("Yakında")`.
  - **Selam etiketi:** 05–12 "Günaydın", 12–18 "İyi günler", 18–05 "İyi akşamlar". Kullanıcı adı boşsa sadece selam + 👋.
  - **Görev çubuğu** (Panel, Dock=Bottom): Başlat düğmesi (ContextMenuStrip: bütün uygulamalar + "Kapat"); açık MDI child'lar için düğmeler (`MdiChildActivate` ve child'ın `FormClosed` olayında yenilenir); Ödevler rozet etiketi (kırmızı daire, sayı 0 ise gizli); 🔥 seri etiketi; saat/tarih etiketi (1 sn'lik Timer).
  - **Kapatma:** `FormClosing`'de `e.CloseReason == UserClosing` ise `e.Cancel = true; Hide();`.
  - **Tepsi:** `NotifyIcon` (ikon `Icon.FromHandle(Properties.Resources.ikon_ogrencios.GetHicon())`). Çift tık → `Show(); WindowState = Maximized; Activate()`. Sağ tık menüsü "Aç" / "Çıkış". Çıkış → `Tepsi.Visible = false; Application.Exit()`.
- [ ] **Adım 4:** Derle ve çalıştır. Elle kontrol: açılış ekranı → masaüstü; ikonlar renkli; saat işliyor; X'e basınca tepsiye gidiyor, çift tıklayınca geri geliyor; "Çıkış" programı kapatıyor; ikinci kez başlatınca yeni kopya açılmıyor; `OgrenciOS.exe --tepsi` ile sadece tepsi simgesi çıkıyor.
- [ ] **Adım 5:** Commit: `Masaüstü, görev çubuğu, açılış ekranı ve tepsi`

---

### Task 7 (Görev 7): Hatırlatma motoru (masaüstünde)

**Dosyalar:**
- Değiştir: `OgrenciOS/Formlar/MasaustuForm.cs`

**Arayüzler:**
- Tüketir: Görev 4 `OdevKurallari.*`, Görev 5 `Veritabani.OdevleriGetir/OdevCopeGonder/SeriIslendiIsaretle/SonHatirlatmaKaydet`
- Üretir: `MasaustuForm.OdevleriKontrolEt()` (public, Ödevler formu bir değişiklikten sonra çağırır)

- [ ] **Adım 1:** 60 saniyelik bir `Timer` ve açılışta bir kez `OdevleriKontrolEt()`. Sırası:
  1. `CopeGitmeliMi` olanları çöpe gönder.
  2. `SeriyiBozarMi` olan varsa: `Seri = 0`, her birini `SeriIslendiIsaretle`, bir kez `"🔥 Serin söndü! ({DersAdi} gecikti)"` balonu göster.
  3. `HatirlatmaZamaniMi` olanları topla. Varsa `BalonMetni` ile **tek** balon göster, her birine `SonHatirlatmaKaydet(şimdi)`.
  4. `GorevCubugunuYenile()` (rozet + seri).
- [ ] **Adım 2:** Açılışta bir kez (sessiz saat değilse): bugün teslim olan tamamlanmamış ödev varsa `"📅 Bugün teslim: {n} ödev"` balonu. Seri balonu ve hatırlatma balonuyla aynı anda çıkacaksa birkaç saniye arayla (ikinci bir tek seferlik Timer) gösterilir.
- [ ] **Adım 3:** Elle kontrol (sessiz saat dışında yapılır):
  - Veritabanına SQL ile son teslimi yarın 09:00 ve tipi HerNSaat (1 saat) olan bir ödev ekle, `SonHatirlatma`'yı 2 saat önceye çek → 1 dakika içinde balon çıkıyor.
  - Programı kapatıp açınca aynı balon tekrar çıkmıyor.
  - Sessiz saat davranışı için `SessizSaatMi` testleri yeterli, sistem saati değiştirilmez.
- [ ] **Adım 4:** Commit: `Tepsi hatırlatma motoru`

---

### Task 8 (Görev 8): Ödevler uygulaması (merkez)

**Dosyalar:**
- Oluştur: `OgrenciOS/Bahaneler.cs`, `OgrenciOS/Formlar/OdevlerForm.*`, `OgrenciOS/Formlar/OdevEkleForm.*`
- Test: `OgrenciOS.Testler/DigerTestler.cs`

**Arayüzler:**
- Tüketir: `OdevKurallari.*`, `Veritabani` ödev/ders metotları, `MasaustuForm.OdevleriKontrolEt()`, `Tema.Uygula`
- Üretir:
  - `public static class Bahaneler { public static List<string> Liste; public static string Rastgele(string dersAdi, Random r); }`: en az 20 bahane, bazıları `{ders}` içerir ve ders adıyla değiştirilir
  - `OdevEkleForm(Odev duzenlenecek)`: `null` → yeni ödev. `DialogResult.OK` ile kapanır.

- [ ] **Adım 1:** Test yaz: `Bahaneler_EnAz20` (`Liste.Count >= 20`), `Bahaneler_DersAdiYerlestirilir` (`Rastgele("Fizik", new Random(i))` sonucunda hiçbir zaman `"{ders}"` kalmaz, i=0..50). Çalıştır → FAIL. Uygula. Çalıştır → PASS.
- [ ] **Adım 2:** `OdevEkleForm`: tasarım belgesi 8.2'deki yerleşim. Ders ComboBox'ı `DersleriGetir()` ile dolar. Son teslim için `DateTimePicker` (tarih) + `DateTimePicker` (`Format=Time`, `ShowUpDown`). Zorluk ve hatırlatma için RadioButton'lar. Saat ve aralık kutuları sadece kendi seçenekleri seçiliyken aktiftir. Aralık `NumericUpDown` 1–24. Kaydet → `GirdiHatasi` null değilse uyarı göster. Son teslim geçmişteyse "Bu tarih geçmiş, yine de kaydedilsin mi?" diye sor.
- [ ] **Adım 3:** `OdevlerForm`:
  - Üstte filtreler: Tümü / Bekleyen / Tamamlanan / Geciken (RadioButton) + ders ComboBox'ı ("Bütün dersler").
  - `DataGridView` (salt okunur, tam satır seçimi). Sütunlar: Ders, Ödev, Son Teslim (`dd.MM.yyyy HH:mm`), Kalan, Zorluk. Satır rengi `AciliyetBul`'a göre: Yesil/Turuncu/Kirmizi açık tonlar, Gecikmis gri yazı + `Font Strikeout`, Tamamlandi soluk yeşil ve açıklama başında "✔ ".
  - Düğmeler: ➕ Ekle, ✏️ Düzenle, 🗑️ Sil (onaysız → çöpe gönder + alt şeritte 6 sn "Geri Al", UI/UX Kuralı 6), ✔ Tamamlandı, 🙈 Bahane Bul (sadece gecikmiş ödev seçiliyken aktif).
  - Boş durumlar (UI/UX Kuralı 4): Hiç ödev yoksa ızgara yerine "Henüz ödev yok 🎉" + "➕ İlk ödevini ekle". Filtre yüzünden boşsa "Bu filtrede ödev yok" + "Filtreyi temizle".
  - Aciliyet renkle birlikte "Kalan" sütunundaki yazı ve işaretle de gösterilir (UI/UX Kuralı 3).
  - `OdevEkleForm` doğrulaması `ErrorProvider` ile satır içinde yapılır (UI/UX Kuralı 5).
  - Gecikmiş bir satıra çift tıklama da bahane penceresini açar: `MessageBox` yerine küçük bir panel ya da dialog. Bahane metni + "🎲 Başka bahane" + "Kapat".
  - **Tamamlandı:** `OdevTamamla`, `TamamlaninceYeniSeri` ile seriyi güncelle (`EnIyiSeri` = max), `SeriIslendiIsaretle`. Kutlama: formun üstünde 1,5 sn boyunca Timer ile aşağı düşen renkli 🎉/⭐ etiketleri, sonra kaldırılır. Seri arttıysa başlıkta "🔥 {n}'li seri!" gösterilir.
  - Her değişiklikten sonra listeyi yenile ve `((MasaustuForm)MdiParent).OdevleriKontrolEt()` çağır.
  - Üstte küçük bir bilgi satırı: "🔥 Seri: 3 · En iyi: 7".
- [ ] **Adım 4:** Masaüstündeki Ödevler ikonunu ve Başlat menüsünü bu forma bağla.
- [ ] **Adım 5:** Elle kontrol: ödev ekle/düzenle/sil; renkler (yarın, 2 gün sonra, 5 gün sonra, geçmiş); filtreler; tamamla → kutlama + seri +1; geçmiş ödevde bahane; ders yokken Ekle → uyarı.
- [ ] **Adım 6:** Commit: `Ödevler uygulaması`

---

### Task 9 (Görev 9): Karne Hesaplayıcı

**Dosyalar:**
- Oluştur: `OgrenciOS/Formlar/KarneForm.*`

**Arayüzler:**
- Tüketir: Görev 2 `Hesaplama.*`, Görev 3 ders/not metotları

- [ ] **Adım 1:** Üst giriş alanı (tasarım belgesi 8.4): yazılabilir ders ComboBox'ı, Kredi `NumericUpDown` (1–12), Dönem RadioButton'ları (1/2), Not türü RadioButton'ları (Y1/Y2/P1/P2), Not TextBox'ı, düğmeler 💾 Kaydet / ✏️ Düzenle / 🗑️ Sil / 🌐 e-Okul'u Aç.
  - Kaydet: Ders yoksa `DersEkle` (ad tekrarıysa uyarı), varsa krediyi güncelle. Not kutusu doluysa `NotGecerliMi` → `NotKaydet`. Geçersizse "Not 0 ile 100 arasında bir tam sayı olmalı" uyarısı.
  - Düzenle: Seçili satırın dersi, kredisi ve seçili dönem/türdeki notu kutulara gelir, düğme "Güncelle" olur. Not kutusu boşsa o not silinir (`NotKaydet(..., null)`). Ders adı değiştiyse `DersGuncelle`.
  - Dönem ya da tür RadioButton'u değişince, düzenleme modundaysa kutuya o hücrenin notu gelir.
  - Sil: "{Ad} dersi ve {n} notu kalıcı olarak silinecek. Bu dersin {m} ödevi Çöp Kutusu'na gider." (varsayılan düğme Hayır) → `DersSil`.
  - Geçersiz not ve tekrar eden ders adı `ErrorProvider` ile ilgili kutunun yanında gösterilir, `MessageBox` kullanılmaz.
  - Hiç ders yoksa tablo yerine "Henüz ders yok · Ders adını ve kredisini yazıp 💾 Kaydet'e bas" yazısı.
  - e-Okul: `Process.Start("https://e-okul.meb.gov.tr")`.
- [ ] **Adım 2:** `DataGridView` sütunları: Ders, Kr, D1 Y1, Y2, P1, P2, D1 Ort, D2 Y1, Y2, P1, P2, D2 Ort, Yıl Sonu, Durum. Boş notlar "–". Ortalamalar `Hesaplama.Yaz` ile. Yıl sonu < 50 olan satırda Yıl Sonu hücresi kırmızı + "⚠". Durum sütunu: notu hiç yoksa "Henüz not yok", değilse `GerekenMesaji(GecmekIcinGereken(d))`, boş notu yoksa "Geçti ✅" / "Kaldı ❌".
- [ ] **Adım 3:** Alt özet: "1. Dönem ort. (kredili): …  {BelgeDurumu}", "2. Dönem: …", "Yıl sonu: …". Hedef ComboBox'ı (Teşekkür / Takdir) + Dönem ComboBox'ı → `GerekenMesaji(BelgeIcinGereken(...))`. Takdir hedefi için sonuç > 100 ise, teşekkür için gereken de eklenir: `"💀 İmkânsız. Teşekkür için {x} yeter."`. Sınıf durumu satırı: 🟢 GEÇTİN / 🟡 {n} derste risk var → SORUMLU GEÇERSİN / 🔴 {n} ders → SINIFTA KALIRSIN 💀. Uyarı satırı: "⚠ Takdir/teşekkür için davranış ve devamsızlık şartı da var, program bunu bilemez."
- [ ] **Adım 4:** Elle kontrol: Görev 2'deki örnek veriyi gir → tablo 75,0 / 42,5, kredili 62,0; Takdir → 💀 İmkânsız. Teşekkür için 78,0 yeter; durum 🟡 Sorumlu. Geçersiz notlar reddediliyor. Düzenle ile not silme çalışıyor.
- [ ] **Adım 5:** Commit: `Karne Hesaplayıcı`

---

### Task 10 (Görev 10): Ders Programı ve Not Defteri

**Dosyalar:**
- Oluştur: `OgrenciOS/Formlar/DersProgramiForm.*`, `OgrenciOS/Formlar/NotDefteriForm.*`

- [ ] **Adım 1:** `DersProgramiForm`: PictureBox (Dock=Fill, SizeMode=Zoom). Üstte 📷 Fotoğraf Yükle (`OpenFileDialog`, filtre `*.jpg;*.jpeg;*.png;*.bmp`) ve 🗑️ Fotoğrafı Kaldır (onaylı). Yüklenen dosya `Image.FromFile` → `ResimToByte` → `ResimKaydet("DersProgrami", ...)`. Dosya kilitli kalmasın diye resim kopyalanıp asıl dosya hemen kapatılır. Fotoğraf yoksa ortada "Okulun verdiği ders programının fotoğrafını yükle 📷" etiketi.
- [ ] **Adım 2:** `NotDefteriForm`: Solda ders ListBox'ı (`DersleriGetir`). Ortada seçili dersin notları (ListBox: başlık + tarih). Sağda Başlık TextBox'ı + çok satırlı Metin TextBox'ı. Düğmeler ➕ Yeni / 💾 Kaydet / ✏️ Düzenle / 🗑️ Sil (onaylı). Ders yoksa "Önce Karne'den ders ekle" etiketi.
- [ ] **Adım 3:** Elle kontrol: fotoğraf yükle → programı kapatıp aç → fotoğraf duruyor; kaldır → yazı geri geliyor. Not ekle/düzenle/sil, ders değiştirince listenin değişmesi.
- [ ] **Adım 4:** Commit: `Ders Programı ve Not Defteri`

---

### Task 11 (Görev 11): Ayarlar ve açılışta başlatma

**Dosyalar:**
- Oluştur: `OgrenciOS/BaslangicKaydi.cs`, `OgrenciOS/Formlar/AyarlarForm.*`
- Değiştir: `OgrenciOS/Veritabani.cs` (`OrnekVerileriEkle`, `SeriVeSkorlariSifirla`)
- Test: `OgrenciOS.Testler/DigerTestler.cs`, `VeritabaniTestleri.cs`

**Arayüzler:**
- Üretir:
  - `public static class BaslangicKaydi { string KomutOlustur(string exeYolu) /* "\"{yol}\" --tepsi" */; bool AcikMi(); void Ac(); void Kapat(); }`. Anahtar: `HKCU\Software\Microsoft\Windows\CurrentVersion\Run`, değer adı `"OgrenciOS"`, yol `Application.ExecutablePath`.
  - `Veritabani.OrnekVerileriEkle()`: 4 ders (Matematik 6, Fizik 4, Türk Dili ve Edebiyatı 5, İngilizce 4) ve birkaç not. Ödevler: biri 5 gün sonra, biri bugün 23:59, biri yarın 09:00, biri 1 gün önce (gecikmiş, `SeriIslendi=1` yani seriyi bozmaz). `Seri = 3`, `EnIyiSeri = 5`. Aynı adlı ders zaten varsa o ders atlanır.
  - `Veritabani.SeriVeSkorlariSifirla()`

- [ ] **Adım 1:** Testler:
```csharp
BaslangicKomutu_BoslukluYol_TirnakIcinde:  KomutOlustur(@"C:\Users\Ege\My projects\ÖğrenciOS\OgrenciOS.exe") == "\"C:\\Users\\Ege\\My projects\\ÖğrenciOS\\OgrenciOS.exe\" --tepsi"
OrnekVerileriEkle_IkiKez_DersTekrarlanmaz:  iki kez çağır → DersleriGetir().Count == 4
OrnekVerileriEkle_GecikmisOdevVar:          OdevleriGetir(false) içinde SonTeslim < Now olan ≥ 1
```
Çalıştır → FAIL. Uygula. Çalıştır → PASS.
- [ ] **Adım 2:** `AyarlarForm` (gruplar halinde):
  - **Profil:** Kullanıcı adı TextBox'ı (boş olabilir), avatar seçimi (3–4 hazır ikon arasından RadioButton ya da tıklanabilir PictureBox).
  - **Görünüm:** Duvar kâğıdı renkleri (5–6 hazır renk kutusu) + "🖼️ Kendi resmim" (`OpenFileDialog` → `ResimKaydet("DuvarKagidi")`) + "Resmi kaldır". Tema Açık/Koyu RadioButton'ları.
  - **Hatırlatma:** Akşam hatırlatma saati `DateTimePicker` (`Format=Time`).
  - **Sistem:** ☑ Windows açılınca başlat (`BaslangicKaydi.AcikMi/Ac/Kapat`).
  - **Veri:** 🧪 Örnek verilerle doldur (onaylı), Seri ve skorları sıfırla (onaylı).
  - "Kaydet" → `AyarKaydet`. Ardından masaüstünde `SelamiYenile`, `DuvarKagidiniYenile` ve açık bütün formlarda `Tema.Uygula` çağrılır.
- [ ] **Adım 3:** Elle kontrol: Ad boş → "İyi akşamlar 👋"; ad girince isim görünüyor; duvar kâğıdı resmi kapatıp açınca duruyor; koyu tema bütün açık pencerelere uygulanıyor; başlangıç kutusu işaretlenince `reg query HKCU\Software\Microsoft\Windows\CurrentVersion\Run /v OgrenciOS` tırnaklı yolu gösteriyor, kaldırınca siliniyor.
- [ ] **Adım 4:** Commit: `Ayarlar ve açılışta başlatma`

---

### Task 12 (Görev 12): Pomodoro ve Oyunlar

**Dosyalar:**
- Oluştur: `OgrenciOS/Formlar/PomodoroForm.*`, `OyunlarForm.*`, `KagitTopForm.*`, `HizliIslemForm.*`
- Değiştir: `OgrenciOS/Formlar/MasaustuForm.cs`

**Arayüzler:**
- Üretir (MasaustuForm'da, sayaç pencere kapansa da çalışsın diye):
  - `public enum PomodoroDurumu { Baslamadi, Calisma, Mola, Duraklatildi }`
  - `public PomodoroDurumu Pomodoro; public int KalanSaniye; public void PomodoroBaslat(); public void PomodoroDuraklat(); public void PomodoroSifirla(); public bool OyunlarAcikMi()` (sadece `Mola` iken true)
  - Süreler: çalışma 25 × 60, mola 5 × 60 saniye.

- [ ] **Adım 1:** Masaüstünde 1 saniyelik pomodoro sayacı. Çalışma bitince `SystemSounds.Asterisk` + balon "Mola! 🎮 Oyunlar 5 dakikalığına açıldı." ve Mola'ya geç. Mola bitince açık `KagitTopForm`/`HizliIslemForm`/`OyunlarForm`'lar "Mola bitti! 📚" mesajıyla kapanır, durum `Baslamadi` olur. Görev çubuğunda pomodoro çalışırken "🍅 12:34" etiketi.
- [ ] **Adım 2:** `PomodoroForm`: büyük geri sayım (mm:ss), durum yazısı (Çalışma / Mola), Başlat / Duraklat / Sıfırla. Değerleri masaüstünden okur, kendi Timer'ı sadece ekranı yeniler.
- [ ] **Adım 3:** Oyunlar kilidi: `UygulamaAc` Oyunlar için `OyunlarAcikMi()` false ise açmaz. Çalışmadaysa "Önce çalış 😤 ({mm:ss} kaldı)", başlamadıysa "Oyun oynamak için önce bir pomodoro bitir 🍅" mesajı gösterir.
- [ ] **Adım 4:** `OyunlarForm`: iki büyük kart (Kâğıt Top, Hızlı İşlem), her birinde en yüksek skor ve kalan mola süresi.
- [ ] **Adım 5:** `KagitTopForm`: Panelin altında soldan sağa gidip gelen bir güç çubuğu (Timer, ~20 ms). Sağda bir çöp kutusu ikonu, ortada "isabet bölgesi". Tıklayınca çubuk isabet bölgesindeyse top (PictureBox ya da çizilmiş daire) kutuya doğru kısa bir yay çizerek uçar, +1 puan. Değilse ıska, rastgele komik mesaj ("Hocam görmedi bunu", "Rüzgâr vardı", "Kâğıt bozuktu"). 10 atış, sonunda skor ve rekor (`Skor_KagitTop`).
- [ ] **Adım 6:** `HizliIslemForm`: 30 sn geri sayım. Rastgele soru (toplama 1–50, çarpma 2–12). TextBox + Enter ile cevap verilir. Doğru +1 (yeşil yanıp söner), yanlış kırmızı yanıp söner. Süre bitince skor ve rekor (`Skor_HizliIslem`).
- [ ] **Adım 7:** Elle kontrol:
  - Hızlı test için süreleri geçici olarak 10 sn çalışma ve 20 sn mola yap. Kontrol bitince 25/5'e geri al ve geri aldığını diff'te doğrula.
  - Kontrol edilecekler: kilit mesajları, mola başlayınca oyunların açılması, mola bitince kapanması, rekorların kalıcı olması.
- [ ] **Adım 8:** Commit: `Pomodoro ve oyunlar`

---

### Task 13 (Görev 13): Çöp Kutusu ve şüpheli.exe iskeleti

**Dosyalar:**
- Oluştur: `OgrenciOS/Formlar/CopKutusuForm.*`, `OgrenciOS/Formlar/SupheliForm.*`
- Değiştir: `MasaustuForm.cs` (çöp ikonu boş/dolu)

- [ ] **Adım 1:** `CopKutusuForm`: `OdevleriGetir(true)`, sütunlar Ders, Ödev, Son Teslim, Çöpe Gidiş. Düğmeler ↩️ Geri Al (`OdevGeriAl` false dönerse "Bu ödevin dersi silinmiş, geri alınamaz."), ❌ Kalıcı Sil (onaylı), 🧹 Çöp Kutusu'nu Boşalt (onaylı, "Bu işlem geri alınamaz"). Her işlemden sonra masaüstünde `GorevCubugunuYenile()` (ikon `CoptekiSayi() > 0` ise `ikon_cop_dolu` + sayı).
- [ ] **Adım 2:** `SupheliForm` iskeleti: Siyah arka plan, ortada "☣️ şüpheli.exe" başlığı ve "İçerik yakında... 👀" yazısı, görünür bir "Kapat" düğmesi, `KeyPreview` + Esc ile kapanma. **İçerik Ege ile kararlaştırılmadan doldurulmaz** (tasarım belgesi 8.11).
- [ ] **Adım 3:** Bütün masaüstü ikonlarının ve Başlat menüsü öğelerinin doğru formu açtığını kontrol et ("Yakında" kalmamalı).
- [ ] **Adım 4:** Commit: `Çöp Kutusu ve şüpheli.exe iskeleti`

---

### Task 14 (Görev 14): Son kontrol

- [ ] **Adım 1:** Bütün testleri çalıştır → hepsi PASS. Release derlemesi uyarısız.
- [ ] **Adım 2:** Temiz bir veritabanıyla uçtan uca elle tur: `%AppData%\OgrenciOS\ogrencios.db`'yi yedekle ve sil → programı aç → Ayarlar'dan örnek verileri doldur → bütün uygulamaları sırayla aç → rozet, seri, renkler, bahane, karne, çöp kutusu, tema, tepsi davranışı. Sonra yedeği geri koy.
- [ ] **Adım 3:** Kod okunabilirlik taraması: yorumlar doğal ve kısa mı, süslü ayraç/emoji yorum kalmış mı, Genel Kurallar'daki yasak dil özellikleri kullanılmış mı (`async`, `interface`, `=>` ile uzun LINQ zincirleri)? `grep -rn "async \|interface " OgrenciOS/*.cs OgrenciOS/**/*.cs` boş çıkmalı.
- [ ] **Adım 4:** README'ye "Nasıl çalıştırılır" bölümü ve ekran görüntüleri ekle. Commit: `Son kontroller ve README`. **Push için Ege'ye sor.**
