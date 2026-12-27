# FIRAT ÜNİVERSİTESİ
**TEKNOLOJİ FAKÜLTESİ — Yazılım Mühendisliği Bölümü**  
**YMH219 – NESNE TABANLI PROGRAMLAMA**  
*Dersi Proje Uygulaması ve Dokümantasyonu*

## Akıllı Kargo ve Teslimat Takip Otomasyonu

- **Geliştiren:** [Öğrenci No] Efe Kaan DURMAZ
- **Proje Yürütücüleri:** Dr. Öğr. Üyesi V. Cem BAYDOĞAN, Arş. Gör. Beyzanur DURMUŞ
- **Tarih:** ARALIK – 2026
- **GitHub Deposu:** https://github.com/Efekaandurmaz/AkilliKargoTakip

---

## ÖNSÖZ VE TEŞEKKÜR

Bu çalışma süresince desteklerini esirgemeyen aileme, arkadaşlarıma ve proje yürütücülerime teşekkür ederim. Projeyi geliştirme aşamasında yararlandığım tüm kaynakları ve araçları kaynaklar ve sonuç bölümünde açıkça belirttiğimi beyan ederim.

**Efe Kaan DURMAZ**

---

## 1. GİRİŞ

### 1.1. Projenin Tanıtılması
**Akıllı Kargo ve Teslimat Takip Otomasyonu**, kargo şube personeli ve operasyon yöneticilerinin günlük gönderi, müşteri, şube ve kurye işlemlerini tek bir masaüstü uygulamasından yönetmesini sağlayan C# (.NET 10) Windows Forms ve DevExpress tabanlı bir yazılımdır. Uygulama, klasik CRUD işlemlerinin yanında otomatik takip numarası üretimi, kargo türüne göre çok biçimli ücretlendirme, hareket geçmişi takibi, PDF rapor/gönderi fişi dışa aktarımı ve Google Gemini API destekli yapay zeka asistanı sunar.

### 1.2. Projenin Amacı
Nesne Tabanlı Programlama dersi kapsamında öğrenilen **kapsülleme, kalıtım, çok biçimlilik, soyut sınıf, arayüz, generic yapılar, koleksiyonlar ve istisna yönetimi** kavramlarını gerçek bir masaüstü otomasyonda bir araya getirmektir. Ayrıca kurulum gerektirmeyen ilişkili bir veritabanı (SQLite + Entity Framework Core), profesyonel bir arayüz kütüphanesi (DevExpress) ve güvenli GitHub sürüm kontrolü pratiğini tek projede uygulamaktır.

### 1.3. Projenin Kapsamı
- Müşteri, Şube, Kurye ve Kargo kayıtları üzerinde tam CRUD (ekle, listele, güncelle, sil) işlemleri.
- `StandartKargo`, `HizliKargo` ve `HassasKargo` türleri için dinamik ücret ve tahmini teslim süresi hesabı.
- Her kargo için zaman damgalı durum ve lokasyon hareket geçmişi (`KargoHareketi`).
- DevExpress `PrintingSystem` ile PDF gönderi fişi, kargo listesi ve risk raporu üretimi.
- Google Gemini API + ağırlıklı risk puanlayıcı ile doğal dille sorgulama, gecikme riski analizi, kargo özeti ve müşteri bilgilendirme mesajı üretimi.

### 1.4. Kullanılan Teknolojiler
| Alan | Teknoloji |
| :--- | :--- |
| Geliştirme Ortamı & Dil | Visual Studio 2026, C#, .NET 10 (`net10.0-windows`), Windows Forms |
| Arayüz & Raporlama | DevExpress WinForms `26.1.5` (`XtraForm`, `GridControl`, `XtraTabControl`, `PrintingSystem`) |
| Veritabanı & ORM | SQLite, Entity Framework Core `10.0.16` |
| Yapay Zeka | Google Gemini API (`gemini-2.5-flash`, `HttpClient` + `x-goog-api-key`) |
| Sürüm Kontrolü | Git & GitHub |
| Kurulum Paketi | `dotnet publish` (Release) + Inno Setup 6 (`AkilliKargoTakip_Setup.exe`) |

---

## 2. PROJE PLANI

### 2.1. Sistemin Kullanıcıları
- **Kargo Şube Personeli / Operasyon Yöneticisi:** Uygulamanın doğrudan kullanıcısıdır. Müşteri, şube ve kurye kayıtlarını yönetir; kargo kabul eder; durum günceller; kurye atar; PDF fiş/rapor alır ve yapay zeka asistanını kullanır.
- *(Gönderici ve Alıcı müşteriler sisteme kayıt edilen `Musteri` varlıklarıdır.)*

### 2.2. GANT İş Akış Diyagramı

| Oturum | Tarih | Modül / İş Paketi | Durum |
| :--- | :--- | :--- | :--- |
| 1 | 20 Aralık 2026 | Proje kurulumu ve `Entities` katmanı (OOP kalıtım yapısı) | Tamamlandı |
| 2 | 21 Aralık 2026 | `Data` katmanı (EF Core SQLite, `.gitignore`, güvenli ayarlar) | Tamamlandı |
| 3 | 22 Aralık 2026 | `Services` katmanı (Generic CRUD, iş mantığı, istatistikler) | Tamamlandı |
| 4 | 23 Aralık 2026 | Yapay Zeka servisi (Gemini API ve risk analizcisi) | Tamamlandı |
| 5 | 24 Aralık 2026 | DevExpress `UI` katmanı (AnaForm ve 5 yönetim/giriş formu) | Tamamlandı |
| 6 | 25 Aralık 2026 | DevExpress PDF rapor/gönderi fişi ve `README.md` | Tamamlandı |
| 7 | 27–29 Aralık 2026 | Release publish, Setup (`.exe`) betiği, yazılı rapor ve sunum | Tamamlandı |

```mermaid
flowchart LR
    A["20 Ara: Entities & OOP"] --> B["21 Ara: Data & SQLite"]
    B --> C["22 Ara: Services & CRUD"]
    C --> D["23 Ara: Gemini AI & Risk"]
    D --> E["24 Ara: DevExpress UI"]
    E --> F["25 Ara: PDF & README"]
    F --> G["27-29 Ara: Setup, Rapor & Sunum"]
```

### 2.3. İşlevsel İhtiyaçlar (Olmazsa Olmazlar)
- Müşteri, şube, kurye ve kargo ekleme, listeleme, arama, güncelleme ve silme.
- İlişkili kaydı bulunan müşteri/şube kayıtlarının silinmesini engelleme.
- Kargo türüne göre ücret ve tahmini teslim süresi hesaplama.
- Her kargo için benzersiz takip numarası (`AKG-YYYYAAGG-XXXXXX`) otomatik üretme.
- Kargo durumu güncellendiğinde `KargoHareketi` kaydını otomatik oluşturma.
- Seçili kargo için PDF gönderi fişi, kargo listesi ve risk raporu PDF çıktısı alma.
- Yapay zeka ile soru-cevap, gecikme riski analizi, kargo özeti ve müşteri mesajı üretimi.

### 2.4. İşlevsel Olmayan İhtiyaçlar (İlave Özellikler)
- **Güvenlik:** API anahtarı ve bağlantı dizesi kod içinde sabit tutulmaz; `.gitignore` ile korunan `appsettings.json` veya ortam değişkeninden okunur.
- **Taşınabilirlik:** SQLite dosya tabanlı veritabanı sayesinde ek sunucu kurulumu gerekmez.
- **Kullanılabilirlik:** DevExpress WXI teması, otomatik sütun boyutlandırma, arama/filtre satırı ve Türkçe uyarı mesajları.
- **Dayanıklılık:** Katmanlı `try/catch` ve property setter doğrulamalarıyla hatalı girişlerde uygulamanın çökmesi engellenir.

### 2.5. UML Diyagramları

#### 2.5.1. Sınıf Diyagramı (Class Diagram)
```mermaid
classDiagram
    class BaseEntity {
        <<abstract>>
        +int Id
        +DateTime OlusturmaTarihi
        +DateTime? GuncellemeTarihi
    }
    class IUcretlendirilebilir {
        <<interface>>
        +UcretHesapla() decimal
        +TahminiTeslimatGunSayisi() int
    }
    class KargoBase {
        <<abstract>>
        +string TakipNo
        +double AgirlikKg
        +double Desi
        +double MesafeKm
        +decimal Ucret
        +KargoDurumu Durum
        +UcretHesapla()* decimal
        +TahminiTeslimatGunSayisi() int
        +DurumGuncelle(KargoDurumu)
    }
    class StandartKargo {
        +bool KapidaOdemeMi
        +UcretHesapla() decimal
    }
    class HizliKargo {
        +int OncelikSeviyesi
        +bool SmsBildirimiAktifMi
        +UcretHesapla() decimal
    }
    class HassasKargo {
        +decimal SigortaBedeli
        +bool OzelAmbalajGerekliMi
        +string KirilganlikNotu
        +UcretHesapla() decimal
    }
    class Musteri {
        +string AdSoyad
        +string Telefon
        +string Sehir
        +bool KurumsalMi
    }
    class Sube {
        +string SubeKodu
        +string SubeAdi
        +string Sehir
        +bool AktifMi
    }
    class Kurye {
        +string AdSoyad
        +string AracPlaka
        +KuryeDurumu Durum
    }
    class KargoHareketi {
        +KargoDurumu Durum
        +string Lokasyon
        +string Aciklama
        +DateTime IslemTarihi
    }

    BaseEntity <|-- Musteri
    BaseEntity <|-- Sube
    BaseEntity <|-- Kurye
    BaseEntity <|-- KargoBase
    BaseEntity <|-- KargoHareketi
    IUcretlendirilebilir <|.. KargoBase
    KargoBase <|-- StandartKargo
    KargoBase <|-- HizliKargo
    KargoBase <|-- HassasKargo
    Sube "1" --> "*" Kurye
    KargoBase "1" --> "*" KargoHareketi
```

#### 2.5.2. Kullanım Senaryosu Diyagramı (Use-Case Diagram)
```mermaid
flowchart LR
    Personel["Şube Personeli / Yönetici"]
    Gemini["Google Gemini API"]

    subgraph Sistem["Akıllı Kargo ve Teslimat Takip Otomasyonu"]
        UC1(["Müşteri / Şube / Kurye CRUD"])
        UC2(["Yeni Kargo Oluşturma ve Ücret Hesabı"])
        UC3(["Durum Güncelleme ve Hareket Kaydı"])
        UC4(["Kurye Atama"])
        UC5(["PDF Fiş ve Liste Raporu Alma"])
        UC6(["Gecikme Riski Skorlama"])
        UC7(["AI Soru-Cevap, Özet ve Mesaj Üretimi"])
    end

    Personel --> UC1
    Personel --> UC2
    Personel --> UC3
    Personel --> UC4
    Personel --> UC5
    Personel --> UC6
    Personel --> UC7
    UC7 --> Gemini
```

#### 2.5.3. Aktivite Diyagramı (Activity Diagram — Yeni Kargo Kabul Süreci)
```mermaid
flowchart TD
    S(["Başla"]) --> A["KargoForm Açılır"]
    A --> B["Tür, Müşteriler, Şubeler ve Ölçüler Girilir"]
    B --> C{"Setter Doğrulaması Geçerli mi?"}
    C -- "Hayır" --> D["XtraMessageBox ile Uyarı Göster"]
    D --> B
    C -- "Evet" --> E["TakipNo Üret & UcretHesapla()"]
    E --> F["Kargoyu SQLite Veritabanına Kaydet"]
    F --> G["İlk KargoHareketi Kaydını Oluştur"]
    G --> H["GridControl ve KPI Kartlarını Yenile"]
    H --> I(["Bitir"])
```

#### 2.5.4. Sıralama Diyagramı (Sequence Diagram — AI Soru-Cevap)
```mermaid
sequenceDiagram
    actor Personel
    participant AnaForm
    participant GeminiServis as GeminiYapayZekaServisi
    participant KargoServis as KargoServisi
    participant Risk as KargoRiskAnalizcisi
    participant API as Gemini API

    Personel->>AnaForm: Soruyu yazar ve Asistana Sor'a tıklar
    AnaForm->>GeminiServis: SoruSorAsync(soru)
    GeminiServis->>KargoServis: TumunuGetir() & istatistikler
    KargoServis-->>GeminiServis: Güncel kargo listesi ve gelir/durum verileri
    GeminiServis->>Risk: TumRiskleriHesapla(kargolar)
    Risk-->>GeminiServis: 0-100 risk raporları
    GeminiServis->>API: POST generateContent (x-goog-api-key)
    API-->>GeminiServis: JSON yanıt
    GeminiServis-->>AnaForm: AiYanitSonucu
    AnaForm-->>Personel: Yanıtı ekranda gösterir
```

#### 2.5.5. Etkileşim Diyagramı (Interaction / Communication Diagram — Durum Güncelleme)
```mermaid
flowchart LR
    AnaForm["AnaForm"] -- "1: Aç()" --> DurumForm["KargoDurumForm"]
    DurumForm -- "2: KargoDurumGuncelle()" --> KargoServis["KargoServisi"]
    KargoServis -- "3: DurumGuncelle()" --> KargoBase["KargoBase"]
    KargoServis -- "4: Add(KargoHareketi)" --> DbCtx["KargoDbContext"]
    DbCtx -- "5: SaveChanges()" --> SQLite[("SQLite DB")]
    DurumForm -- "6: DialogResult.OK" --> AnaForm
```

---

## 3. PROJE GERÇEKLEŞTİRİLMESİ

### 3.1. Modüllerin ve Tüm Formların Tasarımı
1. **`AnaForm` (`UI/AnaForm.cs`):** 5 sekmeli ana yönetim ekranıdır (`Kargolar`, `Müşteriler`, `Şubeler`, `Kuryeler`, `Yapay Zeka & Risk Analizi`). Kargolar sekmesinde 4 KPI kartı, `GridControl`, canlı arama, durum filtresi, seçili kargo özeti ve hareket geçmişi tablosu bulunur.
   - *[Buraya `AnaForm` ekran görüntüsünü ekleyin]*
2. **`KargoForm` (`UI/KargoForm.cs`):** Seçilen kargo türüne göre (`Standart` / `Hızlı` / `Hassas`) özel giriş alanlarını dinamik gösterir; değer değiştikçe `UcretHesapla()` ve `TahminiTeslimatGunSayisi()` sonucunu canlı hesaplar.
   - *[Buraya `KargoForm` ekran görüntüsünü ekleyin]*
3. **`KargoDurumForm` (`UI/KargoDurumForm.cs`):** Seçili kargonun durumunu günceller ve opsiyonel şube seçimiyle otomatik lokasyon doldurarak yeni `KargoHareketi` kaydı ekler.
   - *[Buraya `KargoDurumForm` ekran görüntüsünü ekleyin]*
4. **`MusteriForm` (`UI/MusteriForm.cs`):** Bireysel ve kurumsal müşteri ekleme/güncelleme ekranıdır (telefon, e-posta, vergi no doğrulamalı).
   - *[Buraya `MusteriForm` ekran görüntüsünü ekleyin]*
5. **`SubeForm` (`UI/SubeForm.cs`):** Benzersiz şube kodu kontrolüyle şube ekleme/güncelleme ekranıdır.
   - *[Buraya `SubeForm` ekran görüntüsünü ekleyin]*
6. **`KuryeForm` (`UI/KuryeForm.cs`):** Şube seçimi, araç plakası benzersizlik kontrolü ve kurye durum yönetimi sağlar.
   - *[Buraya `KuryeForm` ekran görüntüsünü ekleyin]*

### 3.2. Veritabanı Tasarımı (ER Diyagramı)
EF Core üzerinde `KargoBase` kalıtım hiyerarşisi **TPH (Table-Per-Hierarchy)** stratejisiyle tek `Kargolar` tablosunda (`KargoTipi` ayracı ile) eşlenmiştir.

```mermaid
erDiagram
    MUSTERILER ||--o{ KARGOLAR : "GondericiId"
    MUSTERILER ||--o{ KARGOLAR : "AliciId"
    SUBELER ||--o{ KURYELER : "SubeId"
    SUBELER ||--o{ KARGOLAR : "CikisSubesiId"
    SUBELER ||--o{ KARGOLAR : "VarisSubesiId"
    KURYELER ||--o{ KARGOLAR : "KuryeId (opsiyonel)"
    KARGOLAR ||--o{ KARGO_HAREKETLERI : "KargoId (Cascade)"
    SUBELER ||--o{ KARGO_HAREKETLERI : "SubeId (opsiyonel)"

    MUSTERILER {
        int Id PK
        string AdSoyad
        string Telefon
        string Eposta
        string Sehir
        string Adres
        bool KurumsalMi
        string VergiNo
    }
    SUBELER {
        int Id PK
        string SubeKodu UK
        string SubeAdi
        string Sehir
        string Ilce
        string Adres
        string Telefon
        bool AktifMi
    }
    KURYELER {
        int Id PK
        string AdSoyad
        string Telefon
        string AracPlaka UK
        string AracTipi
        int Durum
        int SubeId FK
    }
    KARGOLAR {
        int Id PK
        string TakipNo UK
        string KargoTipi
        double AgirlikKg
        double Desi
        double MesafeKm
        decimal Ucret
        int Durum
        int GondericiId FK
        int AliciId FK
        int CikisSubesiId FK
        int VarisSubesiId FK
        int KuryeId FK
    }
    KARGO_HAREKETLERI {
        int Id PK
        int KargoId FK
        int SubeId FK
        int Durum
        string Lokasyon
        string Aciklama
        datetime IslemTarihi
    }
```

### 3.3. Çıktılar & Raporlar (.pdf)
Uygulama `Services/PdfRaporServisi.cs` sınıfı üzerinden DevExpress `PrintingSystem` ve `PrintableComponentLink` kullanarak 3 farklı `.pdf` çıktısı üretir:
1. **Kargo Gönderi Fişi (`KargoFisi_{TakipNo}.pdf`):** Dikey A4 formatında takip no, gönderici/alıcı kutuları, türe özel bilgiler ve hareket geçmişi tablosu.
2. **Kargo Listesi Raporu (`KargoListesi_*.pdf`):** Yatay A4 formatında aktif filtrelenmiş `GridControl` verileri ve sayfa numaralı üst/alt bilgi.
3. **Gecikme Riski Raporu (`GecikmeRiskiRaporu_*.pdf`):** Tüm kargoların 0–100 risk skorları ve risk nedenleri.
- *[Buraya örnek PDF çıktısının ekran görüntüsünü ekleyin]*

---

## 4. PROJEDE ÖNGÖRÜLEN EKSİKLİKLER

### 4.1. Planlanıp Eksik Kalan Modüller
- Kullanıcı girişi (rol bazlı şube müdürü / personel yetkilendirmesi).
- Gerçek SMS / e-posta gönderim sağlayıcısı entegrasyonu *(şu an yapay zeka mesaj metnini üretmektedir)*.

### 4.2. İçeriği Zenginleştirecek Modüller
- Çoklu şube için merkezi bulut veritabanı (PostgreSQL / SQL Server).
- Barkod / QR kod üretimi ve okuyucu cihaz desteği.
- DevExpress `ChartControl` ile aylık gelir ve şube yoğunluk grafikleri.

---

## 5. PROJE TESLİM (SETUP `.exe` VE KURULUM ADIMLARI)

### 5.1. Kurulum Dosyasının Oluşturulması
1. Release derlemesi ve yayınlama için `Setup\SetupOlustur.ps1` betiği çalıştırılır (`dotnet publish -c Release -o publish\app`).
2. `Inno Setup 6` kuruluysa `Setup\AkilliKargoTakip.iss` otomatik derlenerek `publish\setup\AkilliKargoTakip_Setup.exe` üretilir.
3. Kurulum paketi yönetici izni gerektirmez (`%LOCALAPPDATA%\Programs\AkilliKargoTakip`) ve içinde hiçbir kişisel API anahtarı bulunmaz.

### 5.2. Kullanıcı Kurulum Adımları
1. `AkilliKargoTakip_Setup.exe` çalıştırılır ve dil olarak **Türkçe** seçilir. *(Ekran görüntüsü ekleyin)*
2. Kurulum klasörü onaylanır ve istenirse **Masaüstü kısayolu oluştur** seçilir. *(Ekran görüntüsü ekleyin)*
3. **Kur** butonuna basılarak işlem tamamlanır ve uygulama başlatılır. İlk açılışta SQLite veritabanı ve örnek veriler otomatik oluşturulur. *(Ekran görüntüsü ekleyin)*
4. Yapay zeka özelliklerini kullanmak için kurulum klasöründeki `appsettings.json` dosyasındaki `AiSettings:ApiKey` alanına Gemini API anahtarı girilir.

---

## 6. SONUÇ

### Genel Değerlendirme
Bu projede 4 katmanlı (`Entities`, `Data`, `Services`, `UI`) bir masaüstü kargo otomasyonu başarıyla geliştirilmiştir. Soyut sınıf, kalıtım, çok biçimlilik, arayüz, generic servis, koleksiyonlar ve istisna yönetimi doğrudan çalışan iş senaryolarında kullanılmıştır.

### Karşılaşılan Zorluklar ve Çözümler
- **EF Core SQLite Sürüm Uyumu:** `11.0.1` sürümü `net10.0-windows` hedefiyle uyumsuz olduğu için `Microsoft.EntityFrameworkCore.Sqlite 10.0.16` sürümüne geçildi.
- **SQLite `decimal` Toplama Kısıtı:** Gelir toplamları (`ToplamGelirGetir`, `TurBazliGelirGetir`) bellek içi (`AsEnumerable` / `ToList`) hesaplanarak çözüldü.
- **DevExpress API Farkları:** `MemoEdit` yazı tipi ayarı `Properties.Appearance.Font` üzerinden yapılandırıldı; eksik `System.IO` ve `System.Net.Http` yönergeleri eklendi.

### Projenin Katkısı ve Yapay Zeka Araçları Kullanımı
Proje; gerçek bir yazılımı baştan sona katmanlı mimariyle tasarlama, GitHub üzerinde düzenli commit tutma, güvenli yapılandırma yönetimi ve DevExpress + EF Core entegrasyonu konularında önemli deneyim kazandırmıştır.

**Yapay Zeka Kullanım Bildirimi:** Uygulama içinde gerçek özellik olarak **Google Gemini API** entegrasyonu yer almaktadır. Geliştirme sürecinde kodlama ve dokümantasyon desteği amacıyla yapay zeka asistanından yararlanılmış; tüm kodlar derlenerek, incelenerek ve aşamalı commit'lerle GitHub'a aktarılarak doğrulanmıştır.

---

## 7. KAYNAKLAR

- GitHub Proje Deposu: https://github.com/Efekaandurmaz/AkilliKargoTakip
- Microsoft Entity Framework Core Belgeleri: https://learn.microsoft.com/ef/core
- DevExpress WinForms Belgeleri: https://docs.devexpress.com/WindowsForms/
- Google Gemini API Belgeleri: https://ai.google.dev/gemini-api/docs
- Inno Setup 6: https://jrsoftware.org/isinfo.php
