# Trafik Cezası Yönetim ve Onay Modülü

.NET 9 / ASP.NET Core MVC ile geliştirilmiş, trafik cezalarının bir onay iş akışı üzerinden
takip edildiği bir yönetim sistemi. Araçlar tanımlanır, araçlara ceza kesilir; her ceza
**Yönetici → Finans** onayından geçerek tamamlanır ya da reddedilir. Tüm işlemlerin geçmişi
tutulur.

## İçindekiler

- [Hızlı Başlangıç](#hızlı-başlangıç)
- [Mimari](#mimari)
- [Roller ve Yetkiler](#roller-ve-yetkiler)
- [Ekranlar ve İşleyiş](#ekranlar-ve-i̇şleyiş)
  - [Araçlar](#araçlar)
  - [Cezalar ve Onay Süreci](#cezalar-ve-onay-süreci)
  - [Kullanıcılar](#kullanıcılar)
  - [Profilim / Ayarlarım](#profilim--ayarlarım)
- [Örnek Veri (Seed)](#örnek-veri-seed)
- [Dil Desteği](#dil-desteği)

## Hızlı Başlangıç

### Gereksinimler

- .NET 9 SDK
- SQL Server (LocalDB, Express veya tam sürüm — hepsi çalışır)

### 1. Veritabanı bağlantısını ayarlayın

`src/TrafficPenalty.Api/appsettings.json` içindeki `ConnectionStrings:DefaultConnection`
değeri depoyu hazırlayan geliştiricinin kendi SQL Server'ına işaret ediyor — **kendi
makinenizdeki bir sunucuya göre değiştirmeniz gerekir**. Örnek:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=TrafficPenaltyDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
}
```

### 2. Veritabanını oluşturun

Migration'lar uygulama başlarken otomatik uygulanmaz; ilk çalıştırmadan önce elle
uygulamanız gerekir. İki eşdeğer yoldan biriyle:

**Visual Studio (Package Manager Console)** — Default project olarak
`TrafficPenalty.Persistence` seçiliyken:
```powershell
Update-Database
```

**.NET CLI**:
```bash
dotnet tool install --global dotnet-ef   # daha önce kurmadıysanız
dotnet ef database update --project src/TrafficPenalty.Persistence --startup-project src/TrafficPenalty.Api
```

### 3. Çalıştırın

```bash
dotnet build
dotnet run --project src/TrafficPenalty.Api/TrafficPenalty.Api.csproj
```

Uygulama ilk açılışta rolleri ve aşağıdaki 4 kullanıcıyı otomatik oluşturur (`ClaimSeeder`).
Tarayıcıda açılan giriş ekranından bu bilgilerle giriş yapabilirsiniz:

| E-posta | Kullanıcı Adı | Şifre | Rol |
|---|---|---|---|
| `admin@trafficpenalty.local` | `admin` | `Password1!` | Admin |
| `yonetici@trafficpenalty.local` | `yonetici` | `Password1!` | Yönetici |
| `finans@trafficpenalty.local` | `finans` | `Password1!` | Finans |
| `gorevli@trafficpenalty.local` | `gorevli` | `Password1!` | Görevli |

Sistemde başlangıçta hiç araç/ceza yok; Admin veya Görevli ile giriş yaptıktan sonra "Yeni
Araç"/"Yeni Ceza" ile elle ekleyebilir, ya da aşağıdaki [Örnek Veri](#örnek-veri-seed)
script'iyle toplu örnek veri yükleyebilirsiniz.

## Mimari

```
src/
├── TrafficPenalty.Domain          → Entity'ler (Vehicle, Penalty, ...) ve enum'lar (dış bağımlılığı yok)
├── TrafficPenalty.Application     → CQRS command/query handler'ları, validation, servis arayüzleri (Domain'e bağımlı)
├── TrafficPenalty.Infrastructure  → Application arayüzlerinin implementasyonları (Identity, EF Core ile veri erişimi)
├── TrafficPenalty.Persistence     → EF Core DbContext, migration'lar, repository implementasyonları, seed
├── TrafficPenalty.Deploy.Datas    → Rol/kullanıcı seed JSON dosyaları (roles.json, users.json)
└── TrafficPenalty.Api             → ASP.NET Core MVC (Controller + Razor View), DI kayıtları, sayfa/CSS/JS
```

Bağımlılık yönü: `Api → Infrastructure/Persistence → Application → Domain`. `Application`
katmanı Identity/EF Core gibi somut teknolojilere bağımlı değildir; her şey arayüzler
(`IVehicleRepository`, `IUserManagementService`, `ISignInService` gibi) üzerinden konuşur,
gerçek implementasyonlar `Infrastructure`/`Persistence`'ta, DI kayıtları
`InfrastructureServiceCollectionExtensions.cs`'te toplanır.

**CQRS deseni**: Her özellik (`Handlers/<Alan>/Commands|Queries/`) bir dosyada FluentValidation
validator'ı + Command/Query isteği + Handler'ı bir arada barındırır. `ISender` arayüzü,
controller'ların komut/sorguları handler'lara reflection ile yönlendirmesini sağlar.

**Yetkilendirme**: Claim tabanlı. Her işlem bir permission koduna (`Vehicles.Create`,
`Penalties.Approve.Yonetici` gibi) karşılık gelir; controller action'ları
`[Permission("...")]` attribute'uyla korunur. Kullanıcı giriş yaptığında rolüne ait
permission kodları cookie'ye claim olarak yazılır.

## Roller ve Yetkiler

| Rol | Yapabildikleri |
|---|---|
| **Admin** | Her şey: araç/ceza CRUD (silme dahil), tüm onay/red işlemleri, reddedilen/tamamlanan cezayı yeniden açma, kullanıcı oluşturma |
| **Görevli** | Araç ekleme/düzenleme/görüntüleme, ceza ekleme/düzenleme (sadece henüz onay sürecine girmemiş cezalar)/görüntüleme |
| **Yönetici** | Sadece onay sürecinin 1. aşamasını yönetir: bekleyen cezaları görüntüler, onaylar veya reddeder |
| **Finans** | Sadece onay sürecinin 2. aşamasını yönetir: Yönetici onayından geçmiş cezaları görüntüler, onaylar veya reddeder |

Roller ve permission eşlemeleri `src/TrafficPenalty.Deploy.Datas/roles.json`'da tanımlıdır;
uygulama her başlangıçta bu dosyayı okuyup veritabanıyla senkronize eder (yeni bir permission
eklenirse otomatik yansır).

## Ekranlar ve İşleyiş

### Araçlar

`/Vehicles` — Plaka, Araç Tipi (Binek / Çekici / Dorse / Kiralık Araç), Marka, Model
bilgileriyle listelenir; plaka ile aranabilir, tipe göre filtrelenebilir. Araç ekleme/
düzenleme/görüntüleme açılır pencere (modal) içinde yapılır. Bir aracın **ilişkili cezası
varsa silinemez** — silme denenirse uyarı gösterilir; önce o cezaların silinmesi gerekir.

### Cezalar ve Onay Süreci

`/Penalties` — Her ceza şu durumlardan birindedir ve akış tek yönlüdür:

```
Yeni oluşturulan ceza
        │
        ▼
 Yönetici Onayında  ──(Yönetici reddeder)──►  Reddedildi
        │
   (Yönetici onaylar)
        │
        ▼
  Finans Onayında  ──(Finans reddeder)──►  Reddedildi
        │
   (Finans onaylar)
        │
        ▼
     Onaylandı (Tamamlandı)
```

- Bir ceza oluşturulduğu anda otomatik **Yönetici Onayında** durumuna düşer.
- **Yönetici**, kendi aşamasındaki cezayı onaylar (bir sonraki aşamaya geçer) ya da reddeder
  (reddederken neden yazması zorunludur).
- **Finans**, Yönetici onayından geçen cezayı onaylar (Onaylandı) ya da reddeder.
- **Reddedilen** ya da **Onaylanan** bir ceza normal onay/red akışına bir daha giremez —
  yalnızca **Admin**, "Yeniden Aç" ile onu tekrar Yönetici Onayında durumuna döndürebilir
  (neden belirtmesi zorunludur); süreç böylece baştan işler.
- **Ceza düzenleme** (tutar/tarih/konum/açıklama) sadece cezanın **hiç işlem görmemiş**
  (Yönetici Onayında) durumdayken mümkündür — onay sürecine girmiş bir cezayı düzenlemek
  için önce Admin'in onu yeniden açması gerekir.
- **Onay Geçmişi**: her ceza detay sayfasında, o cezada gerçekleştirilen her işlemin (onay,
  red, yeniden açma, düzenleme) kim tarafından, ne zaman, hangi durumdan hangi duruma
  yapıldığı ve açıklaması listelenir.
- Ceza **silme** yalnızca Admin'e açıktır.

### Kullanıcılar

`/Users` — Sadece **Admin** erişebilir. Sistemdeki kullanıcıları (e-posta, kullanıcı adı,
ad-soyad, rol) listeler; "Yeni Kullanıcı" ile e-posta, kullanıcı adı, ad-soyad, şifre ve rol
belirtilerek yeni bir hesap oluşturulabilir.

### Profilim / Ayarlarım

Üst menüdeki kullanıcı adına tıklayınca açılan menüden erişilir:

- **Profilim**: kendi kullanıcı adınızı/e-postanızı güncelleyebilir, mevcut şifrenizi
  doğrulayarak yeni bir şifre belirleyebilirsiniz. Değişiklik sonrası oturumunuz kesilmeden
  bilgileriniz anında güncellenir.
- **Ayarlarım**: arayüz dilini (Türkçe/İngilizce) buradan değiştirebilirsiniz.

## Örnek Veri (Seed)

Araç ve Ceza için otomatik bir seed mekanizması yoktur; UI üzerinden manuel eklenebilir ya da
depo kökündeki [`seed-data.sql`](seed-data.sql) script'i çalıştırılarak örnek veri (5 araç, 8
ceza — onay sürecinin her aşamasından örnekler: Yönetici Onayında, Finans Onayında,
Onaylandı, Reddedildi — doğru Onay Geçmişi kayıtlarıyla birlikte) eklenebilir.

1. Uygulamayı en az bir kez çalıştırıp migration'ların uygulandığından ve seed
   kullanıcılarının oluştuğundan emin olun (bkz. [Hızlı Başlangıç](#hızlı-başlangıç)).
2. `seed-data.sql` dosyasını veritabanına (SSMS, Azure Data Studio veya `sqlcmd`) çalıştırın:
   ```bash
   sqlcmd -S <sunucu> -d <veritabani_adi> -i seed-data.sql
   ```
3. Script idempotent değildir — tekrar çalıştırırsanız veriyi yineler. Gerekirse önce script
   sonundaki "Temizlik" bölümündeki `DELETE` komutlarıyla önceki test verisini temizleyin.

## Dil Desteği

Arayüz Türkçe ve İngilizce olarak sunulur (`ApplicationResources.resx` / `.en.resx`). Dil
tercihi bir cookie'de tutulur; **Ayarlarım** sayfasından değiştirilir.
