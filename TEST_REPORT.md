# TEST_REPORT – Vize Teslim Öncesi Kontrol Raporu

**Proje:** Online Sınav Portalı (yönetici paneli) · **Test tarihi:** 27 Kasım 2026
**Ortam:** macOS (Apple Silicon M4), .NET SDK 7.0.410, SQL Server 2022 (Docker + Rosetta), uygulama `http://localhost:5109`

**Özet:** 55 otomatik kontrolün 55'i **başarılı**. Test edilemeyenler 4. bölümde açıkça yazılıdır.

## 1. Test yöntemi

- Uygulama gerçekten çalıştırıldı (`dotnet run`, Development ortamı, gerçek SQL Server).
- İstekler `curl` ile gönderildi (cookie saklanarak; form ve CSRF token'ları sayfadan okundu). Sonuçlar hem HTTP cevabından hem de **doğrudan SQL Server sorgusuyla** (`sqlcmd`) kontrol edildi.
- Testler kendi oluşturduğu "TEST" sınavı ve sorusu üzerinde çalıştı, işi bitince sildi. **5 örnek sınav, 25 soru ve yönetici hesabı testten önce ve sonra aynıdır** (1 yönetici, 5 sınav, 25 soru, 3 aktif sınav).
- Sadece Identity (otomatik artan Id) sayacı ilerler; örnek veriler değişmez.

## 2. Fonksiyonel testler

| # | Test | Durum | Nasıl test edildi |
|---|---|---|---|
| 1 | Doğru kullanıcı adı ve şifreyle giriş | Başarılı | `admin` ile POST → 302 yönlendirme, ardından panel 200 |
| 2 | Yanlış şifreyle girişin engellenmesi | Başarılı | Yanlış şifre → form hata mesajıyla tekrar (200), cookie yok, panel 302 ile girişe atıyor |
| 3 | Boş giriş formu reddi | Başarılı | Boş kullanıcı/şifre → 200 (form tekrar) |
| 4 | Yeni sınav oluşturma | Başarılı | POST → 302; DB'de satır var (süre 25, aktif) |
| 5 | Sınav düzenleme | Başarılı | POST → 302; DB'de süre 40 oldu. Geçersiz düzenleme reddedildi; olmayan Id → 404 |
| 6 | Sınav silme | Başarılı | POST → 302; DB'de satır yok |
| 7 | Soru ekleme | Başarılı | POST → 302; DB'de doğru cevap `C` |
| 8 | Soru düzenleme | Başarılı | POST → 302; DB'de doğru cevap `D` oldu |
| 9 | Soru silme | Başarılı | POST → 302; DB'de satır yok |
| 10 | Sınav silinince bağlı soruların silinmesi | Başarılı | Sınava soru eklendi (1 soru), sınav silindi → `Sorular`'da o sınavın sorusu 0 |
| 11 | AJAX ile aktif/pasif (sayfa yenilenmeden) | Başarılı (HTTP düzeyinde) | `AktifPasifYap` POST → `{"aktifMi":false}`, DB'de 0; tekrar → `true`. Token'sız istek 400. Sayfada `sinav-durum.js` ve `data-id` var. **JS'in tarayıcıda tıklanması otomatik test edilmedi** (bkz. 4) |
| 12 | Dashboard işlemlerden sonra güncelleniyor | Başarılı | Sınav ekleyince toplam +1, aktif +1; soru ekleyince soru +1; AJAX ile pasif yapınca aktif −1; silince başlangıç değerlerine döndü |
| 13 | Boş/geçersiz form reddi | Başarılı | Boş başlık, süre 0, süre 999, boş soru, doğru cevap `Z` → hata mesajı gösterildi, DB'ye yazılmadı |
| 14 | Çıkış sonrası erişimin engellenmesi | Başarılı | Çıkış → 302; sonra `/`, `/Sinav`, `/Sinav/Ekle`, `/Soru/Index/3`, `/Sinav/Duzenle/3` ve AJAX adresi 302 ile girişe yönlendirdi |
| 15 | Yeniden başlatmada verilerin korunması | Başarılı | Test sınavı oluşturulup uygulama kapatılıp açıldı; sınav duruyor |
| 16 | Seed Data'nın tekrarlanmaması | Başarılı | Uygulama tekrar tekrar açıldı; yönetici ve sınav sayısı artmadı (1 / 5 + test sınavı) |
| 17 | CSRF koruması | Başarılı | Token'sız POST (giriş, AJAX) → 400 |
| 18 | Çevrimdışı çalışma | Kısmen test edildi | Sayfalarda dış (`http`) bağlantı yok; Bootstrap/jQuery `wwwroot/lib`'den yerel geliyor, tüm CSS/JS adresleri 200. **İnternet fiilen kapatılarak denenmedi** |

## 3. Küçük görsel düzenlemeler

| Düzenleme | Durum | Nasıl doğrulandı |
|---|---|---|
| Sol menüde aktif sayfa belli | Başarılı (HTML düzeyinde) | Panel, Sınavlar ve Yeni Sınav sayfalarında ilgili bağlantıda `active` sınıfı var |
| Ekle/Düzenle formları ekrana yayılmıyor | Başarılı (HTML düzeyinde) | 4 formda `card col-lg-7` sınıfı var |
| Aktif/Pasif butonu tıklanabilir görünüyor | Başarılı (HTML/CSS düzeyinde) | Butonlarda `title` ipucu, başlıkta "(değiştirmek için tıkla)", CSS'te `cursor: pointer` + hover halkası |

Bu üç düzenlemenin **ekrandaki görüntüsü** gözle kontrol edilmedi; yalnızca HTML/CSS çıktısı doğrulandı.

## 4. Test edilemeyenler / sınırlar

- **Windows ve Visual Studio 2022:** Test edilemedi (Windows erişimi yok). `.sln` biçimi VS 2022 (sürüm 17) ve proje `net7.0` olduğu için uyumludur ama **fiilen açılıp derlenmedi.**
- **LocalDB bağlantısı** (`appsettings.json`): Mac'te çalışmaz, test edilemedi. Mac'te Docker'daki SQL Server ile test edildi. Okulda ilk iş F5 ile açılışı deneyin.
- **Tarayıcıda gözle kontrol:** Otomatik testler HTTP düzeyindedir. JavaScript'in (AJAX buton, doğrulama, açılır profil menüsü) tarayıcıda çalışması ve görünüm bu raporda otomatik doğrulanmadı.
- **Gerçek internet kesintisi:** Denenmedi (bkz. test 18).
- **PDF yönergesi:** PDF'nin yalnızca düz metni okunabildi; iş paketleri tablosu bozuk çıktı. Vize gereksinimleri, senin yazdığın listeye göre doğrulandı (bkz. 5).

## 5. Yönerge / vize gereksinimleri kontrolü

| Gereksinim | Durum | Karşılayan dosya ve metotlar |
|---|---|---|
| Proje 7: Online Sınav Portalı | Uygun | Öğrenci no son rakamı 7 |
| .NET 7 / Core MVC | Karşılandı | `SinavPortali.csproj` → `net7.0`; `Program.cs` → `AddControllersWithViews` |
| EF Core 7.0.20 | Karşılandı | `.csproj`: `Microsoft.EntityFrameworkCore.SqlServer` ve `.Design` 7.0.20; araç `dotnet-ef` 7.0.20 (`.config/dotnet-tools.json`) |
| Veritabanı tasarımı | Karşılandı | 3 tablo, 1-N ilişki: `Models/Yonetici.cs`, `Sinav.cs`, `Soru.cs` |
| Model ve ViewModel sınıfları | Karşılandı | `Models/*.cs`; `ViewModels/GirisViewModel`, `SinavViewModel`, `SoruViewModel`, `DashboardViewModel` |
| SQL Server bağlantısı, Code-First, Migration | Karşılandı | `Data/UygulamaDbContext.cs`; `Program.cs` → `UseSqlServer`; `appsettings.json`; `Migrations/..._IlkOlusturma.cs`; açılışta `Database.Migrate()` |
| Repository yapısı | Karşılandı | `Repositories/` (Sinav, Soru, Yonetici; interface + sınıf); DI: `Program.cs` → `AddScoped` |
| Yönetici paneli tasarımı | Karşılandı | `Views/Shared/_Layout.cshtml` (sol menü, profil menüsü), `Views/Panel/Index.cshtml`; Bootstrap 5 (`wwwroot/lib`) |
| Cookie ile giriş ve yetkilendirme | Karşılandı | `HesapController.Giris/Cikis`; `Program.cs` → `AddAuthentication/AddCookie`; `[Authorize]` Panel/Sinav/Soru controller'larında |
| Yönetici sayfaları | Karşılandı | `PanelController`, `SinavController`, `SoruController` ve `Views/` |
| En az bir yerde AJAX | Karşılandı | `SinavController.AktifPasifYap` + `wwwroot/js/sinav-durum.js` |
| Dashboard istatistikleri (veritabanından) | Karşılandı | `PanelController.Index` → `SinavRepository.Say/AktifSay`, `SoruRepository.Say` |
| Sınav süresi, çoktan seçmeli şıklar, doğru cevap | Karşılandı | `Sinav.SureDakika`; `Soru.SecenekA-D`, `DogruSecenek` |
| Şifreler düz metin değil | Karşılandı | `Data/SifreYardimci.cs` (PBKDF2 + tuz) |
| Form doğrulama, CSRF | Karşılandı | Data Annotations + `ModelState.IsValid`; `AutoValidateAntiforgeryToken` (test 13, 17) |
| Seed Data | Karşılandı | `Data/VeriEkleyici.cs` (5 sınav, 25 soru, yönetici) |
| GitHub'a yükleme | **Kısmen** | Repo private olarak oluşturuldu ve ilk sürüm yüklendi. Son değişiklikler (seed, tema, bu düzeltmeler) henüz yüklenmedi, bkz. 6 |
| Final işleri (SignalR, Identity, rol, genel arayüz, video) | Kapsam dışı | Bilerek yapılmadı |

## 6. Teslim kontrolü

| Kontrol | Durum | Not |
|---|---|---|
| Hatasız derleme | Başarılı | `dotnet build` → 0 uyarı, 0 hata |
| Hassas bilgi | Başarılı | SQL şifresi, tüm git geçmişinde yok. `appsettings.Development.json` `.gitignore`'da; repoda yalnızca şifresiz `.example.json` var |
| Yönetici şifresi | Başarılı | Şifre kodda ve dökümanlarda yok; `appsettings.Development.json` (`.gitignore`'da) içindeki `YoneticiSifresi` ayarından okunur ve DB'de hash olarak durur. Ayarsız ve ayarlı çalıştırma geçici veritabanında denendi |
| README adımları | Kısmen doğrulandı | Mac adımları (Docker, `dotnet ef`, `dotnet run`) bu oturumda uygulandı. Windows/Visual Studio adımları test edilemedi |
| Rehber ve sözlü sorular kodla uyumlu | Başarılı | Kod değişikliklerine (seed, profil menüsü, ilişki ayarının sadeleşmesi, kullanılmayan repository metotlarının silinmesi) göre güncellendi |
| GitHub'a yüklenme durumu | **Güncel değil** | Bu oturumdaki son değişiklikler yerelde; GitHub'a gönderilmedi |

## 7. Bu aşamada bulunan ve düzeltilen konular

| Konu | Düzeltme |
|---|---|
| `YoneticiRepository.HerhangiBiriVarMi/Ekle` kullanılmıyordu (seed `VeriEkleyici`'ye taşınmıştı) | İki metot ve interface satırları silindi |
| `Program.cs` içinde kullanılmayan `using SinavPortali.Models` | Silindi |
| `UygulamaDbContext`'te gereksiz ilişki ayarı (`HasOne/WithMany/HasForeignKey/Cascade`) | Silindi; EF aynı sonucu isimlendirmeden çıkarıyor. Boş migration (`Up()` boş) ile **şemanın değişmediği** doğrulandı, cascade testi tekrar geçti |
| `AccessDeniedPath` (rol yok, kullanılmıyordu) | Silindi |
| Test betiğinde 3 hatalı beklenti (HTML'de kodlanmış Türkçe karakterler, çift eşleşme, sınav sayısı) | Uygulama doğruydu; betik düzeltildi |

Uygulama kodunda test sırasında **gerçek bir hata bulunmadı.**
