# TEST_REPORT

**Ortam:** macOS, .NET SDK 7.0.410, SQL Server 2022 (Docker), `http://localhost:5109`
**Yöntem:** Her turda temiz veritabanı (seed ile) açıldı. HTTP davranışı `curl` ile, arayüz Orca gömülü tarayıcısı ile denendi. Süre aşımı için kontrol amaçlı veritabanındaki `DeadlineAt` değeri geçmişe çekildi.

**Sonuç:** 96 kontrolün 95'i betikte geçti; 1'i (pasif kullanıcının oturumunun düşmesi) aralıklı görünüyordu, ayrıca elle denenip doğrulandı (aşağıdaki notlara bakın).

| Alan | Doğrulananlar |
|---|---|
| Giriş / roller | Admin, teacher, student girişi; yanlış şifre reddi; her rol için erişebildiği/erişemediği sayfalar; anonim yönlendirme |
| Öğretmen sahipliği | İkinci öğretmen arayüzden oluşturuldu; başkasının sınav/soru/sonuç/atama/ders öğrencileri sayfaları 404; başkasının dersine sınav eklenemez; admin tüm sonuçları görür |
| Atama | Atanmamış öğrenci sınavı göremez ve başlatamaz (404); yayında olmayan sınav başlatılamaz; yalnızca dersin öğrencileri atanabilir |
| Zaman kuralları | Kapanmış sınav başlatılamaz (deneme satırı oluşmaz); süresi geçen denemede otomatik kayıt 409; süre sonrası gelen cevaplar puanlanmaz |
| Sunucu denemesi | Başlatınca deneme satırı oluşur; kalan süre sunucudan gelir (≈ süre); ikinci "başlat" aynı denemeye döner |
| Otomatik kayıt (AJAX) | Cevap kaydı; geçersiz şık 400; başka sınavın sorusu 400; başkasının denemesine kayıt 404; sayfa yenilenince işaretli şık korunur |
| Çift gönderim | 3 paralel gönderim: tek deneme, tek cevap seti, doğru puan |
| Puanlama | 20/20 ve geçti; soru başına puan; boş cevap 0 |
| Sonuç yayımlama | Yayımlanmadan puan görünmez; öğretmen AJAX ile yayımlayınca görünür; doğru cevaplar izin yoksa gizli |
| Geçmişi koruma | Girişi olan sınavda soru ekleme/düzenleme/silme kapalı; sınav silinemez |
| Sınav CRUD | Ekleme (bitiş<başlangıç reddi), overposting (IsActive/ResultsPublished forma bağlanmaz), düzenleme, silme |
| Kullanıcı yönetimi | Öğretmen ekleme, AJAX arama (yalnızca tablo döner), AJAX aktif/pasif, pasif kullanıcının oturumu düşer ve giriş yapamaz |
| Kayıt | Student rolü verilir; kısa şifre ve aynı kullanıcı adı reddedilir |
| Seed | 6 kullanıcı, 2 ders, 5 sınav, 25 soru, 6 örnek sonuç; ikinci açılışta çoğalmaz |
| Tarayıcı | Öğretmen sınav listesi, öğrenci paneli, sınava başlama, şık seçince "Kaydedildi", sayaç geri sayımı, yenileme sonrası cevap ve süre korunması, SignalR: öğrenci bitirince dersin öğretmeninin panelinde bildirim göründü |

## Notlar
- "Pasif kullanıcının oturumu düşer" kontrolü, girişten 1 saniye geçmeden yapılırsa aralıklı başarısız oluyordu: Identity oturum damgası doğrulaması saniye hassasiyetindedir. 2 saniye beklenince her denemede geçti; gerçek kullanımda sorun yok.
- Test betiği geliştirme sırasında 3 kez kendi hatalarımdan başarısız oldu (token değişkeni ezilmesi, sqlcmd `-I` bayrağı). Uygulama hatası olarak 2 gerçek hata bulundu ve düzeltildi: öğrenci sınav listesi sorgusu 500 veriyordu (`Include` / `Select` sırası); ekran metinleri kaynak dosyasından okunamıyordu (`ResourcesPath`).

## Test edilmeyenler
- Windows, Visual Studio 2022, LocalDB (Mac'te yapılamadı; okulda denenmeli).
- Telefon/tablet görünümü gerçek cihazda denenmedi (yalnızca dar ekran CSS kuralı var).
- Tarayıcı olarak yalnızca Orca'nın gömülü tarayıcısı kullanıldı.
- Yönetici (Admin) canlı bildirim almaz; bildirim yalnızca dersin öğretmenine gider. Başka bir öğretmenin paneline gitmediği ayrıca denenmedi.
- Form ekranlarının (Ekle/Düzenle) görünüşü incelenmedi, yalnızca HTTP düzeyinde denendi.
