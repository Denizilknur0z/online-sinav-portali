# Online Sınav Portalı (Vize Aşaması – Yönetici Paneli)

Akdeniz Üniversitesi – İnternet Programcılığı I dersi proje ödevi.

**Teknolojiler:** ASP.NET Core MVC 7.0 (net7.0), Entity Framework Core 7.0.20 (Code-First + Migration),
Microsoft SQL Server, Repository Pattern, Cookie Authentication, Bootstrap 5, AJAX.

## Özellikler (Yönetici paneli)
- Yönetici girişi / çıkışı (Cookie Authentication, şifre hash'li saklanır)
- Kontrol paneli: veritabanından toplam / aktif / pasif sınav ve soru sayıları
- Sınav ekleme, listeleme, düzenleme, silme, süre belirleme
- Sınava çoktan seçmeli (A-D) soru ekleme, düzenleme, silme, doğru cevap belirleme
- AJAX ile sınavı aktif / pasif yapma (sayfa yenilenmeden)

## Örnek veriler (Seed Data)
Uygulama ilk açılışta veritabanı boşsa **5 örnek sınav (her birinde 5 soru)** ve bir yönetici ekler (`Data/VeriEkleyici.cs`). Veri varsa tekrar eklemez.

## Yönetici hesabı ve şifresi
Yönetici şifresi **kodda ve GitHub'da yoktur**. Kullanıcı adı `admin`'dir; şifreyi sen belirlersin:
`SinavPortali/appsettings.Development.example.json` dosyasını `appsettings.Development.json` adıyla kopyalayıp
`YoneticiSifresi` satırına istediğin şifreyi yaz. Bu dosya `.gitignore` içindedir, GitHub'a gitmez.
Veritabanı boşken uygulama bu şifreyle yöneticiyi oluşturur ve şifreyi **hash'leyerek** kaydeder.
(Yönetici zaten varsa şifre değişmez. `YoneticiSifresi` yoksa yönetici oluşturulmaz ve konsolda uyarı çıkar.)

## Gereksinimler
- .NET 7 SDK (7.0.x) – <https://dotnet.microsoft.com/download/dotnet/7.0>
- Bir SQL Server (Windows'ta LocalDB, Mac'te Docker)

---

## Windows (Visual Studio 2022 – okul bilgisayarı)
1. `SinavPortali.sln` dosyasını Visual Studio 2022 ile açın.
2. `appsettings.Development.json` dosyasını oluşturup yalnızca şu satırı yazın: `{ "YoneticiSifresi": "sifreniz" }`. Bağlantı için ayar gerekmez: `appsettings.json` içindeki bağlantı **LocalDB** kullanır
   (`Server=(localdb)\MSSQLLocalDB;Database=SinavPortaliDb;Trusted_Connection=True`).
   LocalDB, Visual Studio ile birlikte gelir.
3. `F5` ile çalıştırın. Uygulama açılırken **Migration'ları otomatik uygular** ve veritabanını oluşturur.
4. Elle yapmak isterseniz: *Araçlar > NuGet Paket Yöneticisi > Paket Yöneticisi Konsolu*:
   ```
   Update-Database
   ```
   Yeni migration eklemek için: `Add-Migration MigrationAdi`
5. Okulda farklı bir SQL Server kullanılacaksa `appsettings.json` içindeki `VarsayilanBaglanti` değerini değiştirin.

## macOS (VS Code + .NET CLI + Docker)
LocalDB Mac'te çalışmaz, bu yüzden SQL Server Docker ile çalıştırılır.

1. .NET 7 SDK kurun ve Docker çalıştırma ortamını hazırlayın (Docker Desktop **ya da** Colima):
   ```bash
   brew install colima docker
   colima start --arch aarch64 --vm-type vz --vz-rosetta --cpu 2 --memory 4
   ```
2. SQL Server'ı başlatın (Apple Silicon'da Rosetta ile `amd64` imajı çalışır):
   ```bash
   docker run --platform linux/amd64 -e ACCEPT_EULA=Y -e "MSSQL_SA_PASSWORD=GucluSifre123!" \
     -p 1433:1433 --name sinav-sql -d mcr.microsoft.com/mssql/server:2022-latest
   ```
   (Sonraki kullanımlarda sadece `docker start sinav-sql`.)
3. Ayar dosyasını hazırlayın. `SinavPortali/appsettings.Development.example.json` dosyasını
   `appsettings.Development.json` adıyla kopyalayıp SQL şifresini ve `YoneticiSifresi` değerini yazın. Bu dosya `.gitignore` içindedir, **GitHub'a gitmez**.
4. Çalıştırın:
   ```bash
   cd SinavPortali
   dotnet tool restore        # dotnet-ef aracını kurar
   dotnet ef database update  # Migration'ları uygular (uygulama da açılışta otomatik uygular)
   dotnet run
   ```
5. Tarayıcıda <http://localhost:5109> adresini açın.

## Migration komutları
```bash
dotnet ef migrations add MigrationAdi   # model değişince yeni migration üretir
dotnet ef database update               # veritabanına uygular
```

## Klasör yapısı (SinavPortali/)
| Klasör / dosya | Görevi |
|---|---|
| `Models/` | Veritabanı tablolarına karşılık gelen sınıflar (Yonetici, Sinav, Soru) |
| `ViewModels/` | Formlar ve ekranlar için veri taşıyan sınıflar |
| `Data/` | `UygulamaDbContext` (EF Core) ve şifre yardımcısı |
| `Repositories/` | Veritabanı işlemleri (Interface + sınıf) |
| `Controllers/` | Hesap, Panel, Sinav, Soru controller'ları |
| `Views/` | Razor sayfaları |
| `Migrations/` | EF Core migration dosyaları |
| `wwwroot/` | CSS, JS, Bootstrap |
| `Program.cs` | Uygulamanın ayarları ve başlangıç noktası |
| `appsettings.json` | Ayarlar ve connection string |

## Güvenlik notları
- Şifreler veritabanında PBKDF2 hash olarak tutulur.
- Tüm POST isteklerinde CSRF (antiforgery) doğrulaması vardır; AJAX isteği de token gönderir.
- Yönetici sayfaları `[Authorize]` ile korunur.
- Gerçek SQL şifreleri GitHub'a yüklenmez (`appsettings.Development.json` ignore edilmiştir).
