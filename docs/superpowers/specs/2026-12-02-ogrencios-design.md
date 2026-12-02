# ÖğrenciOS — Tasarım Belgesi

Tarih: 2026-12-02
Durum: Onaylandı (2026-12-02)

İşaretler: **[Ege]** = Ege'nin kararı · **[Öneri]** = asistanın önerisi, Ege itiraz etmedi · **[Yapımcı]** = yapımcıya bırakıldı

---

## 1. Amaç ve neden

ÖğrenciOS, bir lise öğrencisi (Ege) için yapılan bir okul projesidir. .NET Framework ile yazılan bir WinForms uygulamasıdır. Program açılınca kendi masaüstü, görev çubuğu ve Başlat menüsü olan sahte bir "işletim sistemi" görünür. Her "program" ayrı bir formdur ve hepsi öğrenciye gerçekten yarar.

**Asıl sorun ödevleri unutmak.** Bu yüzden merkezdeki ve en özenli uygulama **Ödevler**'dir. Diğer uygulamalar daha sadedir ve onun etrafında durur.

Proje hocaya ve bir sınıf arkadaşına gösterilecek. Ege, **kodu satır satır açıklayabilmek zorunda.** [Ege]

## 2. Hedefler

1. Ödevleri unutmamak: ödev girilir, zamanında hatırlatılır, renkle aciliyeti gösterilir.
2. Windows açılınca kendiliğinden başlar, sistem tepsisinde (saatin yanında) bekler, ödev yaklaşınca balon bildirimi gösterir. [Ege]
3. Lise notlarını tutar: ortalama, takdir/teşekkür ve "kaç almam lazım" hesabı, sınıf geçme durumu. [Ege]
4. Eğlenceli ve komik olur: bahane jeneratörü, seri sayacı, mini oyunlar, şüpheli.exe.
5. Çok sayıda form kullanır (yaklaşık 14 form). [Ege]
6. "Basit ama üzerinde uğraşılmış" görünür: tutarlı renkler, özenli küçük ayrıntılar. [Ege]

## 3. Hedef olmayanlar

- İnternet bağlantısı, sunucu, online skor tablosu, hesap/şifre sistemi yok. **Tamamen offline.** [Ege] (Tek istisna: Karne'deki "e-Okul'u Aç" düğmesi varsayılan tarayıcıda e-Okul sayfasını açar. Program e-Okul'a bağlanmaz, not çekmez.) [Ege]
- Ders programını tablo olarak tutmak, ders saatinde bildirim göndermek, masaüstünde "Şu an: Matematik" göstermek yok. Ders programı sadece fotoğraf. [Ege]
- Giriş ekranı yok. [Ege]
- Birden fazla kullanıcı yok.
- Gerçek dosya/sistem işlemi yapan "virüs" davranışı yok.

## 4. Anti-hedefler (çalışsa bile başarısızlık sayılır)

- **Over-engineered görünmesi.** Ortalama düzeyde .NET bilen bir öğrencinin yazacağı gibi durmalı. Katmanlı mimari, interface, dependency injection, repository pattern, async/await, karmaşık LINQ zincirleri, generic yardımcı sınıflar, reflection yok. [Ege + Öneri]
- **Ege'nin açıklayamayacağı kod.** Her metodun üstünde kısa bir Türkçe açıklama satırı olmalı. Bir şeyin nerede yapıldığı belli olmalı: her form kendi işini kendi `.cs` dosyasında yapar. [Ege + Öneri]
- **Zararlı ya da korkutucu davranış.** şüpheli.exe dahil hiçbir şey dosya silmez, gerçek sistemi değiştirmez (açılışta başlat kaydı dışında) ve kapatılamaz pencere açmaz.
- **Rahatsız edici bildirimler.** Hatırlatmalar en sık saatte bir gelebilir, aynı hatırlatma iki kez gösterilmez.
- **Veri kaybı.** Program kapatılıp açıldığında notlar, ödevler, fotoğraflar ve ayarlar aynen durmalı.

## 5. Kısıtlar

- C#, WinForms, .NET Framework 4.8, Visual Studio. [Öneri]
- Arayüz Türkçe. [Öneri]
- Veritabanı: **SQLite**, tek dosya `%AppData%\OgrenciOS\ogrencios.db`. Ödevler, notlar, dersler, ders programı fotoğrafı, duvar kâğıdı, ayarlar ve skorlar hep burada. [Ege: SQLite; Öneri: her şeyi SQLite'a koymak. Önceden konuşulan XML fikri bırakıldı.]
- Tek NuGet paketi: `System.Data.SQLite` (veya `System.Data.SQLite.Core`). Başka paket yok. [Öneri]
- Resimler (ders programı fotoğrafı, özel duvar kâğıdı) veritabanında `BLOB` olarak saklanır. [Ege]
- Program Ege'nin kendi bilgisayarında çalıştırılır ve orada gösterilir. Taşınabilir paketleme gerekmez. [Ege]
- Kaynak kod GitHub'da bir repoda tutulur. [Ege]

## 6. Değerlendirilen yaklaşımlar

| | Yaklaşım | Artısı | Eksisi | Karar |
|---|---|---|---|---|
| **A** | **MDI:** Masaüstü tek bir ana form (MDI parent), uygulamalar onun içinde MDI child olarak açılır. Görev çubuğu açık pencereleri listeler. Pencere başlıkları klasik Windows görünümünde. | WinForms'un hazır özelliği, az kod, "işletim sistemi içinde pencereler" hissi kendiliğinden geliyor. Orta seviyeye uygun. | Pencere çerçeveleri klasik görünür. | ✅ **Seçildi** [Ege] |
| B | Bağımsız pencereler + elle çizilmiş özel pencere çerçevesi | Daha "gerçek OS" görünümü | Çok fazla kod, orta seviyenin üstünde görünür, açıklaması zor | ❌ |
| C | İki ayrı program (tepsi servisi + masaüstü uygulaması) | Arka plan işi ayrılmış olur | Gereksiz karmaşık, iki proje arası iletişim gerekir | ❌ |

## 7. Genel akış

```
Windows açılır
  → (HKCU\...\Run kaydı varsa) ÖğrenciOS başlar
  → Açılış (boot) ekranı: logo + dolan yükleme çubuğu, ~2-3 sn
  → Masaüstü (MDI parent) açılır + tepsi simgesi belirir
  → "Bugün teslim: N ödev" balonu (varsa)

Masaüstünün X'ine basılınca → program kapanmaz, masaüstü gizlenir, tepside bekler. [Ege]
Tepsi simgesine çift tıklama → masaüstü geri gelir.
Tepsi sağ tık menüsü → "Aç", "Çıkış". Sadece "Çıkış" programı gerçekten kapatır.
Başlat menüsünde de "Kapat" seçeneği olur: masaüstünü tepsiye gönderir. [Öneri]
```

Windows ile otomatik başlatıldığında açılış ekranı gösterilmez, program doğrudan tepside başlar. Böylece bilgisayar açılırken ekrana bir pencere fırlamaz. Elle açıldığında açılış ekranı ve masaüstü gösterilir. [Öneri — Run kaydına bir argüman eklenerek ayırt edilir, örn. `--tepsi`]

## 8. Formlar

Toplam yaklaşık 14 form:

| # | Form | Tür |
|---|---|---|
| 1 | `AcilisForm` — açılış ekranı | Normal form (kenarlıksız) |
| 2 | `MasaustuForm` — masaüstü | MDI parent |
| 3 | `OdevlerForm` — Ödevler | MDI child |
| 4 | `OdevEkleForm` — ödev ekle/düzenle | Dialog (ShowDialog) |
| 5 | `KarneForm` — Karne Hesaplayıcı | MDI child |
| 6 | `DersProgramiForm` — ders programı fotoğrafı | MDI child |
| 7 | `PomodoroForm` | MDI child |
| 8 | `NotDefteriForm` | MDI child |
| 9 | `OyunlarForm` — oyun seçme ekranı | MDI child |
| 10 | `KagitTopForm` — oyun 1 | MDI child |
| 11 | `HizliIslemForm` — oyun 2 | MDI child |
| 12 | `AyarlarForm` | MDI child |
| 13 | `CopKutusuForm` | MDI child |
| 14 | `SupheliForm` — şüpheli.exe | MDI child veya tam ekran (içeriğe göre) |

### 8.1 Masaüstü (MasaustuForm)

- Arka plan: duvar kâğıdı (Ayarlar'dan).
- Sol üstte ikonlar: Ödevler, Karne, Ders Programı, Pomodoro, Not Defteri, Oyunlar, Ayarlar, şüpheli.exe, Çöp Kutusu. Çift tıklayınca ilgili uygulama açılır.
- Üst köşede selam: *"Günaydın / İyi akşamlar, {kullanıcı adı} 👋"* (saate göre). Kullanıcı adı **zorunlu değil**. Girilmemişse sadece *"İyi akşamlar 👋"* yazar. [Ege]
- Alt tarafta **görev çubuğu** (bir `Panel`, Dock = Bottom):
  - **Başlat** düğmesi → bir `ContextMenuStrip` açılır: bütün uygulamalar + Kapat.
  - Açık MDI child'lar için birer düğme. Tıklayınca o pencere öne gelir.
  - Ödevler ikonu üstünde **kırmızı sayı rozeti**: bugün teslim olan ve gecikmiş, tamamlanmamış ödev sayısı. 0 ise görünmez.
  - **🔥 seri** göstergesi (örn. "🔥 5").
  - Sağda saat ve tarih (Timer ile her saniye güncellenir).
- Aynı uygulama ikinci kez açılmak istenirse yeni pencere açılmaz, var olan öne getirilir. [Öneri]

### 8.2 Ödevler (OdevlerForm + OdevEkleForm) — MERKEZ

**Ödev alanları:** ders (Karne'deki ders listesinden), açıklama, son teslim tarihi + saati, zorluk (Kolay/Orta/Zor), hatırlatma tipi, tamamlandı mı, tamamlanma zamanı, çöpte mi, çöpe gönderilme zamanı.

**Liste (`DataGridView` veya `ListView`):** her satır kalan süreye göre renklenir: [Öneri — eşikler]
- 🟢 Yeşil: 3 günden fazla var
- 🟠 Turuncu: 1–3 gün var
- 🔴 Kırmızı: 24 saatten az var
- ⚪ Gri + üstü çizili: süresi geçmiş, tamamlanmamış
- ✅ Tamamlananlar: soluk yeşil, başında ✔

**Kalan süre** sütunu: "2 gün 4 saat", "3 saat", "1 gün gecikti" gibi.

**Filtre:** Tümü / Bekleyen / Tamamlanan / Geciken + ders filtresi (ComboBox). [Öneri]

**Düğmeler:** ➕ Ekle · ✏️ Düzenle · 🗑️ Sil · ✔ Tamamlandı. Düzenle ve Sil, seçili satıra göre çalışır. Sil onay ister ve ödevi **Çöp Kutusu'na** gönderir. [Ege + Öneri]

**Tamamlandı:** işaretlenince küçük bir kutlama animasyonu (örn. formun üstünde 1–2 saniye uçuşan renkli konfeti/emoji, Timer ile). [Yapımcı — animasyonun biçimi]

**Seri sayacı:** son teslimden önce tamamlanan her ödev seriyi 1 artırır. Bir ödevin son teslimi tamamlanmadan geçerse ya da geç tamamlanırsa seri 0 olur ve *"🔥 söndü"* mesajı bir kez gösterilir. Seri ve en iyi seri veritabanında saklanır. [Öneri — kural]

**Bahane jeneratörü:** gecikmiş ödeve tıklanınca (veya "🙈 Bahane Bul" düğmesiyle) hocaya söylenecek komik bir bahane rastgele seçilip gösterilir. En az ~20 bahane kod içinde bir listede tutulur. Bahanede ders adı geçebilir (örn. *"Hocam {ders} defterimi kedim yedi, şu an veterinerde"*). "Başka bahane" düğmesi yenisini getirir. [Yapımcı — bahanelerin metni]

**Otomatik temizlik:** Son teslim tarihinden **3 gün** sonra hem gecikmiş hem tamamlanmış ödevler otomatik olarak **Çöp Kutusu'na** gider (silinmez). [Ege] Kontrol program açılışında ve hatırlatma Timer'ı her çalıştığında yapılır.

**Ödev ekleme ekranı:**
```
Ders:        [Matematik ▼]
Açıklama:    [....................]
Son teslim:  [05.12.2026 ▼]  Saat: [09:00 ▼]
Zorluk:      ○ Kolay  ◉ Orta  ○ Zor
── Hatırlatma ──
◉ Teslimden önceki akşam (Ayarlar'daki saatte, varsayılan 20:00)
○ Her gün saat [20:00]'de
○ Her [2 ▲▼] saatte bir   (en az 1, en çok 24)
○ Hatırlatma yok
[💾 Kaydet] [İptal]
```
Henüz hiç ders yoksa ders ComboBox'ı boştur ve *"Önce Karne'den ders ekle"* uyarısı çıkar. [Öneri]

### 8.3 Bildirimler (tepsi)

- `NotifyIcon` + `ShowBalloonTip`. [Öneri]
- Bir `Timer` dakikada bir çalışır ve tamamlanmamış, çöpte olmayan, son teslimi geçmemiş ödevleri kontrol eder.
- Hatırlatma tipleri:
  - **Önceki akşam:** son teslimden önceki gün, Ayarlar'daki saatte (varsayılan 20:00) bir kez: *"🔔 Yarın teslim: Matematik – Türev çalışma kâğıdı"*. [Ege]
  - **Her gün saat X'te:** son teslime kadar her gün o saatte bir kez.
  - **Her N saatte bir:** son hatırlatmadan N saat geçtiyse.
  - **Yok.**
- "En sık saatte bir" sınırı **her ödev için ayrı** geçerlidir. Her ödevin kendi "son hatırlatma zamanı" vardır. [Öneri]
- **Sessiz saatler 23:00–08:00:** Bu saatlerde balon gösterilmez. Bu arada kaçan hatırlatma 08:00'den sonra bir kez gösterilir. [Öneri]
- Son teslim geçince ya da ödev tamamlanınca hatırlatmalar durur.
- Her ödevin "son hatırlatma zamanı" veritabanında tutulur. Böylece program yeniden açılınca aynı hatırlatma tekrar gösterilmez.
- Bilgisayar hatırlatma saatinde kapalıysa: program açıldığında, kaçan hatırlatma (son teslim henüz geçmediyse) **bir kez** gösterilir. [Öneri]
- Açılışta: bugün teslim olan ödev varsa *"📅 Bugün teslim: N ödev"* balonu. [Ege]
- Aynı anda birden çok hatırlatma varsa tek balonda birleştirilir (örn. *"Yarın teslim: 2 ödev — Matematik, Fizik"*). [Öneri]

### 8.4 Karne Hesaplayıcı (KarneForm)

Türkiye'de lise not sistemine (MEB) göre çalışır. [Ege]

**Dersler:** ders adı + kredi (haftalık ders saati). Bu liste uygulamanın **tek ders listesidir**: Ödevler ve Not Defteri de buradan okur. [Ege: kredi; Öneri: tek liste]

**Notlar:** her ders için her dönemde 4 not: **Y1, Y2** (yazılı) ve **P1, P2** (performans). Toplam 8 not. [Ege]

**Giriş alanı:**
```
Ders: [Matematik ▼]  Kredi: [6]   Dönem: ◉ 1. Dönem ○ 2. Dönem
Hangi not?  ◉ Y1  ○ Y2  ○ P1  ○ P2     Notun: [60]
[💾 Kaydet] [✏️ Düzenle] [🗑️ Sil]                [🌐 e-Okul'u Aç]
```
- Dönem ve not türü **RadioButton** ile seçilir. [Ege]
- Ders ComboBox'ı yazılabilir: yeni bir ad yazılırsa yeni ders olarak eklenir. [Öneri]
- Not 0–100 arası olmalıdır, kontrol edilir.
- **Düzenle:** tablodan satır seçilir → bilgileri üste gelir → "Kaydet" düğmesi "Güncelle" olur. Tek bir notu silmek için kutusunu boşaltıp güncellemek yeterli. [Öneri]
- **Sil:** seçili ders ve bütün notları silinir, önce onay sorulur (*"Matematik ve bütün notları silinsin mi?"*). Bu dersin ödevleri varsa onlar da Çöp Kutusu'na gider. [Öneri — ödevlere ne olacağı]
- **e-Okul'u Aç:** `Process.Start("https://e-okul.meb.gov.tr")`. [Ege]

**Tablo:**
```
              ── 1. Dönem ──        ── 2. Dönem ──
Ders     Kr  Y1  Y2  P1  P2  Ort   Y1  Y2  P1  P2  Ort  Yıl Sonu
Matematik 6  60  –   90  –   75,0  –   –   –   –   –    75,0
Fizik     4  45  40  –   –   42,5  –   –   –   –   –    42,5 ⚠
```
Altında:
```
1. Dönem ort. (kredili): 62,0    2. Dönem: –    Yıl sonu: 62,0
Hedef: [Takdir ▼]  Dönem: [1. Dönem ▼]  ➜ Kalan notlardan ortalama 97 lazım
Durum: 🟡 1 derste risk var → SORUMLU GEÇERSİN
⚠ Takdir/teşekkür için davranış ve devamsızlık şartı da var, program bunu bilemez.
```

**Hesap kuralları:**
- **Boş not = 0 değildir.** [Ege] Ortalama sadece girilmiş notlardan hesaplanır. Hiç not yoksa "–" yazılır.
- **Dönem ortalaması** (bir ders) = o dönemde girilmiş notların aritmetik ortalaması.
- **Yıl sonu** (bir ders) = iki dönem ortalamasının ortalaması. Sadece bir dönemde not varsa, o dönemin ortalaması.
- **Kredili ortalama** (dönem veya yıl sonu) = Σ(kredi × ders ortalaması) / Σ(kredi). Ortalaması "–" olan dersler hesaba katılmaz.
- **Teşekkür:** dönem kredili ortalaması 70,00–84,99. **Takdir:** 85,00 ve üstü. Yuvarlama yok. (Kaynak: MEB Ortaöğretim Kurumları Yönetmeliği ve haber kaynakları, Aralık 2026 itibarıyla.)
- **Dersten geçme:** yıl sonu ≥ 50. ("2. dönem ≥ 70" kuralı tek kaynakta geçtiği için kullanılmadı.) [Öneri]
- **Sınıf durumu** (yıl sonu < 50 olan ders sayısı): 0 → 🟢 GEÇTİN · 1–3 → 🟡 SORUMLU GEÇERSİN · 4 ve üstü → 🔴 SINIFTA KALIRSIN. [Ege]

**"Kaç almam lazım?" hesabı:** [Ege: olsun; Öneri: yöntem]

Varsayım: kalan (boş) bütün notlardan **aynı** puan alınırsa, en az kaç gerekir? Her dönem 4 not olduğu için, boş notlar hesaba katılınca bir dönem ortalaması = (notların toplamı) / 4.

- **Hedef = Geçmek (bir ders):** yıl sonu ≥ 50 için, o dersin 8 notunda:
  `x = (50 × 8 − girilmiş notların toplamı) / boş not sayısı`
  Bu her ders için tablodaki "Durum" sütununda gösterilir. [Öneri]
- **Hedef = Teşekkür / Takdir (seçilen dönem, bütün dersler):**
  `x = (H × 4 × Σkredi − Σ(kredi_i × o dönem girilmiş notlar toplamı_i)) / Σ(kredi_i × o dönem boş not sayısı_i)`
  (H = 70 veya 85. Σ, listedeki **bütün dersler** üzerinden alınır. O dönemde hiç notu olmayan ders 4 boş not olarak hesaba girer. Böylece "kalan her şeyden x alırsan" cümlesi gerçekten doğru olur.) [Öneri]
- Hiç notu olmayan bir dersin "Durum" sütununda *"Henüz not yok"* yazar. [Öneri]
- Sonuç:
  - x ≤ 0 → ✅ *"Garanti! Sıfır alsan bile tutuyor."*
  - 0 < x ≤ 100 → 🎯 *"Kalan notlardan ortalama {x} lazım."*
  - x > 100 → 💀 *"İmkânsız."* + bir alt hedefi öner (takdir imkânsızsa teşekkür için gerekeni göster).
  - Boş not yoksa → sadece mevcut durum gösterilir.
- Gösterim: virgülden sonra 1 hane, gereken not yukarı yuvarlanır. [Öneri]

### 8.5 Ders Programı (DersProgramiForm)

- Sadece fotoğraf. [Ege]
- `PictureBox` (SizeMode = Zoom) + **📷 Fotoğraf Yükle** (`OpenFileDialog`, jpg/png) + **🗑️ Fotoğrafı Kaldır** (onaylı).
- Fotoğraf veritabanında BLOB olarak saklanır, program yeniden açılınca geri gelir. [Ege]
- Fotoğraf yoksa ortada *"Okulun verdiği ders programının fotoğrafını yükle 📷"* yazısı.
- Tek fotoğraf. Yeni yüklenen eskisinin yerine geçer. [Öneri]

### 8.6 Pomodoro (PomodoroForm)

- 25 dk çalışma / 5 dk mola. Büyük geri sayım yazısı + Başlat / Duraklat / Sıfırla. [Öneri]
- Çalışma bitince ses + balon: *"Mola! 🎮 Oyunlar 5 dakikalığına açıldı."*
- **Oyunlar kilidi:** Oyunlar sadece mola sırasında açılabilir. Çalışma sırasında açılmak istenirse: *"Önce çalış 😤 (14:32 kaldı)"*. Pomodoro hiç başlatılmadıysa da Oyunlar kilitlidir: *"Oyun oynamak için önce bir pomodoro bitir 🍅"*. [Öneri]
- Mola biterken açık oyun pencereleri *"Mola bitti!"* mesajıyla kapanır. [Öneri]
- Pomodoro penceresi kapatılsa bile sayaç masaüstü formunda çalışmaya devam eder (görev çubuğunda 🍅 12:34). [Öneri]

### 8.7 Not Defteri (NotDefteriForm)

- Solda ders listesi (Karne'den), sağda o dersin notları (başlık + metin).
- ➕ Yeni · 💾 Kaydet · ✏️ Düzenle · 🗑️ Sil (onaylı, doğrudan silinir — Çöp Kutusu sadece ödevler için). [Öneri]

### 8.8 Oyunlar (OyunlarForm, KagitTopForm, HizliIslemForm)

İki özgün mini oyun. [Öneri]
- **Kâğıt Top:** buruşturulmuş ödev kâğıdını çöp kutusuna at. Bir güç çubuğu gidip gelir, doğru anda tıklanırsa top kutuya girer. Her isabet +1, ıska *"Hocam görmedi bunu"* gibi komik mesaj. 10 atış, skor.
- **Hızlı İşlem:** 30 saniyede olabildiğince çok toplama/çarpma sorusu. Doğru +1, yanlış 0.
- İki oyunun da **en yüksek skoru** veritabanında saklanır.

### 8.9 Ayarlar (AyarlarForm)

- Kullanıcı adı (isteğe bağlı, boş bırakılabilir) [Ege] + avatar (hazır birkaç resim arasından). [Öneri]
- **🧪 Örnek verilerle doldur** düğmesi (onaylı): birkaç ders ve not, bir yaklaşan, bir bugün teslim ve bir gecikmiş ödev, 🔥 3'lü seri ekler. Sunumda bahane jeneratörü ve renkler hemen gösterilebilsin diye. [Öneri]
- Duvar kâğıdı: hazır birkaç renk/degrade **veya** kendi resmi (veritabanına BLOB olarak). [Öneri]
- Tema: Açık / Koyu (formların arka plan ve yazı renkleri). [Öneri]
- Akşam hatırlatma saati (varsayılan 20:00). [Öneri]
- ☑ Windows açılınca başlat → `HKCU\Software\Microsoft\Windows\CurrentVersion\Run` kaydını ekler/siler. [Öneri]
- Seri ve skorları sıfırla (onaylı). [Öneri]

### 8.10 Çöp Kutusu (CopKutusuForm)

- Sadece çöpe gitmiş **ödevleri** listeler (ders, açıklama, son teslim, çöpe gidiş tarihi).
- ↩️ Geri Al (ödev listesine döner; süresi çoktan geçtiyse tekrar 3 gün sayılmaya başlar) · ❌ Kalıcı Sil (onaylı) · 🧹 Çöp Kutusu'nu Boşalt (onaylı). [Öneri]
- Masaüstü ikonu çöp boşsa 🗑️, doluysa 🗑️ + sayı.

### 8.11 şüpheli.exe (SupheliForm)

- **İçerik sonra belirlenecek.** [Ege: "sonra düşünelim"] Değerlendirilen fikirler: (1) Öğrenci Antivirüsü — sahte tarama, "YarınYaparım.exe", gerçek gecikmiş ödev sayısı, fareden kaçan "Karantinaya Al" düğmesi; (2) Mavi ekran parodisi; (3) "Ödev Yapay Zekâsı". "Ödevleriniz şifrelendi" fikri çok klasik bulunduğu için elendi.
- Sabit kurallar: tamamen zararsız, hiçbir dosyaya dokunmaz, her zaman kapatılabilir (Esc veya görünür bir düğme), en fazla ~15 saniye sürer.
- Plan, bu formu içerik kararından bağımsız iskelet olarak kurabilir. İçerik, kodlamaya gelmeden Ege ile kararlaştırılır.

## 9. Veri (SQLite)

Önerilen tablolar [Öneri — alan adları yapımcıya]:

- `Dersler` (Id, Ad, Kredi)
- `Notlar` (Id, DersId, Donem 1/2, Tur 'Y1'/'Y2'/'P1'/'P2', Puan) — her (DersId, Donem, Tur) için en fazla bir satır
- `Odevler` (Id, DersId, Aciklama, SonTeslim, Zorluk, HatirlatmaTipi, HatirlatmaSaati, HatirlatmaAraligiSaat, SonHatirlatma, Tamamlandi, TamamlanmaZamani, Copte, CopeGidisZamani)
- `DefterNotlari` (Id, DersId, Baslik, Metin, Tarih)
- `Ayarlar` (Anahtar, Deger) — kullanıcı adı, avatar, tema, hatırlatma saati, seri, en iyi seri, skorlar…
- `Resimler` (Anahtar, Veri BLOB) — 'DersProgrami', 'DuvarKagidi'

Bütün SQL işleri tek bir `Veritabani` sınıfında, parametreli düz SQL (`SQLiteCommand` + `@parametre`) ile yapılır. Veritabanı dosyası ve tablolar yoksa ilk açılışta oluşturulur. [Öneri]

## 10. Kod düzeni

[Öneri — Ege'nin kodu açıklayabilmesi için]
- Tek proje, tek klasör. Formlar + birkaç model sınıfı (`Ders`, `Not`, `Odev`, `DefterNotu`) + `Veritabani` + belki `Renkler` (ortak palet) ve `Hesaplama` (Karne formülleri, açıklaması kolay olsun diye ayrı).
- Form tasarımları Visual Studio Designer ile yapılır.
- Her metodun üstünde 1 satır Türkçe yorum.
- Dil özellikleri: sınıflar, listeler, `foreach`, `if`, basit LINQ (`Where`, `OrderBy`) kabul. Async, interface, event aggregator, generic sınıflar yok.

## 11. Görünüm ("basit ama emek verilmiş")

[Öneri]
- Tek bir renk paleti (ör. koyu lacivert görev çubuğu, beyaz/açık gri pencere içleri, vurgu rengi turuncu) bütün formlarda.
- Tek yazı tipi (Segoe UI), başlıklar kalın ve büyük.
- `FlatStyle.Flat` düğmeler, fareyle üstüne gelince renk değişimi.
- **İkonlar:** WinForms'un standart kontrolleri emojiyi siyah-beyaz çizer, bazıları kutu olarak da görünebilir. Bu yüzden masaüstü ikonları, görev çubuğu ve tepsi simgesi için **renkli küçük PNG ikonlar** proje kaynaklarına (`Properties.Resources`) eklenir. Bu, ekstra kod gerektirmez. Metin içindeki emojiler (🔥, ✅ gibi) siyah-beyaz görünebilir, bu kabul edilir. Ödev aciliyeti emojiyle değil, satırın arka plan rengiyle gösterilir. [Öneri]
- Açılış ekranında logo + dolan yükleme çubuğu + komik yükleme yazıları (*"Bahaneler yükleniyor..."*, *"Motivasyon aranıyor..."*).

## 12. Yapımcıya bırakılanlar

- Formların tam yerleşimi, boyutları, renk kodları.
- Bahane metinleri, komik mesajlar, açılış ekranı yazıları.
- Kutlama animasyonunun biçimi.
- Oyunların ayrıntılı oynanışı (süre, hız, puanlama).
- Tablo/alan adları, model sınıflarının ayrıntısı.
- Çoklu açılmayı engelleme (örn. `Mutex`): ikinci kez başlatılınca var olan program öne gelir ya da sessizce kapanır.
- Ses (Pomodoro bitişi için `SystemSounds` yeterli).

## 13. Açık konular

- şüpheli.exe'nin içeriği (bkz. 8.11).
