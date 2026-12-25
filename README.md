# Akıllı Kargo ve Teslimat Takip Otomasyonu

**Nesne Tabanlı Programlama (2. Sınıf) Dönem Projesi** — Kargo şube personeli ve operasyon yöneticileri için geliştirilmiş, katmanlı mimariye sahip **C# (.NET 10) Windows Forms + DevExpress** masaüstü uygulaması.

## Özellikler

- **Tam CRUD İşlemleri:** Müşteriler, Şubeler, Kuryeler, Kargolar ve Kargo Hareketleri üzerinde ekleme, listeleme, arama, güncelleme ve ilişkili silme kontrolleri.
- **Kargo Türleri ve Otomatik Ücretlendirme (OOP Çok Biçimlilik):**
  - `StandartKargo` (kapıda ödeme seçeneği)
  - `HizliKargo` (1: Aynı Gün, 2: Ertesi Gün, 3: Ekspres öncelik + SMS)
  - `HassasKargo` (sigorta bedeli primi, özel ambalaj ve kırılganlık notu)
- **Otomatik Takip Numarası ve Hareket Geçmişi:** Her yeni gönderide benzersiz `AKG-YYYYAAGG-XXXXXX` kodu üretilir; her durum değişikliği tarih, lokasyon ve açıklama ile kaydedilir.
- **DevExpress Arayüz ve PDF Çıktıları:** `XtraForm`, `XtraTabControl`, `GridControl`/`GridView`, `LookUpEdit`, `SpinEdit`, `XtraMessageBox` ve DevExpress `PrintingSystem` ile tek tıkla **Kargo Gönderi Fişi PDF**, **Kargo Listesi PDF** ve **Gecikme Riski PDF** çıktıları.
- **Yapay Zeka Desteği (Google Gemini API + Risk Skorlayıcı):**
  - Doğal dille kargo veritabanı soru-cevap asistanı
  - 0–100 ağırlıklı gecikme riski skorlaması ve AI öncelik/aksiyon önerisi
  - Seçili kargo için operasyon özeti ve alıcıya gönderilecek Türkçe bilgilendirme mesajı üretimi

## Kullanılan Teknolojiler

- **Dil ve Çerçeve:** C#, .NET 10 (`net10.0-windows`), Windows Forms
- **Arayüz ve Raporlama:** DevExpress WinForms (`26.1.5`)
- **Veritabanı ve ORM:** SQLite + Entity Framework Core (`10.0.16`)
- **Yapay Zeka:** Google Gemini API (`HttpClient`, `x-goog-api-key`)
- **Sürüm Kontrolü:** Git & GitHub

## Mimari ve OOP Yapısı

Proje 4 katmanlı klasör yapısında tasarlanmıştır:

```text
AkilliKargoTakip/
├── Entities/   # BaseEntity, Enums, IUcretlendirilebilir, Musteri, Sube, Kurye, KargoBase, StandartKargo, HizliKargo, HassasKargo, KargoHareketi
├── Data/       # AppConfig, KargoDbContext (EF Core TPH + Fluent API), DatabaseInitializer (seed veri)
├── Services/   # IGenericServis<T>, GenericServis<T>, IKargoServisi, KargoServisi, IYapayZekaServisi, GeminiYapayZekaServisi, KargoRiskAnalizcisi, IRaporServisi, PdfRaporServisi
└── UI/         # AnaForm, KargoForm, KargoDurumForm, MusteriForm, SubeForm, KuryeForm
```

### Öne Çıkan OOP Kavramları
- **Soyut Sınıf:** `BaseEntity`, `KargoBase`, `GenericServis<T>`
- **Kalıtım & Çok Biçimlilik:** `KargoBase` → `StandartKargo`, `HizliKargo`, `HassasKargo` (`UcretHesapla()`, `TahminiTeslimatGunSayisi()`, `OzetBilgiGetir()`)
- **Arayüzler & Generic Yapılar:** `IUcretlendirilebilir`, `IGenericServis<T>`, `IKargoServisi`, `IMusteriServisi`, `ISubeServisi`, `IKuryeServisi`, `IYapayZekaServisi`, `IRaporServisi`
- **Kapsülleme & Doğrulama:** Özel (`private`) backing field'lar, setter girdi doğrulamaları (ağırlık/desi > 0, telefon ≥ 10 rakam vb.), `TakipNo` için `private set`
- **Koleksiyonlar & İstisna Yönetimi:** `List<T>`, `Dictionary<KargoDurumu, int>`, `Dictionary<string, decimal>`, katmanlı `try/catch` ve Türkçe hata mesajları

## Veritabanı Tasarımı (5 İlişkili Tablo)

1. `Musteriler` — Gönderici ve alıcı kayıtları
2. `Subeler` — Benzersiz `SubeKodu` ile şube kayıtları
3. `Kuryeler` — `Subeler` tablosuna bağlı, benzersiz `AracPlaka` ile kurye kayıtları
4. `Kargolar` — TPH (`KargoTipi`) kalıtım modeli ile tüm kargo türleri, gönderici/alıcı/şube/kurye ilişkileri
5. `KargoHareketleri` — Kargoya bağlı (`Cascade`) zaman damgalı durum geçmişi

## Kurulum ve Çalıştırma

1. Depoyu klonlayın:
   ```bash
   git clone https://github.com/Efekaandurmaz/AkilliKargoTakip.git
   ```
2. Yapılandırma dosyasını oluşturun:
   - `AkilliKargoTakip/appsettings.example.json` dosyasını aynı klasöre **`appsettings.json`** adıyla kopyalayın.
   - `ConnectionStrings:DefaultConnection` değerini `Data Source=akillikargo.db` olarak ayarlayın.
   - Yapay zeka özellikleri için Google Gemini API anahtarınızı `AiSettings:ApiKey` alanına (veya `AKILLIKARGO_AI_API_KEY` ortam değişkenine) girin.
3. Visual Studio'da `AkilliKargoTakip.slnx` çözümünü açın *(DevExpress WinForms `26.1.5` kurulu olmalıdır)*.
4. `Ctrl + Shift + B` ile derleyin ve `F5` ile çalıştırın. İlk açılışta SQLite veritabanı ve örnek veriler otomatik oluşturulur.

## Güvenlik

- API anahtarları, bağlantı dizeleri ve yerel veritabanı dosyaları (`appsettings.json`, `.env`, `*.db`) **kesinlikle koda sabit yazılmamıştır** ve `.gitignore` ile koruma altındadır.
