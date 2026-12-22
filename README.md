# Online Sınav Portalı

Akdeniz Üniversitesi – İnternet Programcılığı I dersi proje ödevi (Proje 7).

**Teknolojiler:** ASP.NET Core MVC 7.0 (net7.0), Entity Framework Core 7.0.20 (Code-First + Migration), SQL Server, Repository deseni, ASP.NET Core Identity (roller), AutoMapper, SignalR, AJAX (jQuery), Bootstrap 5.

Kod (sınıf, metot, değişken, yorum) İngilizcedir. Kullanıcının gördüğü her şey Türkçedir: arayüz metinleri `ExamPortal/Resources/SharedResource.resx` dosyasında ve view'larda, örnek ders/sınav/soru/kullanıcı verileri `Data/SeedData.cs` içindedir.

## Roller ve arayüzler

| Rol | Arayüz | Neler yapar |
|---|---|---|
| Admin | Sol menülü panel | Kullanıcı (öğretmen/öğrenci) oluşturma, arama, düzenleme, aktif/pasif; ders oluşturma, öğretmen atama, derse öğrenci ekleme, arşivleme; tüm sınavları ve genel istatistikleri görme |
| Teacher | Sol menülü panel | Kendi derslerinde sınav kopyalama (kopya taslak olur, atama ve sonuç taşınmaz), sınav oluşturma, soru ekleme (soru başına puan), öğrenci atama, yayına alma, sonuçları görme/yayımlama |
| Student | Üst menülü genel arayüz | Kendi hesabını açma, atanmış sınavları görme, sınava girme (sunucu süreli), sonucunu görme |

Her kullanıcı profil menüsünden şifresini değiştirebilir. Kendi kendine kayıt olan herkes `Student` olur. `Admin` ve `Teacher` hesabını yalnızca yönetici açar.

## Arayüz

Tasarım yönü "Sharp & Intuitive": beyaz yüzeyler, tek vurgu rengi, ince kenarlıklar, 4-6 px köşe. Ortak tasarım dili `wwwroot/css/site.css` dosyasındadır; view'lardaki Bootstrap sınıfları bu dosyada yeniden stillenir. Gradient, koyu tema, dashboard kartı ve hap rozet yoktur. Bootstrap 5 ve jQuery korunur. Yazı tipleri (Inter, Inter Tight, JetBrains Mono) Google Fonts'tan yüklenir; internet yoksa sistem yazı tipine düşer.
- Üst çubukta role göre sekmeler vardır: Öğrenci (Sınavlarım), Öğretmen (Kontrol Paneli, Sınavlar, Derslerim), Yönetici (ayrıca Kullanıcılar).
- Öğrenci ana sayfası doğrudan sınav listesidir: ad, ders, tarih, süre, durum ve Katıl butonu. Filtre sekmeleri vardır.
- Sınav durumları her ekranda aynı renkte nokta ve metinle gösterilir: Açık (mavi), Devam ediyor (turuncu), Yaklaşan (boş daire), Tamamlandı (yeşil), Kapandı (gri).
- Sınav ekranı bir sınav kâğıdı gibidir: sade üst çubuk, kalan süre (son dakika kırmızı), soru metni, şıklar, numaralı soru gezgini ve ilerleme çizgisi.
- Sayfa genel ölçeği %90'dır (`body { zoom: .9 }`). Telefonda üst menü kaydırılabilir, tablolar kendi içinde kayar.

## Sınav akışı

1. Öğretmen sınav oluşturur (taslak), soru ekler, derse kayıtlı öğrencilere atar ve yayına alır.
2. Öğrenci "Sınava Başla" der; **deneme sunucuda oluşur**, bitiş zamanı sunucu hesaplar.
3. Cevaplar şık seçildikçe AJAX ile kaydedilir. Sayfa yenilense de cevap ve kalan süre korunur.
4. Süre dolunca ya da "Sınavı Bitir" ile sınav puanlanır. İki kez gönderim ikinci sonuç üretmez.
5. Öğretmen sonuçları yayımlayana kadar öğrenci puanını göremez. Doğru cevaplar ayrıca öğretmenin iznine bağlıdır.
6. Öğretmen isterse "Soruları öğrenci başına karıştır" seçeneğini de açar (soru numaraları ekranda yine 1'den başlar).
7. Öğretmen isterse "Şıkları öğrenci başına karıştır" seçeneğini açar: her öğrenci şıkları farklı sırada görür, aynı öğrenci için sıra yenilemede değişmez. Cevap, ekrandaki harfe değil şıkkın asıl harfine göre puanlanır; sonuç ekranında şık metni gösterilir.
8. Sınava öğrenci girdikten sonra sorular, ders ve geçme notu değişmez; sınav silinemez (geçmiş korunur).

## Hesaplar ve şifreler

Şifreler **kodda ve GitHub'da yoktur**; Identity bunları PBKDF2 ile hash'leyip saklar. İlk açılışta şu kullanıcılar oluşur: `admin`, `teacher`, `ayse`, `mehmet`, `zeynep` (derslere kayıtlı), `can` (hiçbir derse kayıtlı değil).

Şifreleri `ExamPortal/.env.example` dosyasını `.env` adıyla kopyalayıp doldurarak ver (`AdminPassword`, `TeacherPassword`, `StudentPassword`, en az 6 karakter). SQL bağlantısı için `appsettings.Development.example.json` dosyasını `appsettings.Development.json` adıyla kopyala. İkisi de `.gitignore` içindedir.

## Örnek veriler (Seed Data)

Veritabanı boşsa uygulama açılırken 3 rol, 6 kullanıcı, 2 ders, 5 sınav (her biri 5 soru), atamalar ve 6 örnek sonuç eklenir (`Data/SeedData.cs`). Veri varsa tekrar eklemez.

## Çalıştırma

Gereken: .NET 7 SDK (7.0.x) ve bir SQL Server.

### Windows (Visual Studio 2022)
1. `ExamPortal.sln` dosyasını aç.
2. `appsettings.Development.json` oluştur: `{ "AdminPassword": "...", "TeacherPassword": "...", "StudentPassword": "..." }`. Bağlantı için `appsettings.json` içindeki **LocalDB** kullanılır.
3. `F5` ile çalıştır. Migration otomatik uygulanır.

### macOS (VS Code + .NET CLI + Docker)
```bash
brew install colima docker
colima start --arch aarch64 --vm-type vz --vz-rosetta --cpu 2 --memory 4
docker run --platform linux/amd64 -e ACCEPT_EULA=Y -e "MSSQL_SA_PASSWORD=<guclu-sifre>" -p 1433:1433 --name exam-sql -d mcr.microsoft.com/mssql/server:2022-latest
```
`appsettings.Development.json` içine bağlantıyı (`Server=localhost,1433;Database=ExamPortalDb;User Id=sa;Password=...;TrustServerCertificate=True`) ve üç şifreyi yaz, sonra:
```bash
cd ExamPortal
ASPNETCORE_ENVIRONMENT=Development dotnet run
```
Tarayıcıda <http://localhost:5109> adresini aç.

## Klasör yapısı (ExamPortal/)

| Klasör / dosya | Görevi |
|---|---|
| `Models/` | Tablo sınıfları: ApplicationUser, Course, CourseEnrollment, Exam, ExamAssignment, Question, Attempt, Answer |
| `ViewModels/` | Form ve ekran modelleri (Login, Register, UserForm, CourseForm, ExamForm, QuestionForm, TakeExam, ExamResults, Dashboard...) |
| `Mapping/` | AutoMapper profili (Model <-> ViewModel) |
| `Data/` | `ApplicationDbContext`, `SeedData`, claim fabrikası |
| `Repositories/` | CourseRepository, ExamRepository, QuestionRepository, AttemptRepository |
| `Controllers/` | Home, Account, Dashboard, User, Course, Exam, Question, Result, Attempt |
| `Hubs/` | SignalR `ResultHub` |
| `Resources/` | Ekran metinleri (`SharedResource.resx`) |
| `Views/`, `wwwroot/` | Razor sayfaları, CSS, JS, Bootstrap |

## Güvenlik

- Şifreler PBKDF2 hash (Identity). Pasif hesap giriş yapamaz, açık oturumu kapanır.
- Kullanıcı, ders ve sınav listeleri 10'ar kayıtla sayfalanır (`Models/PagedList.cs`); arama ve rol filtresi sayfa değişince korunur.
- Rol bazlı `[Authorize]`; öğretmen yalnızca kendi ders/sınav/sorularına, öğrenci yalnızca kendisine atanmış sınavlara ve kendi denemesine ulaşır (sunucuda doğrulanır).
- Tüm POST ve AJAX isteklerinde CSRF doğrulaması. Formlar ViewModel kullanır (overposting engeli).
- Süre sunucu saatiyle doğrulanır (UTC). Sınav ekranına doğru cevap gönderilmez.
- (ExamId, UserId) benzersiz indeksi çift başlatmayı ve çift gönderimi engeller.

## Bilinen sınırlar

Soru bankası yok (sorular sınava bağlı), yalnızca tek doğru seçenekli sorular, e-posta ve şifre sıfırlama (unutulan şifre) yok, CSV dışa aktarma yok, sonuç sayfasındaki öğrenci listeleri sayfalanmaz, veritabanı çağrıları hocanın örneği gibi eşzamanlıdır (async değil). Windows/LocalDB/Visual Studio 2022 denenmedi.
