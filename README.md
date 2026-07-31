# Balıkesirspor — ASP.NET Core 8 MVC (Database First)

Tek sayfalık kulüp sitesi + yönetim paneli. MSSQL, EF Core, katmanlı mimari.
Tasarım referansı: 1966edremitspor.org (koyu sinematik tema, kırmızı-beyaz renklere uyarlandı).

---

> **Not:** Fikstür ve puan durumu 27 Temmuz 2026 itibarıyla çekildi. Sezon
> ilerledikçe skorları ve puan tablosunu yönetim panelinden güncellemen gerekir.

## 1. Kurulum

**Adım 1 — Veritabanı.** SSMS'te sırayla çalıştır:

```
Balikesirspor.Web/Database/01_Schema.sql     → 12 tablo + FK'lar + computed column'lar
Balikesirspor.Web/Database/02_SeedData.sql   → örnek veri
```

**Adım 2 — Connection string.** `appsettings.json`:

```json
// LocalDB (Visual Studio ile gelir)
"Server=(localdb)\\MSSQLLocalDB;Database=BalikesirsporDb;Trusted_Connection=True;TrustServerCertificate=True"
// SQL Server Express
"Server=.\\SQLEXPRESS;Database=BalikesirsporDb;Trusted_Connection=True;TrustServerCertificate=True"
```

**Adım 3 — Çalıştır.**

```bash
cd Balikesirspor.Web
dotnet restore
dotnet run
```

Site: `https://localhost:7101` · Yönetim: `https://localhost:7101/Admin/Dashboard`

> Tarayıcıda hemen görmek için: `onizleme-anasayfa.html` ve `onizleme-yonetim.html`
> dosyaları veritabanı olmadan tasarımı gösterir (statik, örnek verili).

---

## 2. Mimari — üç kural

```
Tarayıcı → Controller → IXxxService → XxxService → DbContext → MSSQL
                ▲            ▲
                │            └─ interface: soyutlama noktası
                └─ DbContext'i TANIMAZ
```

1. **Controller veritabanına dokunmaz.** Tek bir LINQ/SQL sorgusu içermez.
2. **Servis bir interface'i implemente eder.** Controller somut sınıfı değil interface'i tanır.
3. **Bağlanma `Program.cs`'te tek satır:** `AddScoped<IHaberService, HaberService>()`

### Klasör yapısı

| Klasör | İçerik |
|---|---|
| `Entities/` | Tabloları temsil eden POCO sınıflar (12 adet) |
| `Data/` | `BalikesirsporDbContext` + Fluent API ilişki tanımları |
| `Services/Abstract/` | 9 interface |
| `Services/Concrete/` | 9 implementasyon — iş kuralları burada |
| `Models/` | `AnasayfaViewModel` |
| `Controllers/` | `HomeController` |
| `Areas/Admin/` | 10 yönetim controller'ı + view'ları |
| `Views/` | Razor sayfaları |
| `wwwroot/` | `css/site.css`, `js/site.js` |
| `Database/` | SQL script'leri |

---

## 3. Veritabanı şeması

```
HaberKategorileri ──1:N──► Haberler
Pozisyonlar       ──1:N──► Oyuncular
Takimlar          ──1:N──► Maclar   (EvSahibiId)   ┐ aynı tabloya
Takimlar          ──1:N──► Maclar   (DeplasmanId)  ┘ İKİ FK
Takimlar          ──1:N──► PuanDurumu
Sayfalar, TeknikEkip, GaleriOgeleri, Sponsorlar, IletisimMesajlari  (bağımsız)
```

| Tablo | PK | FK | Not |
|---|---|---|---|
| `Sayfalar` | Id | – | `Slug` UNIQUE, kod bununla çağırır |
| `HaberKategorileri` | Id | – | |
| `Haberler` | Id | KategoriId | |
| `Pozisyonlar` | Id | – | `SiraNo` ile kadro sıralanır |
| `Oyuncular` | Id | PozisyonId | |
| `TeknikEkip` | Id | – | |
| `Takimlar` | Id | – | |
| `Maclar` | Id | EvSahibiId, DeplasmanId | ikisi de → `Takimlar` |
| `PuanDurumu` | Id | TakimId | `Averaj`, `Puan` computed |
| `GaleriOgeleri` | Id | – | `Tur`: 0 foto, 1 video |
| `Sponsorlar` | Id | – | `Seviye`: 0 ana, 1 resmî, 2 destekçi |
| `IletisimMesajlari` | Id | – | |

### Öğrenmen gereken dört nokta

**1 — `Maclar` tablosunun aynı tabloya iki FK'sı var.**
EF Core convention ile çözemez; `OnModelCreating` içinde iki ilişkiyi de açıkça
tanımlamak zorunlu. Cascade delete de kullanılamaz — bir takım silinince iki
farklı yoldan silme zinciri oluşur ve SQL Server *"cycles or multiple cascade paths"*
hatası verir. İkisi de `DeleteBehavior.Restrict`.

**2 — `PuanDurumu` tablosunda `Averaj` ve `Puan` COMPUTED COLUMN.**
`Averaj = AtilanGol − YenilenGol`, `Puan = Galibiyet×3 + Beraberlik`.
Değeri SQL Server üretir; EF'e `HasComputedColumnSql(...)` + `ValueGeneratedOnAddOrUpdate()`
demezsen INSERT sırasında *"cannot insert into computed column"* hatası alırsın.
Faydası: tutarsız veri girmek fiziksel olarak imkânsız.

**3 — `Include` yazmayı unutma.**
`_db.Haberler.ToList()` dersen `haber.Kategori` **null** gelir, View'da patlar.
`Include(h => h.Kategori)` iki tabloyu tek `JOIN` ile getirir — N+1 sorgu problemi de böyle önlenir.
`Maclar` için iki ayrı `Include` gerekir (EvSahibi + Deplasman).

**4 — `Sayfalar`a Id ile değil `Slug` ile erişiliyor.**
`SlugIleGetirAsync("kulup")` — kayıt silinip yeniden eklense bile kod bozulmaz.

---

## 4. Ekranlar

**Ön yüz** (`/`) — tek sayfa, anchor menü, kaydırma animasyonlu:

`Hero → Kulüp → Takım (kadro + teknik ekip) → Fikstür & Sonuçlar → Puan Durumu → Haberler → Galeri → Sponsorlar → İletişim`

**Yönetim** (`/Admin/Dashboard`) — 10 ekran, hepsinde CRUD:
Panel · Sayfa Metinleri · Haberler · Oyuncular · Teknik Ekip · Maçlar · Puan Durumu · Galeri · Sponsorlar · Mesajlar

---

## 5. Kullanılan MVC teknikleri

| Teknik | Nerede |
|---|---|
| Dependency Injection | `Program.cs` — 9 servis kaydı |
| Area | `Areas/Admin` — ayrı controller/view/layout seti |
| ViewModel | `AnasayfaViewModel` — 9 veri kümesi tek model'de |
| Partial View | `_Form.cshtml` — Ekle ve Düzenle aynı formu paylaşır |
| Tag Helper | `asp-for`, `asp-action`, `asp-items`, `asp-validation-for` |
| Model Binding + Validation | `[Required]`, `[EmailAddress]`, `ModelState.IsValid` |
| PRG deseni | `MesajGonder` → `RedirectToAction` (F5'te tekrar gönderim olmaz) |
| CSRF koruması | `@Html.AntiForgeryToken()` + `[ValidateAntiForgeryToken]` |
| TempData | İşlem sonrası bildirim mesajları |
| `SelectList` | Açılır listeler (kategori, pozisyon, takım) |
| `Html.GetEnumSelectList<T>()` | Enum'dan açılır liste (galeri türü, sponsor seviyesi) |
| `AsNoTracking()` | Salt-okunur sorgularda performans |
| LINQ `GroupBy` | Kadroyu pozisyona, sponsorları seviyeye göre gruplama |

---

## 6. Bilinçli olarak yapılmayanlar

| Eksik | Ne yapmalı |
|---|---|
| **Login yok** | İstendiği gibi panele doğrudan giriliyor. Yayın öncesi cookie authentication + `[Authorize]` |
| **Dosya yükleme yok** | Görseller URL ile giriliyor. `IFormFile` ile `wwwroot/img`'e yükleme eklenebilir |
| **Sayfalama yok** | Haber sayısı artınca `Skip/Take` gerekir |
| **Repository katmanı yok** | Servisler DbContext'i doğrudan kullanıyor; büyük projelerde araya `IRepository<T>` girer |

---

## 7. Veri durumu — neyi çektim, neyi çekmedim

`02_SeedData.sql` artık **gerçek veri** içeriyor. Ama her şey değil; doğrulayamadığımı
uydurmak yerine boş bıraktım.

### Doğrulanmış, seed'e girdi

| Veri | Kaynak |
|---|---|
| 2026-27 TFF 3. Lig 2. Grup — 18 takım | sporzip.com |
| Balıkesirspor'un 34 maçlık fikstürü (6 Eylül 2026 – 24 Nisan 2027) | sporzip.com |
| Puan durumu (tümü 0 — sezon henüz başlamadı) | sporzip.com |
| Adres, telefon, e-posta | balikesirsporstore.com/sayfa/iletisim |
| İsim & göğüs sponsoru: Nev Sağlık Grubu | TFF kulüp kaydı |
| Kuruluş 1966, stat 15.800 kişilik, lig geçmişi | Wikipedia |

**İletişim bilgileri**

```
Kulüp Tesisleri : Gümüşçeşme Mah. Eski Kepsut Yolu,
                  Ali Hikmet Paşa Tesisleri Yanı, Balıkesir
Telefon         : 0 (266) 239 12 35
E-posta         : info@balikesirspor.com.tr

Mağaza          : Bahçelievler Mah. Atatürk Cad. No:2/A, Altıeylül
Telefon         : 0 (266) 243 19 66
E-posta         : info@balikesirsporstore.com
```

### Bilerek boş bırakıldı

| Bölüm | Neden |
|---|---|
| **Galeri** | Kulübün fotoğrafları telif hakkına tabi — projeye kopyalamadım. Kendi görsellerini `wwwroot/img` altına koyup panelden ekle. |
| **Haberler** | Kulübün haber metinleri telife tabi. Panelden kendi haberlerini gir. |
| **Kadro / teknik ekip** | 2026-27 kadrosunu doğrulanabilir bir kaynaktan teyit edemedim (Wikipedia kadrosu Kasım 2024 tarihli). Uydurma isim girmedim. |
| **Diğer sponsorlar** | Sadece TFF kaydından doğrulanabilen ikisini girdim. |
| **Maç saatleri** | TFF saatleri hafta hafta açıklıyor. Saat girilmemiş maçlar sitede `—` gösteriyor (`Mac.SaatMetni`). |

Site bu bölümleri boşken çökmüyor — her birinde "içerik eklenmemiş" mesajı çıkıyor.
