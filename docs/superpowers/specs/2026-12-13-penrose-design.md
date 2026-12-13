# Penrose — Tasarım Dokümanı

Tarih: 2026-12-13 · Sunum: 2026-12-21

## 1. Amaç ve neden

Penrose; film ve dizileri **bölüm bölüm** takip eden, kullanıcıya yeni çıkanları ve beğenebileceği yapımları gerekçeleriyle öneren, DevExpress ile tasarlanmış koyu temalı bir Windows Forms uygulamasıdır.

İki hedefi aynı anda taşır:

- **Ders projesi (NTP):** Katmanlı mimari, kalıtım (`Yapim → Film / Dizi`), arayüz üzerinden bağımlılık (`ITmdbService`, `IUserDataService`, `IAuthService`), kapsülleme ve test edilebilir iş mantığı hocaya gösterilebilir olmalı.
- **Gerçek kullanım:** Gerçek veri (TMDB), gerçek hesaplar (Firebase), birden fazla kullanıcı.

Önceki WPF sürümü (`D:\proje\Penrose`) temel alınır. Oradan TMDB servis mantığı, Firebase giriş/kayıt akışı, platform ("nerede izlenir") ve profil istatistikleri fikirleri taşınır. Eksikleri giderilir: bölüm takibi yok, film ve dizi tek sınıfta, öneri motoru tek türe bakıyor, anahtarlar koda gömülü.

## 2. Hedefler / Hedef dışı / Anti-hedefler

**Hedefler**

- Çok kullanıcılı giriş ve kayıt (Firebase Authentication, e-posta ve şifre)
- Film ve dizi keşfi: trend, en iyiler, arama, tür/yıl/tip filtresi
- Detay sayfası: arka plan görseli, poster, özet, oyuncular, Türkiye'deki platformlar, kullanıcı puanı (1–10), listeye ekleme
- Dizilerde bölüm bölüm takip: bölüm ızgarası, tek bölüm işaretleme, "buraya kadar izledim", sezonu bitirme, ilerleme yüzdesi, sıradaki bölüm
- Durumlar: diziler için izleniyor / bitti / bırakıldı / izlenecek; filmler için izlenecek / izlendi. Bunlara ek olarak favori.
- Gerekçeli kişisel öneriler (film ve dizi)
- Yeni bölüm bildirimi ve yaklaşan bölümler takvimi
- Profil istatistikleri (grafikler)

**Hedef dışı:** logo (şimdilik geçici bir logo kullanılır), arkadaş ekleme ve sosyal özellikler, çevrimdışı mod, fragman oynatma.

**Anti-hedefler**

- API anahtarlarının GitHub'a gitmesi
- Arayüz kodunun Firebase veya TMDB detaylarını bilmesi
- Arayüzün ağ çağrıları sırasında donması
- Standart gri bir "DevExpress demo" görünümü

## 3. Kısıtlar

- .NET 10 (SDK 10.0.302), DevExpress 25.2.3 (yerel NuGet kaynağı `D:\Devexpress\System\Components\Packages`, lisans kurulu)
- **TMDB DNS engeli:** Bu ağda `api.themoviedb.org` adresi `127.0.0.1`'e çözülüyor, gerçek IP ile HTTP 200 dönüyor. Uygulama TMDB ve `image.tmdb.org` adlarını kendisi **DNS-over-HTTPS** ile çözer (Cloudflare `https://1.1.1.1/dns-query`, yedek olarak `https://8.8.8.8/resolve`). Bunu `SocketsHttpHandler.ConnectCallback` ile yapar, sonuçlar TTL süresince önbellekte tutulur. DoH başarısız olursa sistem DNS'i denenir. Böylece sunum bilgisayarında ayar gerekmez.
- **Firebase Realtime Database** devre dışı (HTTP 423). Kullanıcı konsoldan yeniden açacak, Auth anahtarı geçerli. Veritabanı gerektirmeyen işler bu sırada ilerler.
- Teslim 21 Aralık. Hedef 2–3 günde çalışan, eksiksiz bir uygulama.

## 4. Yaklaşımlar

| Yaklaşım | Artı | Eksi |
|---|---|---|
| **A. Firebase + TMDB, katmanlı 4 proje (seçildi)** | Gerçek hesaplar, her bilgisayardan erişim, eski kodun yeniden kullanımı, ders için net katmanlar | İnternet gerekir, Firebase yeniden açılmalı |
| B. Yerel SQLite + TMDB | Çevrimdışı çalışır, SQL ilişkileri gösterilebilir | Hesaplar tek bilgisayara bağlı kalır, giriş sistemi sıfırdan yazılır |
| C. Tek proje, katmansız | Hızlı başlar | Ders açısından zayıf, test edilemez |

Kullanıcı **A**'yı seçti. Veri erişimi `IUserDataService` arayüzünün arkasında olduğu için ileride SQLite'a geçiş tek bir sınıf yazmak demektir.

## 5. Mimari

```
Penrose.slnx
├─ src/Penrose.Core       (net10.0)          Modeller, arayüzler, öneri motoru, ilerleme hesapları — UI/ağ bağımlılığı yok
├─ src/Penrose.Data       (net10.0)          TmdbService, FirebaseAuthService, FirebaseUserDataService, DoH resolver, ayarlar
├─ src/Penrose.WinForms   (net10.0-windows)  DevExpress arayüzü, tema, ekranlar, özel kontroller
└─ tests/Penrose.Tests    (net10.0)          xUnit: öneri motoru, ilerleme/sıradaki bölüm, yeni bölüm tespiti, Firebase anahtar eşlemesi
```

- JSON için `System.Text.Json`, HTTP için `HttpClient` (RestSharp ve Newtonsoft kaldırılır).
- Uygulama içi bağımlılıklar `Microsoft.Extensions.DependencyInjection` ile, açılışta kurulur.
- Ayarlar `appsettings.json` dosyasında (`Tmdb:ApiKey`, `Firebase:ApiKey`, `Firebase:DatabaseUrl`). Dosya `.gitignore` ile dışarıda tutulur, repoya `appsettings.example.json` girer. Uygulama ayar dosyasını bulamazsa anlaşılır bir hata ekranı gösterir.
- Görsel önbelleği `%LOCALAPPDATA%\Penrose\cache`. TMDB yanıtları bellekte kısa süreli önbelleğe alınır.

### 5.1 Core modeli

- `abstract class Yapim`: `TmdbId`, `Baslik`, `OrijinalBaslik`, `Ozet`, `PosterYolu`, `ArkaPlanYolu`, `TmdbPuani`, `Turler`, `Tarih`, `abstract MedyaTipi Tip`, `abstract string SureMetni`
- `Film : Yapim`: `SureDakika`
- `Dizi : Yapim`: `Sezonlar`, `ToplamBolum`, `YayinDurumu`, `SonrakiBolum`, `SonYayinlananBolum`
- `Sezon` (`No`, `Ad`, `Bolumler`) ve `Bolum` (`SezonNo`, `No`, `Ad`, `Ozet`, `YayinTarihi`, `SureDakika`, `TmdbPuani`, `Yayinlandi`)
- `KutuphaneKaydi`: kullanıcının bir yapımla ilişkisi. `Durum`, `Puan?`, `Favori`, `EklenmeTarihi`, `GuncellenmeTarihi`, ve listeleri hızlı çizebilmek için önbellekte tutulan `Baslik`, `PosterYolu`, `TurIdleri`.
- `IzlemeDurumu` enum: `Izlenecek`, `Izleniyor`, `Bitti`, `Birakildi`, `Izlendi` (filmler için)
- `DiziIlerlemesi` (hesaplanan): izlenen ve yayınlanmış bölüm sayısı, yüzde, sıradaki bölüm. 0. sezon (özel bölümler) hesaba katılmaz.
- `Oneri`: `Yapim`, `Skor`, `Gerekce` (örn. "Breaking Bad'i sevdiğin için")

### 5.2 Firebase veri yapısı

```
users/{uid}/profile          { email, displayName, createdAt }
users/{uid}/library/{tip}_{tmdbId}
                             { tmdbId, tip: "movie"|"tv", durum, puan, favori, eklenme, guncellenme,
                               baslik, posterYolu, turIdleri[] }
users/{uid}/episodes/{tvId}/s{sezon}/e{bolum}   = izlenme zamanı (unix ms)
users/{uid}/meta/lastNewEpisodeCheck            = unix ms
```

Güvenlik kuralları `firebase.rules.json` olarak repoda tutulur:

```json
{ "rules": { "users": { "$uid": { ".read": "auth != null && auth.uid === $uid",
                                  ".write": "auth != null && auth.uid === $uid" } } } }
```

### 5.3 Kimlik doğrulama

- Firebase Identity Toolkit REST API: `signUp`, `signInWithPassword`, token yenileme (`securetoken.googleapis.com`).
- "Beni hatırla" seçilirse refresh token, DPAPI (`ProtectedData`, CurrentUser kapsamında) ile şifrelenip `%APPDATA%\Penrose\session.bin` dosyasına yazılır.
- ID token süresi dolmadan önce otomatik yenilenir.
- Firebase hata kodları (`EMAIL_EXISTS`, `INVALID_LOGIN_CREDENTIALS`, `WEAK_PASSWORD`…) Türkçe mesajlara çevrilir.

### 5.4 TMDB servisi

- Dil `tr-TR`. Özeti boş gelen kayıtlar için `en-US` ile yeniden istenir (eski projedeki davranış).
- Kullanılan uçlar: trending (movie, tv), top_rated, popular, search/multi, discover (tür, yıl), movie ve tv detay (`append_to_response=credits,watch/providers,recommendations,similar`), tv sezon detayı, genre listeleri.
- Platform bilgisi için `TR` bölgesi kullanılır.

### 5.5 Öneri motoru (Core içinde, saf ve test edilebilir)

1. **Tohumlar:** puanı 7 ve üzeri olanlar ile favoriler. Bunlar yoksa izlenen ve izlenmekte olanlar. Puan ve yakınlığa göre en fazla 8 tohum seçilir.
2. **Adaylar:** her tohumun TMDB `recommendations` ve `similar` listeleri.
3. **Tür profili:** kütüphanedeki türlerin, puanla ağırlıklandırılmış frekansı.
4. **Skor:** tohumdan gelme sayısı × tohum puanı ağırlığı + tür profiline uyum + TMDB puanı ve popülerlik katkısı. Kütüphanede zaten bulunanlar ve "bırakıldı" olanlara benzerler cezalandırılır ya da elenir.
5. **Gerekçe:** en çok katkı veren tohum ("X'i sevdiğin için") ya da baskın tür ("Gizem türünü sevdiğin için").
6. **Soğuk başlangıç** (kütüphane boşsa): trend ve en iyiler karışımı, gerekçesi "Şu sıralar popüler".

Ağ çağrıları ayrı tutulur: motor, aday listelerini girdi olarak alır.

### 5.6 Yeni bölüm ve takvim

- Açılışta "izleniyor" durumundaki her dizinin TMDB detayından `last_episode_to_air` ve `next_episode_to_air` alınır.
- **Yeni bölüm:** yayınlanmış, izlenmemiş ve yayın tarihi `lastNewEpisodeCheck` değerinden sonra olan bölümler. Bunlar için `AlertControl` bildirimi gösterilir, menüdeki "Takip Ettiklerim" rozeti güncellenir. Kontrol bitince `lastNewEpisodeCheck` güncellenir. İlk çalıştırmada (değer yoksa) son 7 gün esas alınır, böylece bildirim yağmuru olmaz.
- **Takvim:** takip edilen dizilerin yaklaşan bölümleri (yayınlanmamış, önümüzdeki 60 gün) ve izlenecek listesindeki filmlerin vizyon tarihleri, `SchedulerControl` içinde gösterilir.

## 6. Arayüz (DevExpress)

### 6.1 Tema

- Koyu DevExpress skin (WXI, karanlık palet), özel SVG paleti ve renk ayarlarıyla yeşile çekilir.
- **Palet:**

  | Kullanım | Renk |
  |---|---|
  | Zemin | `#0A1711` |
  | Ana renk (phthalo) | `#123524` |
  | Yüzey | `#1A4632` |
  | Çizgi | `#22573E` |
  | Metin | `#E8F1EB` |
  | İkincil metin | `#8FAA9B` |
  | Vurgu (altın) | `#D9A94E` |
  | İlerleme (nane) | `#4CC38A` |

- Yazı tipi Segoe UI. Başlıklar Segoe UI Semibold.
- Renk ve yazı tipleri tek bir `PenroseTheme` sınıfında toplanır.

### 6.2 Ekranlar

| Ekran | DevExpress bileşenleri | İçerik |
|---|---|---|
| Açılış | `SplashScreenManager` | Logo, yükleniyor, oturum kontrolü |
| Giriş / Kayıt | `XtraForm`, `TextEdit`, `CheckEdit`, `SimpleButton`, `HyperlinkLabelControl` | Arka plan görseli, logo, doğrulama mesajları |
| Ana pencere | `FluentDesignForm`, `AccordionControl`, `NavigationFrame` | Sol menü: Ana Sayfa, Takip Ettiklerim (rozet), Senin İçin, Keşfet, Listelerim, Takvim, Profil, Çıkış. Üst çubukta arama kutusu |
| Ana Sayfa | Özel vitrin kontrolü + `Timer`, kart kontrolleri, `GridControl`+`TileView` | Kayan vitrin (5 trend yapım), "İzlemeye Devam Et" kartları (ilerleme çubuğu, ✓ İzledim), "Senin İçin" sırası (gerekçeli), "Bu Hafta" listesi |
| Keşfet | `SearchControl`, `LookUpEdit` / `CheckedComboBoxEdit` (tür), `SpinEdit` (yıl), `RadioGroup` (film/dizi/hepsi), `GridControl`+`TileView` | Poster ızgarası, sayfalama veya "daha fazla" |
| Detay | `XtraUserControl`, `PictureEdit`, `RatingControl`, `LabelControl`, platform logoları, oyuncu sırası (`TileView`) | Durum açılır menüsü, favori, puan. Dizide **bölüm ızgarası** ve bölüm detay paneli |
| Bölüm ızgarası | Özel çizimli `Control` (GDI+, double-buffered) | Her satır bir sezon, her kare bir bölüm. Yeşil izlendi, altın çerçeve sıradaki, soluk yayınlanmadı. Tıklayınca sağda detay. Sağ tık: "Buraya kadar izledim", "Sezonu bitir", "İzlenmedi yap" |
| Takip Ettiklerim | `GridControl`+`TileView` veya kartlar, durum sekmeleri (`TabPane`) | İzleniyor / Bitti / Bırakıldı / İzlenecek, ilerleme, yeni bölüm rozeti |
| Listelerim | `TabPane` + poster ızgarası | İzlenecekler, Favoriler, İzlenenler |
| Senin İçin | Poster ızgarası + gerekçe etiketleri, "Yenile" | Öneri motoru çıktısı |
| Takvim | `SchedulerControl` (ay görünümü ve ajanda) | Yaklaşan bölümler ve vizyon tarihleri |
| Profil | `ChartControl` (pasta: türler, çubuk: aylık izleme), istatistik kutuları | Toplam izleme süresi, bölüm/film sayısı, en sevilen türler, ortalama puan |
| Bildirim | `AlertControl` | "Dizi X — S2B8 yayınlandı" |

Tüm ağ çağrıları `async`. Yükleme sırasında ilgili alanda `ProgressPanel` / `OverlayForm` gösterilir. Hatalar `XtraMessageBox` veya satır içi mesajla verilir.

## 7. Doğrulama

- xUnit testleri: öneri skorlama ve elemeler, gerekçe seçimi, soğuk başlangıç, dizi ilerlemesi ve sıradaki bölüm (0. sezon hariç, yayınlanmamışlar hariç), "buraya kadar izledim" anahtar üretimi, yeni bölüm tespiti, Firebase hata kodu çevirileri.
- Manuel senaryolar (README'deki test tablosu): kayıt, giriş, beni hatırla, arama, listeye ekleme, bölüm işaretleme, ilerleme, öneriler, takvim, bildirim.
- Her aşamada `dotnet build` ve testler geçmeli, her aşama ayrı commit olarak GitHub'a gönderilir.

## 8. Teslim

- README, eski raporun bölüm yapısıyla yeni projeye göre yeniden yazılır: Giriş, Çözümleme, Tasarım (mimari ve sınıf diyagramları mermaid ile), Kodlama, Doğrulama, Sonuç.
- `.gitignore`: `bin/`, `obj/`, `.vs/`, `appsettings.json`, `.superpowers/`, `publish/`.

## 9. Uygulayıcıya kalanlar (benim kararlarım)

- Ekran içi boşluklar, kart boyutları, animasyon süreleri
- Önbellek süreleri, sayfa boyutları, öneri skorundaki katsayılar (testlerle sabitlenir)
- Skin seçimi: WXI karanlık temel alınıp özelleştirilir. Görünüm yeterince yeşil olmazsa skin renkleri tamamen `PenroseTheme` ile ezilir.
