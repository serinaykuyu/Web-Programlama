# Veteriner Kliniği

| **Öğrenci No** | B241210030 |
| **Adı Soyadı** | Serinay Kuyu |
| **Ders Grubu** | 1.Öğretim A Grubu |
| **GitHub Deposu** | https://github.com/serinaykuyu/Web-Programlama |

ASP.NET Core MVC mimarisiyle geliştirilmiş; rol tabanlı erişim kontrolüne, pastel temalı arayüze, kapsamlı randevu/aşı iş kurallarına, istatistik ve raporlama ekranlarına, servis ve DTO katmanlı **REST API** uç noktalarına ve **MCP (Model Context Protocol)** sunucusuna sahip veteriner kliniği yönetim uygulaması.

---

## 1. Proje Özeti ve Rol Kurgusu

Kimlik doğrulama ve yetkilendirme süreçleri **ASP.NET Core Identity** (`UserManager<Kullanici>`, `SignInManager<Kullanici>`) ile yönetilir. Kayıt ekranı (`/Hesap/KayitOl`) `Uye` ve `Veteriner` rollerini destekler; `Veteriner` kaydında uzmanlık alanı (en fazla 150 karakter) ve sistemde kayıtlı bir klinik seçimi zorunludur. Yeni kullanıcı kaydında ve başlangıç tohumlaması (`DBInitializer.SeedAsync`) sırasında anahtarı olmayan her kullanıcıya `RandomNumberGenerator.GetBytes(24)` ile **48 karakterlik (hex) kişisel MCP anahtarı** (`McpApiKey`) otomatik atanır.

* **Admin:** Klinik, hizmet ve veteriner kadrosu yönetimi; hekim müsaitlik saatleri tanımlama; tüm evcil hayvan, aşı, randevu ve rapor kayıtlarına erişim; randevu silme ve rapor API uç noktasını sorgulama.
* **Veteriner:** Tüm evcil hayvan ve aşı kayıtlarını görüntüleme/yönetme; yalnızca kendi `KullaniciId` hesabına bağlı randevuları görüntüleme, onaylama/reddetme, muayene notu girme ve tamamlama; `/api/asi-takvimi` üzerinde sahip filtresi olmadan sorgulama.
* **Uye (Hayvan Sahibi):** Yalnızca kendi `UserId` hesabına bağlı evcil hayvanları ve aşı kayıtlarını yönetme, randevu oluşturma/iptal etme ve kişisel MCP anahtarını görüntüleyip yenileme.
* **Misafir (Anonim):** Giriş yapmadan klinikleri, hizmetleri, veteriner hekim kadrosunu ve halka açık REST API uç noktalarını inceleme.

---

## 2. Ekran Görüntüleri ve Arayüz Akışı

### Misafir Ana Sayfası
Ziyaretçileri karşılayan hero alanı, `Giriş Yap` / `Kayıt Ol` yönlendirmeleri ve `Neler Sunuyoruz?` (Klinikler, Hizmetler, Veterinerler) kartlarını içerir.

![Misafir Ana Sayfası](docs/screenshots/03-anasayfa-misafir.jpg)

### Üye Ana Sayfası
Üye hesabıyla giriş yapıldığında `İşlemlerim` (`Evcil Hayvanlarım`, `Randevularım`, `MCP Erişim`) ve `Kliniğimizi Keşfet` (`Klinikler`, `Hizmetler`, `Veterinerler`) bölümleri gösterilir.

![Üye Ana Sayfası](docs/screenshots/02-anasayfa-uye.png.jpg)

### Admin Ana Sayfası
Yönetici hesabında `Klinik & Kadro Yönetimi` (`Klinikler`, `Hizmetler`, `Veterinerler`), `Hasta, Randevu & Raporlar` (`Evcil Hayvanlar`, `Randevular`, `Raporlar`) ve `Entegrasyon & Erişim` (`MCP Erişim`) bölümleri yer alır.

![Admin Ana Sayfası](docs/screenshots/01-anasayfa-admin.jpg)

### CRUD İşlemleri (Veteriner Hekimler)
Ad soyad, uzmanlık alanı, görev yapılan klinik ve verebildiği hizmet rozetleriyle veteriner listesi; `+ Yeni Veteriner Ekle`, `Detay / Saatler`, `Güncelle` ve `Sil` işlemlerini sunar.

![Veteriner Hekimler CRUD Ekranı](docs/screenshots/04-crud-islemleri.jpg)

### Raporlar ve İstatistikler
Başlangıç/bitiş tarihi ve klinik filtreleri, özet kartlar (`Toplam Randevu`, `Tamamlanan Ciro`, `Onaylı Bekleyen Ciro`, `Sistem Özeti`), randevu durum dağılımı çubuğu, `Klinik Bazlı Özet`, `En Çok Tercih Edilen Hizmetler`, `Veteriner Hekim Performansı`, `Geciken Aşılar` ve `Yaklaşan Aşılar — 30 Gün` tablolarını barındırır. Sağ üstteki **`JSON API Çıktısını Gör`** düğmesi doğrudan `/api/raporlar/ozet` çıktısını açar.

![Raporlar ve İstatistikler](docs/screenshots/05-raporlar.jpg)

---

## 3. Kullanılan Teknolojiler ve Mimari

* **Web Çatısı:** ASP.NET Core MVC (`WebProjesi`)
* **Veritabanı & ORM:** SQL Server LocalDB (`KlinikDb`) ve Entity Framework Core (`DBContext : IdentityDbContext<Kullanici>`)
* **Servis Katmanı (DI — Scoped):** Web arayüzü, REST API ve MCP araçları ortak arayüzler üzerinden çalışır (`IKlinikServisi`, `IHizmetServisi`, `IVeterinerServisi`, `IEvcilHayvanServisi`, `IRandevuServisi`, `IRaporServisi`).
* **REST API & DTO'lar:** `Controllers/Api` altında `KlinikApiController`, `RandevuApiController` ve `RaporApiController`; `Models/ApiDtos.cs` içinde `KlinikDto`, `KlinikDetayDto`, `HizmetDto`, `VeterinerOzetDto`, `VeterinerDto`, `MusaitlikDto`, `AsiKaydiDto`, `RandevuDto`, `RandevuOlusturApiRequest`, `RandevuDurumGuncelleApiRequest` ve `ApiMesajDto` tanımlıdır.
* **Dinamik Randevu Ekranı:** `RandevuAl.cshtml` sayfası, hizmet seçildiğinde `/api/veterinerler?hizmetId=...`, hekim ve tarih seçildiğinde `/api/veterinerler/{id}/uygun-saatler` uç noktalarından `fetch` ile canlı veri çeker.
* **Yerelleştirme:** `tr-TR` kültürü (`UseRequestLocalization`) kullanılır; fiyat ve sayı formatlarının bozulmaması için ondalık ayırıcı `.` ve binlik ayırıcı `,` olarak yapılandırılmıştır.
* **MCP Katmanı:** `AddMcpServer().WithHttpTransport().WithToolsFromAssembly()` ve `app.MapMcp("/mcp").RequireAuthorization("McpPolicy")` üzerinden Streamable HTTP (`MCP 2025-11-25`) sunucusu.

---

## 4. Veritabanı Modeli ve ER Diyagramı

Uygulama **Entity Framework Core** ve **SQL Server LocalDB (`KlinikDb`)** kullanır. `DBContext`, `IdentityDbContext<Kullanici>` sınıfından türediği için ASP.NET Core Identity tablolarına (`AspNetRoles`, `AspNetUserRoles` vb.) ek olarak aşağıdaki alan tablolarını içerir. Tüm yabancı anahtarlarda kazara zincirleme silmeyi önlemek amacıyla `DeleteBehavior.Restrict` tanımlıdır.

```mermaid
erDiagram
    Kullanici ||--o{ EvcilHayvan : "sahibidir"
    Kullanici |o--o| Veteriner : "hesap baglantisi"
    Klinik ||--o{ Hizmet : "sunar"
    Klinik ||--o{ Veteriner : "gorev yapar"
    Veteriner ||--o{ VeterinerHizmet : "verir"
    Hizmet ||--o{ VeterinerHizmet : "kapsanir"
    Veteriner ||--o{ VeterinerMusaitMi : "calisma saatleri"
    EvcilHayvan ||--o{ AsiKaydi : "asi kayitlari"
    EvcilHayvan ||--o{ Randevu : "randevu alir"
    Veteriner ||--o{ Randevu : "muayene eder"
    Hizmet ||--o{ Randevu : "secilen hizmet"

    Kullanici {
        string Id PK
        string UserName
        string Email
        string KullaniciAdi
        string KullaniciSoyadi
        string McpApiKey "nullable"
        datetime KayitTarihi
    }

    Klinik {
        int KlinikId PK
        string KlinikAdi
        timeonly AcilisSaati
        timeonly KapanisSaati
    }

    Hizmet {
        int HizmetId PK
        string HizmetAdi
        string Aciklama "nullable"
        int HizmetSuresi
        decimal Ucret "decimal(18,2)"
        int KlinikId FK
    }

    Veteriner {
        int VeterinerId PK
        string AdSoyad
        string UzmanlikAlani
        int KlinikId FK
        string KullaniciId FK "nullable"
    }

    VeterinerHizmet {
        int VeterinerId PK, FK
        int HizmetId PK, FK
    }

    VeterinerMusaitMi {
        int Id PK
        int VeterinerId FK
        enum Gun "DayOfWeek"
        timeonly BaslangicSaati
        timeonly BitisSaati
    }

    EvcilHayvan {
        int HayvanId PK
        string Ad
        string Tur
        string Irk
        dateonly DogumTarihi
        double Kilo
        string SahipId FK
    }

    AsiKaydi {
        int AsiKaydiId PK
        string AsiAdi
        datetime AsiTarihi
        datetime SonrakiAsiTarihi "nullable"
        int EvcilHayvanId FK
    }

    Randevu {
        int RandevuId PK
        datetime RandevuTarihi
        int SureDakika
        decimal Ucret "decimal(18,2)"
        enum Durum "RandevuDurumu"
        string MuayeneNotu "nullable"
        int EvcilHayvanId FK
        int VeterinerId FK
        int HizmetId FK
    }
```

### Temel İlişkiler
* **Klinik → Hizmet / Veteriner (1-N):** Her hizmet ve veteriner hekim bir kliniğe bağlıdır.
* **Veteriner ↔ Hizmet (N-M):** `VeterinerHizmet` ara tablosuyla (`VeterinerId`, `HizmetId` bileşik birincil anahtarı) hekimlerin verebildiği hizmetler eşleştirilir.
* **Kullanıcı → Evcil Hayvan (1-N):** Her evcil hayvan `SahipId` üzerinden bir kullanıcıya bağlıdır; yetkilendirme ve veri izolasyonu bu alanla sağlanır.
* **Kullanıcı → Veteriner (opsiyonel 1-1):** `Veteriner.KullaniciId` boş bırakılabilir; bir kullanıcı hesabı uygulama katmanında en fazla bir veteriner profiline bağlanır.
* **Veteriner → Müsaitlik (1-N):** Haftanın günlerine göre çalışma aralıkları `VeterinerMusaitMi` tablosunda tutulur.
* **Evcil Hayvan → Aşı Kaydı (1-N):** Yapılan ve planlanan doz tarihleri `AsiKaydi` tablosunda saklanır.
* **Randevu (N-1):** Her randevu bir `EvcilHayvan`, bir `Veteriner` ve bir `Hizmet` kaydını birleştirir; `Durum` alanı `Beklemede (0)`, `Onaylandi (1)`, `IptalEdildi (2)` ve `Tamamlandi (3)` değerlerini alır.

---

## 5. Kurulum ve Çalıştırma

### Uygulamayı Başlatma
1. `appsettings.json` içindeki SQL Server LocalDB bağlantı dizesini kendi ortamınıza göre doğrulayın:
   ```json
   "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=KlinikDb;Trusted_Connection=True;MultipleActiveResultSets=true"
   ```
2. Veritabanı yoksa Package Manager Console veya terminal üzerinden migration'ları uygulayın (`dotnet ef database update`).
3. Projeyi Visual Studio'da **`F5`** (veya `dotnet run`) ile çalıştırın. Uygulama yerelde **`https://localhost:7041`** adresinde açılır; başlangıçta `DBInitializer.SeedAsync` otomatik çalışarak rolleri (`Admin`, `Veteriner`, `Uye`) ve varsayılan yönetici hesabını oluşturur.
   * **Varsayılan Demo Admin Hesabı (`DBInitializer.cs`):** `b241210030@sakarya.edu.tr` / `sau` *(yerel geliştirme/değerlendirme içindir; canlı ortamda değiştirilmelidir)*
4. Hesap ve erişim sayfaları (`HesapController`):
   * Giriş: `/Hesap/Login`
   * Kayıt: `/Hesap/KayitOl`
   * Çıkış (`POST`): `/Hesap/CikisYap`
   * Yetkisiz Erişim: `/Hesap/AccessDenied`
   * Kişisel MCP Erişim Bilgileri: `/Hesap/McpErisim`
   * Anahtar Yenileme (`POST`): `/Hesap/McpAnahtarYenile`

### MCP Inspector'ı Başlatma
Uygulama çalışır durumdayken ayrı bir CMD penceresinde:

```bat
npx @modelcontextprotocol/inspector
```

Yerel HTTPS geliştirme sertifikası sebebiyle TLS/`Failed to fetch` hatası alınırsa aynı CMD penceresinde:

```bat
set NODE_TLS_REJECT_UNAUTHORIZED=0
npx @modelcontextprotocol/inspector
```

---

## 6. İş Kuralları ve Veri Bütünlüğü

* **Randevu Doğrulama (`RandevuServisi`):** Geçmiş tarih/saate ve gece yarısını aşan randevulara izin verilmez. Klinik çalışma saatleri, hekimin haftalık müsaitlik aralığı, hekimin ilgili hizmeti/kliniği desteklemesi ve hem veteriner hekim hem de evcil hayvan için çakışan aktif randevu (`IptalEdildi` hariç) kontrolleri yapılır. `SureDakika`, `Ucret` ve başlangıç durumu (`Beklemede`) istemciden alınmaz; sunucuda atanır.
* **Uygun Saat Hesabı:** Seçilen hizmet süresine göre 30 dakikalık (süre 30 dakikadan kısaysa hizmet süresi kadar) adımlarla çakışmayan gelecek zaman dilimleri üretilir.
* **Durum Geçişleri ve Muayene Notu:** İptal edilmiş veya tamamlanmış randevular güncellenemez ve hiçbir randevu tekrar `Beklemede` durumuna alınamaz. `Onaylandi` yalnızca `Beklemede`den, `Tamamlandi` yalnızca `Onaylandi`dan geçişle verilebilir. Muayene notu (en fazla 1000 karakter) yalnızca `Onaylandi` veya `Tamamlandi` durumundaki randevulara kaydedilir.
* **Silme ve Güncelleme Kısıtları:** Bağlı veteriner veya hizmeti olan klinik; bağlı randevusu olan hizmet, veteriner veya evcil hayvan silinemez. Evcil hayvan güncellemesinde `SahipId` alanı manipülasyona karşı kasıtlı olarak değiştirilmez. Doğum tarihi bugünden ileri, sonraki aşı dozu tarihi de yapıldığı tarihten önce olamaz.
* **Müsaitlik Kuralları (`VeterinerServisi`):** Hekimin çalışma aralıkları kliniğin açılış–kapanış saatleri içinde olmalı ve aynı gün için mevcut aralıklarla çakışmamalıdır.

---

## 7. REST API Uç Noktaları ve Örnek Test

Tüm API controller sınıfları `[ApiController]` ve `[IgnoreAntiforgeryToken]` ile işaretlidir. Yetki gerektiren `/api` ve `/mcp` isteklerinde oturum kapalıysa yönlendirme yerine doğrudan `401 Unauthorized`, yetki yetersizse `403 Forbidden` döndürülür.

### 7.1. Klinik ve Sorgulama Uç Noktaları (`KlinikApiController`)

| Metot | Uç Nokta | Parametreler | İşlev | Yetki |
| :--- | :--- | :--- | :--- | :--- |
| `GET` | `/api/klinikler` | `arama` (opsiyonel) | Klinikleri listeler ve ada göre filtreler | Anonim |
| `GET` | `/api/klinikler/{id}` | `id` (`int`) | Kliniği hizmetleri ve veterinerleriyle birlikte getirir | Anonim |
| `GET` | `/api/hizmetler` | `klinikId`, `arama` (opsiyonel) | Hizmetleri klinik veya ada/açıklamaya göre filtreler | Anonim |
| `GET` | `/api/veterinerler` | `klinikId`, `uzmanlik`, `hizmetId` (opsiyonel) | Veterinerleri, verdikleri hizmetleri ve Türkçe gün sıralı müsaitliklerini döner | Anonim |
| `GET` | `/api/veterinerler/{id}/uygun-saatler` | `hizmetId`, `tarih` (`yyyy-MM-dd`) | Seçilen gün ve hizmet için uygun randevu saatlerini hesaplar | Anonim |
| `GET` | `/api/asi-takvimi` | `hayvanAdi` (zorunlu) | Aşı geçmişini ve sonraki doz durumunu (`Tek doz / Belirtilmedi`, `Gecikti`, `Yaklaşıyor`, `Planlandı`) döner | `Uye`, `Admin`, `Veteriner` |

### 7.2. Randevu Yönetimi Uç Noktaları (`RandevuApiController`)

| Metot | Uç Nokta | Parametreler / Gövde | İşlev | Yetki |
| :--- | :--- | :--- | :--- | :--- |
| `GET` | `/api/randevular` | `durum` (`RandevuDurumu?`), `baslangic` (`DateOnly?`), `bitis` (`DateOnly?`) | Role göre filtrelenmiş randevu listesini döner | `Uye`, `Admin`, `Veteriner` |
| `GET` | `/api/randevular/{id}` | `id` (`int`) | Tekil randevu detayını döner (`403` sahiplik/hekim kontrolü) | `Uye`, `Admin`, `Veteriner` |
| `POST` | `/api/randevular` | JSON: `evcilHayvanId`, `veterinerId`, `hizmetId`, `randevuTarihi` | Çakışma ve müsaitlik kontrolü yaparak `201 Created` ile randevu oluşturur | `Uye`, `Admin` |
| `PATCH` | `/api/randevular/{id}/durum` | JSON: `yeniDurum` (`Beklemede`, `Onaylandi`, `IptalEdildi`, `Tamamlandi`) | Durum geçiş kurallarını doğrulayarak randevu durumunu günceller (`JsonStringEnumConverter`) | `Admin`, `Veteriner` |
| `DELETE` | `/api/randevular/{id}` | `id` (`int`) | Randevu kaydını kalıcı olarak siler | `Admin` |

### 7.3. Raporlama Uç Noktası (`RaporApiController`)

| Metot | Uç Nokta | Parametreler | İşlev | Yetki |
| :--- | :--- | :--- | :--- | :--- |
| `GET` | `/api/raporlar/ozet` | `baslangicTarihi` (`DateOnly?`), `bitisTarihi` (`DateOnly?`), `klinikId` (`int?`) | Varsayılan olarak bugünün 1 ay öncesi–1 ay sonrası aralığındaki `RaporViewModel` özetini (ciro, dağılım, hizmet/hekim/klinik raporları ve geciken/yaklaşan aşılar) döner | `Admin` |

> **Veri İzolasyonu Notu:** `Uye` rolündeki kullanıcılar `/api/asi-takvimi` ve `/api/randevular` üzerinde yalnızca kendi evcil hayvanlarına ait kayıtları; `Veteriner` rolündeki kullanıcılar `/api/randevular` üzerinde yalnızca kendilerine bağlı randevuları görebilir/güncelleyebilir.

### Örnek İstek
```bash
curl -i -k https://localhost:7041/api/klinikler
```

### Örnek Yanıt (`200 OK`)
```json
[
  {
    "klinikId": 1,
    "klinikAdi": "sau Veteriner",
    "acilisSaati": "09:00",
    "kapanisSaati": "17:00"
  }
]
```

### REST API Test Çıktısı
![REST API Test Çıktısı](docs/screenshots/07-rest-api-test.png)

---

## 8. MCP (Model Context Protocol) Entegrasyonu

Uygulama, **Streamable HTTP** taşıma katmanı üzerinden `https://localhost:7041/mcp` adresinde (**`MCP 2025-11-25`**) hizmet verir. `McpPolicy` yetkilendirme politikası hem özel **`McpBearer`** şemasını (`McpBearerAuthenticationHandler`) hem de tarayıcı oturum çerezini (`IdentityConstants.ApplicationScheme`) destekler. İstemciler `/Hesap/McpErisim` sayfasındaki kişisel anahtarla yalnızca ilgili kullanıcının rol ve sahiplik yetkileri kapsamında araç çağırabilir:

```text
Authorization: Bearer <KISISEL_API_ANAHTARI>
```

### Kullanılabilir MCP Araçları (`VeterinerMcpTools`)

| Araç Adı | Parametreler | Açıklama |
| :--- | :--- | :--- |
| `hizmetleri_listele` | `arama` (opsiyonel `string?`) | Kliniklerde sunulan tüm veteriner hizmetlerini ID, klinik adı, süre (dakika), ücret ve açıklama bilgileriyle listeler |
| `evcil_hayvanlarim` | — | Giriş yapan kullanıcının erişebildiği evcil hayvanları ID, ad, tür, ırk, doğum tarihi ve kilo bilgileriyle listeler (`Admin`/`Veteriner` tümünü, `Uye` kendi kayıtlarını görür) |
| `uygun_saatler` | `hizmetId` (`int`), `tarih` (`yyyy-MM-dd`) | İlgili hizmeti veren veteriner hekimleri ve seçilen gündeki uygun randevu saatlerini listeler |
| `asi_takvimi` | `hayvanAdi` (`string`) | Verilen evcil hayvanın geçmiş ve yaklaşan aşılarını durum bilgisiyle (`Tek doz / Belirtilmedi`, `Gecikti`, `Yaklaşıyor`, `Planlandı`) döner |
| `randevu_olustur` | `evcilHayvanId`, `veterinerId`, `hizmetId`, `tarihSaat` (`yyyy-MM-dd HH:mm` veya ISO-8601) | Çakışma ve müsaitlik kontrolü yaparak `Beklemede` durumunda randevu oluşturur (yalnızca `Admin` veya `Uye`) |

### MCP Inspector Bağlantı Ekranı
![MCP Inspector Bağlantı](docs/screenshots/08-mcp-inspector-baglanti.png)

### Örnek Araç Çalıştırma (`evcil_hayvanlarim` — `209 ms`)
```json
{
  "toplam": 1,
  "evcilHayvanlar": [
    {
      "HayvanId": 1,
      "Ad": "pamuk",
      "Tur": "tavşan",
      "Irk": "hollanda cücesi",
      "DogumTarihi": "2025-12-18",
      "Kilo": 1.3
    }
  ]
}
```

![MCP Inspector Araç Çıktısı](docs/screenshots/09-mcp-inspector-tool-output.png)

---

## 9. Güvenlik Notları

* **CSRF Koruması:** `Program.cs` üzerinde global `AutoValidateAntiforgeryTokenAttribute` aktiftir; MVC POST işlemleri anti-forgery token ile korunurken, yalnızca REST API controller'ları `[IgnoreAntiforgeryToken]` ile muaf tutulmuştur.
* **Kişisel Anahtar Güvenliği:** Gerçek `McpApiKey` değerleri depoya ve ekran görüntülerine **eklenmemiştir**. `/Hesap/McpAnahtarYenile` ile yeni anahtar üretildiğinde eski anahtar anında geçersiz olur. `McpBearerAuthenticationHandler` veritabanında `AsNoTracking()` ile eşleştirme yapar ve geçersiz/eksik anahtarda `401 Unauthorized` (`WWW-Authenticate: Bearer realm="VeterinerMcp"`) döner.
* **Kimlik ve Yetki İzolasyonu:** Oturum kapalıyken `/api` ve `/mcp` isteklerinde login sayfasına yönlendirme yerine `401`, yetki eksikliğinde `403` döner. `Uye` rolü diğer kullanıcıların hayvan, aşı ve randevu verilerine; `Veteriner` rolü diğer hekimlerin randevularına erişemez.