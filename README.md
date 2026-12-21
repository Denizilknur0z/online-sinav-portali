# Online Sınav Portalı

Akdeniz Üniversitesi – İnternet Programcılığı I dersi proje ödevi (Proje 7).

**Teknolojiler:** ASP.NET Core MVC 7.0 (net7.0), Entity Framework Core 7.0.20 (Code-First + Migration), SQL Server, Repository deseni, ASP.NET Core Identity (roller), SignalR, AJAX (jQuery), Bootstrap 5.

## İki arayüz

| Arayüz | Kim kullanır | Neler yapar |
|---|---|---|
| Yönetici paneli (sol menü) | `Admin` rolü | Kontrol paneli, sınav ve soru yönetimi (soru başına puan), AJAX ile aktif/pasif, tüm öğrenci sonuçları, SignalR ile canlı bildirim |
| Genel arayüz (üst menü) | Ziyaretçi ve `Student` rolü | Aktif sınavları görme, kayıt olma, giriş, sınava girme (geri sayım), otomatik puanlama, kendi sonuçlarını soru soru görme |

## Veri modeli

`Exam` 1-N `Question`, `Attempt` (öğrencinin sınava girişi) 1-N `Answer` (soruya verilen cevap). Kullanıcı ve roller Identity tablolarındadır (`AspNetUsers`, `AspNetRoles`).

## Hesaplar ve şifreler

Şifreler **kodda ve GitHub'da yoktur**; Identity bunları PBKDF2 ile hash'leyip saklar. İlk açılışta şu kullanıcılar oluşur: `admin` (Admin), `ayse`, `mehmet`, `zeynep` (Student). Şifreleri sen belirlersin:

`ExamPortal/appsettings.Development.example.json` dosyasını `appsettings.Development.json` adıyla kopyala ve `AdminPassword`, `StudentPassword` (en az 6 karakter) ve SQL şifresini doldur. Bu dosya `.gitignore` içindedir, GitHub'a gitmez.

## Örnek veriler (Seed Data)

Veritabanı boşsa uygulama açılırken 5 sınav (her birinde 5 soru, farklı süre/puan/aktiflik), 4 kullanıcı ve 6 örnek sınav sonucu eklenir (`Data/SeedData.cs`). Veri varsa tekrar eklemez.

## Çalıştırma

Gereken: .NET 7 SDK (7.0.x) ve bir SQL Server.

### Windows (Visual Studio 2022)
1. `ExamPortal.sln` dosyasını aç.
2. `appsettings.Development.json` oluştur ve yalnızca şunu yaz: `{ "AdminPassword": "sifre1", "StudentPassword": "sifre2" }`. Bağlantı için `appsettings.json` içindeki **LocalDB** kullanılır.
3. `F5` ile çalıştır. Migration otomatik uygulanır.

### macOS (VS Code + .NET CLI + Docker)
LocalDB Mac'te çalışmaz; SQL Server Docker ile çalıştırılır.

```bash
brew install colima docker
colima start --arch aarch64 --vm-type vz --vz-rosetta --cpu 2 --memory 4
docker run --platform linux/amd64 -e ACCEPT_EULA=Y -e "MSSQL_SA_PASSWORD=<guclu-sifre>" -p 1433:1433 --name exam-sql -d mcr.microsoft.com/mssql/server:2022-latest
```

`appsettings.Development.json` içine bağlantıyı (`Server=localhost,1433;Database=ExamPortalDb;User Id=sa;Password=...;TrustServerCertificate=True`) ve iki şifreyi yaz, sonra:

```bash
cd ExamPortal
ASPNETCORE_ENVIRONMENT=Development dotnet run
```

Tarayıcıda <http://localhost:5109> adresini aç.

## Migration komutları

```bash
dotnet ef migrations add MigrationName
dotnet ef database update
```

## Klasör yapısı (ExamPortal/)

| Klasör / dosya | Görevi |
|---|---|
| `Models/` | Tablolara karşılık gelen sınıflar: ApplicationUser, Exam, Question, Attempt, Answer |
| `ViewModels/` | Ekranlar için veri taşıyan 5 sınıf: Login, Register, ExamQuestions, TakeExam, Dashboard |
| `Data/` | `ApplicationDbContext` ve `SeedData` |
| `Repositories/` | ExamRepository, QuestionRepository, AttemptRepository (GetList, GetById, Add, Update, Delete) |
| `Controllers/` | Home, Account, Dashboard, Exam, Question, Attempt, Result |
| `Hubs/` | SignalR `ResultHub` |
| `Views/` | Razor sayfaları |
| `wwwroot/` | CSS, JS (AJAX ve SignalR), Bootstrap |

## Güvenlik notları

- Şifreler PBKDF2 hash olarak saklanır (Identity).
- Yetkilendirme rol bazlıdır: `[Authorize(Roles = "Admin")]`, `[Authorize(Roles = "Student")]`.
- Tüm POST isteklerinde CSRF doğrulaması vardır; AJAX isteği de token gönderir.
- Öğrenci yalnızca kendi sonucunu görebilir. Yönetici dışında kimse SignalR hub'ına bağlanamaz.
- Doğru cevaplar sınav çözme sayfasına gönderilmez; puanlama sunucuda yapılır.
- Bilinen sınır: sınav başlangıç saati formda taşınır, süre kontrolü buna dayanır.
