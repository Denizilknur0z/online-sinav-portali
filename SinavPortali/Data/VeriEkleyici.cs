using SinavPortali.Models;

namespace SinavPortali.Data
{
    // Seed Data: veritabanı boşsa örnek yönetici, sınav ve soruları ekler.
    // Her adımdan önce "zaten var mı?" diye bakılır, bu yüzden uygulama her açıldığında tekrar eklemez.
    public static class VeriEkleyici
    {
        public static void Calistir(UygulamaDbContext db, string yoneticiSifresi)
        {
            YoneticiEkle(db, yoneticiSifresi);
            SinavlariEkle(db);
        }

        private static void YoneticiEkle(UygulamaDbContext db, string sifre)
        {
            // Hiç yönetici yoksa test yöneticisini ekle (şifre hash'lenerek kaydedilir)
            if (db.Yoneticiler.Any())
            {
                return;
            }

            // Şifre kodun içinde yazmaz, appsettings.Development.json dosyasından gelir
            if (string.IsNullOrEmpty(sifre))
            {
                Console.WriteLine("UYARI: 'YoneticiSifresi' ayarı yok, yönetici oluşturulmadı. README.md dosyasına bakın.");
                return;
            }

            db.Yoneticiler.Add(new Yonetici
            {
                KullaniciAdi = "admin",
                AdSoyad = "Sistem Yöneticisi",
                SifreHash = SifreYardimci.HashOlustur(sifre)
            });
            db.SaveChanges();
        }

        private static void SinavlariEkle(UygulamaDbContext db)
        {
            // Veritabanında zaten sınav varsa hiçbir şey yapma
            if (db.Sinavlar.Any())
            {
                return;
            }

            db.Sinavlar.Add(SinavOlustur("İnternet Programcılığı I - Vize", "ASP.NET Core MVC temel bilgileri.", 20, true,
                SoruOlustur("MVC kısaltmasındaki M harfi neyi temsil eder?", "Method", "Model", "Module", "Middleware", "B"),
                SoruOlustur("HTML içine C# kodu yazmayı sağlayan söz dizimi hangisidir?", "Razor", "Swagger", "Bootstrap", "JSON", "A"),
                SoruOlustur("Form verisini sunucuya göndermek için hangi HTTP metodu kullanılır?", "GET", "HEAD", "POST", "TRACE", "C"),
                SoruOlustur("ASP.NET Core uygulamasında servisler ve ara katmanlar hangi dosyada ayarlanır?", "Program.cs", "Site.css", "_Layout.cshtml", "launchSettings.json", "A"),
                SoruOlustur("Bootstrap nedir?", "Veritabanı sunucusu", "Programlama dili", "İşletim sistemi", "CSS çerçevesi", "D")));

            db.Sinavlar.Add(SinavOlustur("Veritabanı Yönetim Sistemleri - Quiz", "SQL ve ilişkisel veritabanı temelleri.", 30, false,
                SoruOlustur("Bir tabloda her satırı tekil olarak tanımlayan alana ne denir?", "Primary Key", "Foreign Key", "Index", "View", "A"),
                SoruOlustur("Tabloya yeni kayıt eklemek için hangi SQL komutu kullanılır?", "SELECT", "INSERT INTO", "DELETE", "DROP", "B"),
                SoruOlustur("İki tabloyu birbirine bağlayan sütuna ne denir?", "Trigger", "Index", "Foreign Key", "Schema", "C"),
                SoruOlustur("Bir tablodaki tüm kayıtları getirmek için hangi sorgu kullanılır?", "GET * FROM Ogrenciler", "SHOW Ogrenciler", "FIND * IN Ogrenciler", "SELECT * FROM Ogrenciler", "D"),
                SoruOlustur("Aşağıdakilerden hangisi bir ilişkisel veritabanı sunucusudur?", "Microsoft SQL Server", "Photoshop", "Google Chrome", "Visual Studio Code", "A")));

            db.Sinavlar.Add(SinavOlustur("Nesne Yönelimli Programlama (C#) - Vize", "Sınıf, nesne, kalıtım ve arayüzler.", 45, true,
                SoruOlustur("C#'ta bir sınıftan nesne oluşturmak için hangi anahtar kelime kullanılır?", "create", "new", "make", "object", "B"),
                SoruOlustur("Nesne oluşturulurken çalışan, adı sınıfla aynı olan metoda ne denir?", "Destructor", "Interface", "Constructor", "Property", "C"),
                SoruOlustur("Sadece metot imzalarını içeren ve sınıflara sözleşme koyan yapı hangisidir?", "Interface", "Enum", "Struct", "Namespace", "A"),
                SoruOlustur("C#'ta bir sınıfın başka bir sınıftan miras alması hangi işaretle yapılır?", "=>", "::", "//", ":", "D"),
                SoruOlustur("Bir üyeye sadece kendi sınıfı içinden erişilmesini sağlayan erişim belirleyici hangisidir?", "public", "private", "static", "void", "B")));

            db.Sinavlar.Add(SinavOlustur("Bilgisayar Ağları - Final", "Temel ağ kavramları ve protokoller.", 60, false,
                SoruOlustur("HTTP protokolünün varsayılan port numarası kaçtır?", "21", "25", "80", "3306", "C"),
                SoruOlustur("Alan adlarını IP adreslerine çeviren sisteme ne denir?", "DNS", "DHCP", "FTP", "SMTP", "A"),
                SoruOlustur("Web trafiğini şifreleyerek ileten güvenli protokol hangisidir?", "FTP", "HTTPS", "Telnet", "POP3", "B"),
                SoruOlustur("Router (yönlendirici) ne işe yarar?", "Dosyaları yedekler", "Web sayfası tasarlar", "Virüs temizler", "Farklı ağlar arasında paketleri yönlendirir", "D"),
                SoruOlustur("IPv4 adresi kaç bitten oluşur?", "32", "16", "64", "128", "A")));

            db.Sinavlar.Add(SinavOlustur("Algoritma ve Programlamaya Giriş - Quiz", "Değişkenler, döngüler ve koşullar.", 15, true,
                SoruOlustur("10 % 3 işleminin sonucu kaçtır?", "0", "1", "3", "3,33", "B"),
                SoruOlustur("Bir işlemi tekrar tekrar yapmak için hangi yapı kullanılır?", "if", "switch", "for", "return", "C"),
                SoruOlustur("Programda veri tutan, adı olan bellek alanına ne denir?", "Operatör", "Yorum satırı", "Döngü", "Değişken", "D"),
                SoruOlustur("C#'ta int veri tipi neyi tutar?", "Ondalıklı sayı", "Metin", "Tam sayı", "Mantıksal değer", "C"),
                SoruOlustur("Bir koşula göre farklı kod çalıştırmak için hangi yapı kullanılır?", "if - else", "foreach", "while", "break", "A")));

            db.SaveChanges();
        }

        // Sınavı ve sorularını tek seferde hazırlayan yardımcı metot
        private static Sinav SinavOlustur(string baslik, string aciklama, int sure, bool aktifMi, params Soru[] sorular)
        {
            return new Sinav
            {
                Baslik = baslik,
                Aciklama = aciklama,
                SureDakika = sure,
                AktifMi = aktifMi,
                OlusturmaTarihi = DateTime.Now,
                Sorular = sorular.ToList()
            };
        }

        private static Soru SoruOlustur(string metin, string a, string b, string c, string d, string dogru)
        {
            return new Soru
            {
                Metin = metin,
                SecenekA = a,
                SecenekB = b,
                SecenekC = c,
                SecenekD = d,
                DogruSecenek = dogru
            };
        }
    }
}
