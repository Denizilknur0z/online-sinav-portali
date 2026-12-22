# TEST_REPORT

**Ortam:** macOS, .NET SDK 7.0.410, SQL Server 2022 (Docker), `http://localhost:5109`
**Yöntem:** Her turda temiz veritabanı (seed ile) açıldı. HTTP davranışı `curl` ile, arayüz Orca gömülü tarayıcısı ile denendi. Süre aşımı için kontrol amaçlı veritabanındaki `DeadlineAt` değeri geçmişe çekildi.

**Aşama 2 (sayfalama + şık karıştırma):** eski 96 kontrol yeniden çalıştırıldı (96/96 geçti), ayrıca 30 yeni kontrolün 29'u ilk çalıştırmada geçti; 1'i hatalı beklentiydi (admin listede olmadığı için 14 yerine 13 kullanıcı), gerçek sayı veritabanından doğrulandı.

**Sonuç (Aşama 1):** 96 kontrolün 95'i betikte geçti; 1'i (pasif kullanıcının oturumunun düşmesi) aralıklı görünüyordu, ayrıca elle denenip doğrulandı (aşağıdaki notlara bakın).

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

## Aşama 2 doğrulamaları
| Alan | Doğrulananlar |
|---|---|
| Sayfalama (sınav, kullanıcı, ders) | 17 sınav: 1. sayfa 10, 2. sayfa 7; `page=99` son sayfaya, `page=0` ve `-5` ilk sayfaya düzeltilir, `page=abc` hata vermez; toplam kayıt sayısı gösterilir; arama sayfalamayla birlikte çalışır (Paging araması 12 kayıt, 2 sayfa); tek sayfalık listede çubuk görünmez; sınav formundaki ders seçimi sayfalanmaz |
| Kullanıcı listesi AJAX | Sayfa 2 yalnızca tablo parçası döner; rol filtresi pager bağlantılarında korunur; tarayıcıda "2"ye tıklayınca sayfa yenilenmeden 3 satır geldi; arama ("extra") 8 satır |
| Ders listesi | 14 ders: 10 + 4 |
| Şık karıştırma | Sınav ekranında her soruda A–D birer kez; aynı öğrenci için sıra yenilemede aynı; iki öğrenci farklı sıra görür; etiketler pozisyona göre A) B) C) D); sayfada doğru cevap yok; asıl harfe göre puanlama (tüm doğrular işaretlenince 100/100); sonuç ekranı harf yerine şık metni gösterir; form kutusu kaydedilir ve düzenlemede işaretli gelir; tarayıcıda "C) new" seçilince "Kaydedildi", yenilenince aynı şık işaretli kaldı (saklanan değer B) |
| Migration | Mevcut verili veritabanına `AddShuffleOptions` uygulandı; veri korundu, yeni sütun eklendi |

## Aşama 3 doğrulamaları (şifre değiştirme, sınav kopyalama, soru karıştırma)
32 yeni kontrolün 32'si geçti; ayrıca eski 96 kontrol yeniden 96/96 geçti.
| Alan | Doğrulananlar |
|---|---|
| Şifre değiştirme | Giriş yapmamış açamaz; yanlış mevcut şifre, uyuşmayan tekrar, kısa şifre reddedilir; geçerli değişiklikten sonra oturum açık kalır, eski şifre girmez, yeni şifre girer; veritabanında düz metin yok; tarayıcıda uyuşmazlık mesajı Türkçe |
| Sınav kopyalama | Kopya +1 sınav, +5 soru (ayrı satırlar); taslak, sonuçlar gizli, atama ve deneme yok; başlık "(copy)"; orijinal dokunulmadı; kopyada soru eklenebilir; CSRF olmadan 400; admin ve öğrenci kopyalayamaz; başka öğretmenin sınavı 404; tarayıcıda düzenleme sayfasına yönlendi ve onay mesajı çıktı |
| Soru karıştırma | Aynı öğrenci için sıra yenilemede aynı; iki öğrenci farklı sıra; aynı 5 soru; ekranda numaralar 1..5; form kutusu düzenlemede işaretli; seed'deki OOP sınavında şık ve soru karıştırma açık |
| Migration | `AddShuffleQuestions` tek sütun ekler |

## Okul öncesi son kontrol
- GitHub'daki depo temiz klonlandı: `dotnet build` 0 hata, 0 uyarı; net7.0, .NET 8+ API yok; kodda Türkçe karakter yok (yalnızca view'lar, `.resx`, README ve rapor).
- README adımları izlendi (örnek ayar dosyasından `appsettings.Development.json`): boş veritabanında 3 migration uygulandı, uygulama açıldı.
- Klon üzerinde 158 kontrolün 158'i geçti (96 + 30 + 32).
- Seed: yeniden başlatınca kayıtlar çoğalmadı (7 kullanıcı, 2 ders, 6 sınav, 30 soru, 8 deneme, 30 cevap); tüm şifreler hash'li; şifre ayarları eksikken uygulama açılıyor, uyarı yazıyor, kullanıcı oluşturmuyor.
- Git geçmişi (5 commit) tüm şifreler (yönetici, öğretmen, öğrenci, SQL ve eski şifreler) için tarandı: temiz. Repoda Claude/Serena dosyası, çalışma notu, zip, bin/obj yok.
- Bulunan ve düzeltilen hatalar: sınav düzenleme formunda tür adı İngilizce (Midterm) görünüyordu ve tarih alanı saniye/milisaniye gösteriyordu; ikisi düzeltildi, tarayıcıda doğrulandı ve form kaydı denendi.
- Test betiği aynı saniye içi oturum kontrolü yüzünden bir kez aralıklı başarısız oldu (bkz. Notlar); betiğe bekleme eklenince 96/96.

## Seed verisi Türkçeye çevrildi
Ders, sınav, soru ve kullanıcı adları kullanıcının gördüğü veri olduğu için Türkçe (İnternet Programcılığı I, Veritabanı ve Ağlar, Ayşe Yılmaz...). Kullanıcı adları `ayse`, `mehmet`, `zeynep`, `can`. Değişiklikten sonra 158 kontrolün 158'i yeniden geçti.

## Arayüz yenileme (Sharp & Intuitive tasarım)
Backend değişmedi (yalnızca öğrenci listesine `filter` parametresi eklendi). 158 kontrolün 158'i geçti; eski işaretlemeye bağlı 3 test metni (şık harfi, soru numarası, "Toplam puan") yeni işaretlemeye göre güncellendi.
| Alan | Doğrulananlar (tarayıcıda) |
|---|---|
| Üst çubuk | Her rol kendi sekmelerini görüyor; aktif sekme altı çizili |
| Öğrenci listesi | Durum noktaları, filtre sekmeleri ve sayaçlar, Katıl / Sonucu gör; atanmış sınav yokken "Sana atanmış sınav yok." |
| Sınav kâğıdı | Süre sayacı geri sayıyor, cevap AJAX ile kaydediliyor ("Kaydedildi"), gezgin ve ilerleme çizgisi güncelleniyor |
| Öğretmen / yönetici | Sınav, sonuç, atama, ders ve kullanıcı ekranları aynı stilde; kartlar özet satırına çevrildi |
| Duyarlılık | 1280 ve 390 px'te sayfa yatay kaymıyor; telefonda sınav gezgini kâğıdın üstüne geçiyor |
| Test edilmeyen | Gerçek telefon/tablet, Chrome-Edge-Safari, Windows, Visual Studio 2022. Yazı tipleri internet gerektirir |

## Notlar
- "Pasif kullanıcının oturumu düşer" kontrolü, girişten 1 saniye geçmeden yapılırsa aralıklı başarısız oluyordu: Identity oturum damgası doğrulaması saniye hassasiyetindedir. 2 saniye beklenince her denemede geçti; gerçek kullanımda sorun yok.
- Test betiği geliştirme sırasında 3 kez kendi hatalarımdan başarısız oldu (token değişkeni ezilmesi, sqlcmd `-I` bayrağı). Uygulama hatası olarak 2 gerçek hata bulundu ve düzeltildi: öğrenci sınav listesi sorgusu 500 veriyordu (`Include` / `Select` sırası); ekran metinleri kaynak dosyasından okunamıyordu (`ResourcesPath`).

## Test edilmeyenler
- Windows, Visual Studio 2022, LocalDB (Mac'te yapılamadı; okulda denenmeli).
- Telefon/tablet görünümü yalnızca Orca gömülü tarayıcısının cihaz emülasyonuyla denendi (390 ve 820 px); gerçek cihazda bakılmadı.
- Tarayıcı olarak yalnızca Orca'nın gömülü tarayıcısı kullanıldı.
- Yönetici (Admin) canlı bildirim almaz; bildirim yalnızca dersin öğretmenine gider. Başka bir öğretmenin paneline gitmediği ayrıca denenmedi.
- "Şifremi unuttum" (e-postayla sıfırlama) yok; yalnızca oturum açıkken şifre değiştirilebilir.
- Sınav kopyalama sonrası tarihler kopyalanır; öğretmen kontrol etmeli (uyarı mesajı var).
- Sonuç sayfasındaki öğrenci listeleri (katılan/devam eden/katılmayan) sayfalanmadı.
- Ders ve sınav listelerinin sayfalama çubuğu tarayıcıda yalnızca kullanıcı listesinde görüldü; diğerleri HTTP ile denendi.
- Form ekranlarının (Ekle/Düzenle) görünüşü incelenmedi, yalnızca HTTP düzeyinde denendi.

## Örnek katılımlar kaldırıldı
Başlangıç verisi artık örnek sınav katılımı eklemiyor (sınavlar ve sorular duruyor). Şifreler Git dışındaki yerel `.env` dosyasından okunur; depoda şifre yok.
