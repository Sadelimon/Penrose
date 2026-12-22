# Penrose: Film ve Dizi Takip Uygulaması

> DevExpress WinForms ile geliştirilmiş; dizileri bölüm bölüm takip eden ve kullanıcının zevkine göre öneri sunan masaüstü uygulaması.

![Ana sayfa](docs/ekran-goruntuleri/02-ana-sayfa.png)

# İÇİNDEKİLER

1. [GİRİŞ](#1-giriş)
2. [ÇÖZÜMLEME](#2-çözümleme)
3. [TASARIM](#3-tasarım)
4. [KODLAMA](#4-kodlama)
5. [DOĞRULAMA VE GEÇERLEME](#5-doğrulama-ve-geçerleme)
6. [SONUÇ](#6-sonuç)
7. [KAYNAKLAR](#7-kaynaklar)
8. [KURULUM VE ÇALIŞTIRMA](#8-kurulum-ve-çalıştırma)

---

# 1. GİRİŞ

## 1.1. Projenin Tanıtılması
**Penrose**, film ve dizi izleyenler için bir Windows masaüstü uygulamasıdır. Kullanıcı hesabıyla giriş yapılır. Trend ve popüler yapımlar keşfedilir, filmler ve diziler kişisel listelere eklenir. Diziler **bölüm bölüm** takip edilir: hangi bölümün izlendiği, sıradaki bölüm ve ilerleme yüzdesi her an görülür. Uygulama ayrıca kullanıcının puanlarına, favorilerine ve izlediklerine göre **kişisel öneriler** sunar. Takip edilen dizilerde yeni bölüm yayınlandığında bildirim gösterir.

Arayüz baştan sona **DevExpress WinForms 26.2** bileşenleriyle kuruldu. Tema koyu ve modern. Ana renk *phthalo yeşili* (`#123524`), vurgu rengi altın, "izlendi" rengi nane yeşili.

## 1.2. Projenin Amacı
- Dağınık içerik bilgisini (özet, oyuncular, yayın platformları, bölüm listeleri) tek ekranda toplamak.
- "Hangi bölümde kalmıştım?" sorusunu tek tıklık **✓ İzledim** akışıyla ortadan kaldırmak.
- Kullanıcının kendi zevkinden yola çıkan, **gerekçesini söyleyen** öneriler sunmak ("Dark'ı sevdiğin için").
- Nesne Tabanlı Programlama ilkelerini (soyutlama, kalıtım, çok biçimlilik, kapsülleme, arayüzler) gerçek bir ürün üzerinde uygulamak.

## 1.3. Projenin Kapsamı

### 1.3.1. Projede Yapılanlar
| Özellik | Açıklama |
|---|---|
| Çok kullanıcılı hesap | Firebase Authentication ile kayıt ve giriş, "Beni hatırla" (oturum DPAPI ile şifreli saklanır), çıkış |
| Ana sayfa | 7 saniyede bir dönen vitrin, "İzlemeye Devam Et" kartları, "Senin İçin" sırası, "Bu Hafta" yayın listesi |
| Keşfet | Metin araması, tip/tür/yıl filtreleri, 400 ms gecikmeli arama, sayfalama |
| Detay | Arka plan görseli, poster, platform logoları (TR), durum/favori/puan, oyuncular, benzer yapımlar |
| Bölüm ızgarası | Sezon sezon kareler; sağ tık menüsü: İzledim, İzlemedim, Buraya kadar izledim, Sezonu bitir |
| Takip | İzleniyor / İzlenecek / Bitti / Bırakıldı sekmeleri, yeni bölümü olan diziler önde |
| Listeler | İzlenecekler, Favoriler, İzlenenler poster ızgaraları |
| Senin İçin | İçerik tabanlı öneri motoru, gerekçeli kartlar, film/dizi filtresi |
| Takvim | Önümüzdeki 60 günün bölüm ve vizyon tarihleri (Ay ve Ajanda görünümü) |
| Bildirimler | Açılışta yeni bölüm kontrolü, sağ altta bildirim, menüde sayaç |
| Profil | Toplam izleme süresi, izlenen bölüm ve film sayısı, ortalama puan, tür dağılımı ve aylık izleme grafikleri |
| Demo kipi | `--demo` parametresiyle Firebase olmadan örnek kütüphaneyle çalışma (sunum yedeği) |

### 1.3.2. Geliştirilmesi Planlanan Özellikler
- Kullanıcıların birbirini takip etmesi ve listelerini paylaşması
- Bölümlere yorum ve not ekleme
- Çevrimdışı önbellekten kütüphane gösterimi
- Windows bildirim merkezi (toast) entegrasyonu

## 1.4. Kullanılan Teknolojiler

### 1.4.1. Arka Uç
- **C# 14 / .NET 10**
- **Firebase Authentication** (e-posta/şifre, REST)
- **Firebase Realtime Database** (REST, kullanıcı başına kurallar)
- **System.Text.Json**, `HttpClient` / `SocketsHttpHandler`
- **Microsoft.Extensions.DependencyInjection**
- **DPAPI** (`ProtectedData`): oturum dosyasını kullanıcıya özel şifreleme

### 1.4.2. Arayüz
- **DevExpress WinForms 26.2**: `FluentDesignForm`, `AccordionControl`, `NavigationFrame`, `TabPane`, `SchedulerControl`, `ChartControl`, `AlertControl`, `SplashScreenManager`, `RatingControl`, `CheckedComboBoxEdit`, `RadioGroup`, `SpinEdit`, `ComboBoxEdit`, `CheckButton`, `PopupMenu`/`BarManager`, `XtraScrollableControl`, `XtraMessageBox`
- WXI "Darkness" teması, SVG paleti kodla Penrose renklerine çevrildi
- Bütün formlar ve sayfalar Visual Studio / DevExpress tasarımcısında açılır (`*.Designer.cs`): `GirisForm.cs` gibi bir dosyaya çift tıkla
- GDI+ ile özel çizilmiş kontroller: poster kartı, vitrin, bölüm ızgarası, devam kartı, istatistik kutusu

### 1.4.3. Entegrasyonlar
- **TMDB API**: yapım bilgileri, görseller, sezonlar, oyuncular, öneriler, Türkiye yayın platformları (`tr-TR`, özet yoksa `en-US` yedek)
- **DNS-over-HTTPS** (Cloudflare 1.1.1.1 → Google 8.8.8.8 → sistem DNS): TMDB'nin DNS düzeyinde engellendiği ağlarda bağlantı yalnızca TMDB alan adları için uygulama içinde çözülür

---

# 2. ÇÖZÜMLEME

## 2.1. Mevcut Çözümlerin Eksiklikleri ve Bizim Farkımız
Önceki sürüm (WPF) yapımları listeliyor, ama dizileri bölüm düzeyinde takip etmiyordu. Öneri sunmuyordu ve yeni bölümleri haber vermiyordu. Web tabanlı takip siteleri ise reklamlı ve yavaş, Türkçe destekleri de sınırlı. Penrose'un farkları:
- **Bölüm düzeyinde takip** ve tek tıkla "sıradaki bölümü izledim"
- **Gerekçeli öneri**: önerinin hangi yapımdan geldiği yazılır
- **Türkçe içerik ve Türkiye platformları** (Netflix, Disney+, HBO Max…)
- DNS engeline dayanıklı bağlantı

## 2.2. Arayüz Gerekliliği

### 2.2.1. Neden DevExpress WinForms?
- Takvim (`SchedulerControl`), grafik (`ChartControl`) ve bildirim (`AlertControl`) gibi hazır kurumsal bileşenler
- `FluentDesignForm` ve `AccordionControl` ile modern, Windows 11 görünümlü kabuk
- SVG tabanlı tema paleti: tek noktadan bütün uygulamanın renklerini değiştirme
- WinForms'un olgun ve hızlı çizim modeli: binlerce bölüm karesi takılmadan çizilir

### 2.2.2. Arayüz Tasarım İlkeleri
- **Tutarlı renk dili**: altın = birincil eylem/vurgu, nane = izlendi/ilerleme, phthalo = zemin
- **Bir bakışta durum**: ızgarada izlenen (nane), sıradaki (altın çerçeve), yayınlanmamış (soluk) bölümler ayrışır
- **Boş durumlar**: her liste boşken ne yapılacağını söyler ve ilgili sayfaya düğme sunar
- **Hata dili Türkçe**: ağ, kimlik ve veritabanı hataları kullanıcıya anlaşılır cümlelerle gösterilir

## 2.3. Sistemin Kullanıcıları
Tek tür kullanıcı vardır: hesap açan izleyici. Her kullanıcının verisi Firebase kurallarıyla yalnızca kendisine açıktır (`auth.uid === $uid`).

## 2.4. İşlevsel İhtiyaçlar

### 2.4.1. Kullanıcı Yönetimi
Kayıt (görünen ad, e-posta, şifre doğrulaması), giriş, "Beni hatırla", süresi dolan kimlik belirtecinin otomatik yenilenmesi, çıkış.

### 2.4.2. Medya Görüntüleme ve Keşif
Trendler, arama, filtreli keşif, detay, oyuncular, benzer yapımlar, platformlar, sezon ve bölüm bilgileri.

### 2.4.3. Liste ve Takip Yönetimi
Durum (İzlenecek/İzleniyor/Bitti/Bırakıldı/İzlendi), favori, 10 üzerinden puan, bölüm işaretleme, ilerleme, yeni bölüm tespiti, takvim, istatistikler.

---

# 3. TASARIM

## 3.1. Sistem Tasarımı: Proje Mimarisi

### 3.1.1. Katmanlı Mimari
Çözüm (`Penrose.slnx`) dört projeden oluşur:

| Proje | Sorumluluk | Bağımlılık |
|---|---|---|
| `Penrose.Core` | Modeller, iş kuralları (ilerleme, öneri motoru, yeni bölüm tespiti, istatistik), servis arayüzleri | Yok (saf .NET) |
| `Penrose.Data` | TMDB, Firebase Auth/DB istemcileri, DoH çözücü, takip/öneri/yeni bölüm servisleri, demo verisi | Core |
| `Penrose.WinForms` | DevExpress arayüzü: formlar, sayfalar, özel kontroller, tema | Core, Data |
| `Penrose.Tests` | xUnit birim testleri (sahte HTTP, sahte zaman) | Core, Data |

### 3.1.2. Neden Bu Mimari?
- İş kuralları (örneğin "sıradaki bölüm hangisi?") arayüzden bağımsızdır ve **ağ olmadan test edilebilir**.
- Servisler arayüz (`ITmdbService`, `IAuthService`, `IUserDataService`) üzerinden kullanılır. Böylece testlerde sahteleri, demo kipinde bellek içi uygulamalar takılır.
- Bağımlılık enjeksiyonu sayesinde sayfalar ihtiyaç duydukları servisleri yapıcıda alır.

## 3.2. Veri Tasarımı

### 3.2.1. Veritabanı Mimarisi
Firebase Realtime Database, JSON ağacı olarak tutulur. Her kullanıcı yalnızca kendi düğümüne erişir (`firebase.rules.json`).

### 3.2.2. Düğüm Listesi
| Yol | İçerik |
|---|---|
| `users/{uid}/profile` | e-posta, görünen ad |
| `users/{uid}/library/{movie\|tv}_{id}` | durum, puan, favori, başlık, poster, türler, süre, eklenme/güncellenme zamanı |
| `users/{uid}/episodes/tv_{id}` | `{ "s3_e6": izlenme zamanı (ms) }` |
| `users/{uid}/meta/lastNewEpisodeCheck` | son yeni bölüm kontrolü (ms) |

## 3.3. UML Diyagramları

### 3.3.1. Mimari Diyagram
```mermaid
flowchart LR
    subgraph WinForms["Penrose.WinForms (DevExpress)"]
        AF[AnaForm<br/>FluentDesignForm] --> NAV[Navigasyon<br/>NavigationFrame]
        NAV --> P1[AnaSayfa] & P2[KesfetSayfasi] & P3[DetaySayfasi] & P4[TakipSayfasi]
        NAV --> P5[SeninIcinSayfasi] & P6[TakvimSayfasi] & P7[ProfilSayfasi] & P8[ListelerSayfasi]
        UD[UygulamaDurumu]
    end
    subgraph Data["Penrose.Data"]
        TS[TmdbService] --> DOH[DohResolver]
        FA[FirebaseAuthService] --> DP[DpapiSessionStore]
        FU[FirebaseUserDataService]
        TK[TakipServisi] & OS[OneriServisi] & YB[YeniBolumServisi]
    end
    subgraph Core["Penrose.Core"]
        M[Modeller<br/>Yapim · Film · Dizi]
        IH[IlerlemeHesaplayici] & OM[OneriMotoru] & YT[YeniBolumTespiti] & PI[ProfilIstatistikleri]
    end
    WinForms --> Data --> Core
    TS -->|HTTPS| TMDB[(TMDB API)]
    FA -->|REST| FBA[(Firebase Auth)]
    FU -->|REST| FBD[(Realtime DB)]
```

### 3.3.2. Sınıf Diyagramı
```mermaid
classDiagram
    class Yapim {
        <<abstract>>
        +int TmdbId
        +string Baslik
        +string Ozet
        +double TmdbPuani
        +DateOnly? Tarih
        +MedyaTipi Tip*
        +string SureMetni*
        +string Anahtar
        +string Yil
    }
    class Film {
        +int? SureDakika
        +Tip = Film
        +SureMetni "2 sa 28 dk"
    }
    class Dizi {
        +IReadOnlyList~Sezon~ Sezonlar
        +int SezonSayisi
        +string YayinDurumu
        +bool BittiMi
        +Tip = Dizi
        +SureMetni "3 sezon · 26 bölüm"
    }
    class Sezon {
        <<record>>
        +int No
        +IReadOnlyList~Bolum~ Bolumler
    }
    class Bolum {
        <<record>>
        +int SezonNo
        +int No
        +DateOnly? YayinTarihi
        +bool YayinlandiMi(bugun)
        +BolumAnahtari Anahtar
    }
    class KutuphaneKaydi {
        +IzlemeDurumu? Durum
        +int? Puan
        +bool Favori
        +Yapim YapimOlustur()
        +Olustur(Yapim, ms)$
    }
    class ITmdbService {
        <<interface>>
        +TrendlerAsync()
        +AraAsync()
        +DetayAsync()
        +DiziTumSezonlarAsync()
    }
    class IUserDataService {
        <<interface>>
        +KutuphaneAsync()
        +KaydetAsync()
        +BolumleriIsaretleAsync()
    }
    class IAuthService {
        <<interface>>
        +GirisAsync()
        +KayitAsync()
        +GecerliTokenAsync()
    }
    Yapim <|-- Film
    Yapim <|-- Dizi
    Dizi "1" *-- "*" Sezon
    Sezon "1" *-- "*" Bolum
    ITmdbService <|.. TmdbService
    IUserDataService <|.. FirebaseUserDataService
    IUserDataService <|.. BellekUserDataService
    IAuthService <|.. FirebaseAuthService
    IAuthService <|.. DemoAuthService
    KutuphaneKaydi ..> Yapim
```

---

# 4. KODLAMA

## 4.1. Programlama Dili: Neden C#?
C# hem nesne tabanlı programlamanın bütün araçlarını (soyut sınıf, kalıtım, arayüz, kapsülleme) hem de modern dil özelliklerini (record, desen eşleme, `async/await`, koleksiyon ifadeleri) sunar. DevExpress WinForms bileşenleri de .NET için yazılmıştır.

**Projede NTP ilkeleri:**
| İlke | Örnek |
|---|---|
| Soyutlama | `Yapim` soyut sınıfı; `Tip` ve `SureMetni` soyut üyeler |
| Kalıtım | `Film : Yapim`, `Dizi : Yapim`; `SayfaTemeli : XtraUserControl` → tüm sayfalar |
| Çok biçimlilik | `SureMetni` filmde "2 sa 28 dk", dizide "3 sezon · 26 bölüm"; `ISayfa.YukleAsync` her sayfada farklı |
| Kapsülleme | `UygulamaDurumu` kütüphaneyi yalnızca okunur dışa verir, değişikliği metotlarla yapar |
| Arayüzler | `ITmdbService`, `IAuthService`, `IUserDataService`, `ISessionStore`; Firebase / bellek / sahte uygulamalar |
| Değer nesneleri | `BolumAnahtari` (`IComparable`), `Sezon`, `Bolum`, `Oneri` kayıtları (record) |

## 4.2. Modüller

### 4.2.1. Arayüz Modülü (`Penrose.WinForms`)
- `Formlar/`: `GirisForm`, `KayitForm`, `AcilisEkrani` (SplashScreen), `AnaForm` (FluentDesignForm + AccordionControl hamburger menü + AlertControl)
- `Sayfalar/`: `AnaSayfa`, `KesfetSayfasi`, `DetaySayfasi`, `TakipSayfasi` (TabPane), `ListelerSayfasi`, `SeninIcinSayfasi`, `TakvimSayfasi` (SchedulerControl), `ProfilSayfasi` (ChartControl)
- `Kontroller/`: `PosterKart`, `PosterSirasi`, `PosterIzgarasi`, `VitrinKontrolu`, `DevamKarti`, `BolumIzgarasi`, `Detay/DetayBasligi`, `Detay/BolumPaneli`, `Detay/OyuncuSirasi`, `BosDurum`
- `Altyapi/`: `Navigasyon` (sayfa geçişi ve geri geçmişi), `UygulamaDurumu`, `GorselYukleyici` (disk ve bellek önbelleği), `TakipIslemleri`
- `Tema/`: `PenroseTheme` (palet, yazı tipleri, DevExpress SVG paleti), `Ikonlar` (SVG)

### 4.2.2. İş Kuralları Modülü (`Penrose.Core`)
- `IlerlemeHesaplayici`: izlenen/yayınlanan/toplam, sıradaki bölüm, "buraya kadar" (öncesini işaretler, sonrasını kaldırır), "sezonu bitir"
- `OneriMotoru`: skor = 2 × tohum katkısı + 1 × tür benzerliği + 0,5 × kalite; tohumlar puanı 7 ve üzeri olanlar ya da favoriler
- `YeniBolumTespiti`: son kontrolden beri çıkan izlenmemiş bölümler (ilk açılışta son 7 gün), 60 günlük yaklaşanlar
- `ProfilIstatistikleri`, `SureBicimi`, `TurkceEk` ("Dark'ı sevdiğin için" gibi Türkçe ek uyumu)

### 4.2.3. Servis Modülü (`Penrose.Data`)
- `TmdbService`: 10 dakikalık bellek önbelleği, dizilerde tüm sezonların kadrosu (`aggregate_credits`)
- `DohResolver` ve `HttpClientFabrikasi`: yalnızca TMDB alan adları için DNS-over-HTTPS
- `FirebaseAuthService`: giriş/kayıt, belirteç yenileme (5 dk pay), `DpapiSessionStore`
- `FirebaseUserDataService`: 401'de bir kez belirteç yenileyip yeniden deneme; Türkçe hata çevirisi
- `TakipServisi`, `OneriServisi` (30 dk önbellek, kütüphane değişince yenilenir), `YeniBolumServisi`
- `Demo/`: `BellekUserDataService`, `DemoAuthService`

## 4.3. Kod Stilleri
- Türkçe alan adları ve Türkçe XML açıklamaları; `PascalCase` tipler/üyeler, `_camelCase` alanlar
- `Nullable` açık; derleme, DevExpress lisans uyarısı (`DX1000`) dışında uyarısız
- Ağ işlemleri `async/await`; arayüzü kilitleyen çağrı yok, eş zamanlı istekler `SemaphoreSlim` ile en çok 4
- API anahtarları depoda değil: `appsettings.json` git dışında, örneği `appsettings.example.json`

---

# 5. DOĞRULAMA VE GEÇERLEME

## 5.1. Birim Testleri (xUnit)
`dotnet test Penrose.slnx --filter "Kategori!=Canli"` → **123 test, hepsi başarılı.** Canlı TMDB testleri (`Kategori=Canli`, 2 test) ağ gerektirir.

| Test sınıfı | Ne doğrulanıyor |
|---|---|
| `IlerlemeTests` | yüzde, sıradaki bölüm, özel bölümlerin (0. sezon) hariç tutulması, buraya kadar, sezonu bitir |
| `BolumAnahtariTests` | `s3_e6` biçimi, çözümleme, sıralama |
| `OneriMotoruTests` | tohum seçimi, skor ağırlıkları, kütüphanedekilerin elenmesi, popüler yedek, Türkçe gerekçe |
| `YeniBolumTests`, `YeniBolumServisiTests` | yeni bölüm penceresi, yalnız izlenen diziler, kontrol zamanının yazılması, yaklaşanlar |
| `IstatistikTests`, `SureBicimiTests` | süre hesabı, tür payları, aylık dağılım, "3 gün 4 sa" |
| `TmdbServiceTests`, `TmdbDiziKadrosuTests` | eşleme, kişi sonuçlarının atılması, önbellek, İngilizce özet yedeği, hata mesajı, dizi kadrosu |
| `DohResolverTests` | Cloudflare → Google → sistem sırası, CNAME zinciri |
| `FirebaseAuthServiceTests`, `DpapiSessionStoreTests`, `FirebaseHataTests` | giriş/kayıt, belirteç yenileme, oturum saklama, Türkçe hata |
| `FirebaseUserDataServiceTests`, `FirebaseYollariTests` | yollar, 401'de yeniden deneme, 423 "veritabanı devre dışı" mesajı |
| `TakipServisiTests`, `ListeVeOneriTests`, `OneriServisiTests` | dizi+izleme birleştirme, sıradakini işaretleme, öneri servisi önbelleği |
| `AyarlarTests`, `BellekUserDataServiceTests`, `Demo*Tests` | ayar doğrulama, bellek içi veri, demo verisi |

## 5.2. Manuel Test Senaryoları
| # | Senaryo | Beklenen | Durum |
|---|---|---|---|
| 1 | Uygulamayı aç | Açılış ekranı → giriş formu (koyu yeşil tema) | ✅ |
| 2 | `--demo` ile aç | Ana sayfa: vitrin, devam kartları, öneriler | ✅ |
| 3 | Yeni bölümü olan diziyi takip et ve aç | Sağ altta bildirim, menüde sayaç, kartta YENİ rozeti | ✅ (demo) |
| 4 | Üst kutuda "dark" ara | Keşfet'te karışık film/dizi sonuçları | ✅ |
| 5 | Bir dizinin detayını aç | Başlık, platform, ızgara, bölüm paneli, oyuncular, benzerler | ✅ |
| 6 | Takip / Listeler / Senin İçin / Takvim / Profil | Her sayfa veriyle dolar, boşsa yönlendirici mesaj | ✅ (demo) |
| 7 | Kayıt → giriş → bölüm işaretle → çıkış → yeniden aç | Veriler Firebase'de kalıcı, "Beni hatırla" ile doğrudan giriş | ✅ (gerçek Firebase, servis katmanından) |
| 8 | Başka bir kullanıcının verisini okumayı/yazmayı dene | Firebase kuralları reddeder (401) | ✅ |

## 5.3. Ekran Görüntüleri
| | |
|---|---|
| ![Giriş](docs/ekran-goruntuleri/01-giris.png) | ![Keşfet](docs/ekran-goruntuleri/03-kesfet.png) |
| ![Dizi detayı](docs/ekran-goruntuleri/04-dizi-detay.png) | ![Oyuncular ve benzerler](docs/ekran-goruntuleri/05-oyuncular-benzerler.png) |
| ![Takip](docs/ekran-goruntuleri/06-takip.png) | ![Senin İçin](docs/ekran-goruntuleri/07-senin-icin.png) |
| ![Takvim](docs/ekran-goruntuleri/08-takvim.png) | ![Profil](docs/ekran-goruntuleri/09-profil.png) |

---

# 6. SONUÇ

## 6.1. Genel Değerlendirme
Penrose, önceki WPF sürümünün keşif ve liste özelliklerini koruyor ve üzerine bölüm düzeyinde takip, gerekçeli öneri, yeni bölüm bildirimi, takvim ve istatistik ekliyor. Arayüz tamamen DevExpress WinForms'a taşındı. İş kuralları arayüzden ayrıldı ve 123 birim testiyle güvence altına alındı.

## 6.2. Kısıtlar ve Eksiklikler
- DevExpress lisansı deneme sürümünde. Açılışta DevExpress tanıtım penceresi ve derlemede `DX1000` uyarısı çıkar.
- Bildirimler uygulama açıkken çalışır (arka plan servisi yok).

## 6.3. Gelecek Planları
- Arkadaş takibi ve liste paylaşımı
- Bölüm notları ve yorumlar
- Windows bildirim merkezi entegrasyonu
- Kütüphanenin çevrimdışı önbellekten açılması

---

# 7. KAYNAKLAR
- DevExpress WinForms Belgeleri: <https://docs.devexpress.com/WindowsForms/>
- TMDB API: <https://developer.themoviedb.org/docs>
- Firebase Authentication REST API: <https://firebase.google.com/docs/reference/rest/auth>
- Firebase Realtime Database REST API: <https://firebase.google.com/docs/database/rest/start>
- RFC 8484, DNS Queries over HTTPS: <https://www.rfc-editor.org/rfc/rfc8484>
- Microsoft .NET Belgeleri: <https://learn.microsoft.com/dotnet/>

Bu ürün TMDB API'sini kullanır ancak TMDB tarafından onaylanmamış veya sertifikalandırılmamıştır.

---

# 8. KURULUM VE ÇALIŞTIRMA

**Gereksinimler:** Windows 10/11, .NET 10 SDK, DevExpress WinForms 26.2 (NuGet kaynağı tanımlı olmalı).

1. `appsettings.example.json` dosyasını `appsettings.json` olarak kopyalayın, TMDB API anahtarını ve Firebase bilgilerini (API anahtarı, veritabanı adresi) yazın. Bu dosya git'e eklenmez.
2. Firebase konsolunda **Authentication → E-posta/Şifre** yöntemini açın, **Realtime Database**'i etkinleştirin ve **Rules** sekmesine `firebase.rules.json` içeriğini yapıştırın.
3. Derleyip çalıştırın:
   ```powershell
   dotnet run --project src/Penrose.WinForms
   ```
4. Firebase olmadan denemek ya da sunum yapmak için demo kipi:
   ```powershell
   dotnet run --project src/Penrose.WinForms -- --demo
   ```
   Belirli bir sayfayla açmak için `--sayfa=Takvim`, `--sayfa=Kesfet:dark` ya da `--detay=tv_70523` eklenebilir.
5. Testler:
   ```powershell
   dotnet test Penrose.slnx --filter "Kategori!=Canli"
   ```
6. Kurulum dosyası (`PenroseKurulum.exe`) üretmek için:
   ```powershell
   powershell -ExecutionPolicy Bypass -File kurulum/olustur.ps1
   ```
   Çıktı `publish\` klasörüne yazılır. `appsettings.json` kurulumun içine girdiği için dosyayı herkese açık bir yere koymayın.
