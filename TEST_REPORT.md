# TEST_REPORT

**Proje:** Online Sınav Portalı (ExamPortal) · **Ortam:** macOS, .NET SDK 7.0.410, SQL Server 2022 (Docker), `http://localhost:5109`
**Yöntem:** Temiz veritabanında uygulama açıldı; HTTP istekleri `curl` ile, arayüz Orca gömülü tarayıcısı ile denendi.

| # | Test | Sonuç | Kanıt |
|---|---|---|---|
| 1 | Migration + Seed (boş DB) | Başarılı | 5 sınav, 25 soru, 3 öğrenci, 6 sonuç oluştu |
| 2 | Anonim kullanıcı yönetici sayfasına gidince | Başarılı | 302 → /Account/Login |
| 3 | Admin girişi | Başarılı | 302 → /Dashboard |
| 4 | Öğrenci girişi | Başarılı | 302 → / |
| 5 | Yanlış şifre | Başarılı | 200, giriş sayfası tekrar |
| 6 | Öğrenci yönetici sayfasına girince | Başarılı | 302 → /Account/AccessDenied |
| 7 | Yönetici sayfaları (Dashboard, Exam, Result, Question, Result/Detail) | Başarılı | Hepsi 200 |
| 8 | Dashboard sayıları | Başarılı | 5 sınav, 3 aktif, 25 soru, 3 öğrenci, sınav girişi sayısı ve ortalama doğru |
| 9 | Öğrenci sınava girer, puanlanır | Başarılı | 2 doğru → 40/100; soru soru doğru/yanlış/boş görünür |
| 10 | Aynı sınava ikinci giriş | Başarılı | Engellendi, sonuçlara yönlendirdi |
| 11 | Hiç cevap işaretlemeden gönderme | Başarılı | 0 puan, hata yok (ilk denemede 500 verdi, düzeltildi) |
| 12 | Süresi geçmiş gönderim | Başarılı | Kabul edilmedi |
| 13 | Başkasının sonucunu açma | Başarılı | 404 |
| 14 | AJAX aktif/pasif (HTTP) | Başarılı | JSON döner; token'sız istek 400 |
| 15 | AJAX aktif/pasif (tarayıcıda tıklama) | Başarılı | Buton sayfa yenilenmeden değişti; yenileyince kalıcı |
| 16 | SignalR yetkisi | Başarılı | Ziyaretçi/öğrenci 302, yönetici 200 |
| 17 | SignalR canlı bildirim (tarayıcıda) | Başarılı | Panel açıkken öğrenci bitirdi, bildirim anında göründü |
| 18 | Öğrenci arayüzü ve geri sayım | Başarılı | Kartlar, "Sınava Gir/Sonucu gör" ve sayaç görüldü |
| 19 | Sınav ekleme / düzenleme / silme | Başarılı | POST → 302; geçersiz ekleme 200 (form tekrar); silinen sınav 404 |
| 20 | Soru ekleme / düzenleme / silme | Başarılı | POST → 302; geçersiz şık "Z" reddedildi; düzenleme listede göründü |
| 21 | Sonucu olan sınavı silme | Başarılı | Sınav, soruları ve öğrenci sonuçları birlikte silindi (sonuç sayısı düştü) |
| 22 | Öğrenci kaydı | Başarılı | Geçerli kayıt 302 + Student rolü; 6 karakterden kısa şifre ve kullanıcı adı çakışması reddedildi |
| 23 | Çıkış | Başarılı | 302 → /Account/Login, sonra /Dashboard tekrar 302 |

## Test edilmeyenler
- **Windows, Visual Studio 2022, LocalDB:** Mac'te yapılamadı, okulda denenmeli.
- Form ekranlarının (Ekle/Düzenle) görünüşü tarayıcıda incelenmedi; yalnızca HTTP düzeyinde denendi.
- Süre kontrolü formdaki başlangıç saatine dayanır, istemci değiştirebilir.
- Tarayıcıda yalnızca Orca gömülü tarayıcısı kullanıldı; Chrome/Edge denenmedi.
