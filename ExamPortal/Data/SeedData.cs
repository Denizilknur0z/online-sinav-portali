using ExamPortal.Models;
using ExamPortal.Repositories;
using Microsoft.AspNetCore.Identity;

namespace ExamPortal.Data
{
    // Seed Data: veritabanı boşsa roller, kullanıcılar, sınavlar ve örnek sonuçları ekler.
    // Her adımdan önce "zaten var mı?" diye bakılır, bu yüzden tekrar eklemez.
    public static class SeedData
    {
        public static void Run(ApplicationDbContext db, UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager, string adminPassword, string studentPassword)
        {
            AddRoles(roleManager);
            AddUsers(userManager, adminPassword, studentPassword);
            AddExams(db);
            AddAttempts(db, userManager);
        }

        private static void AddRoles(RoleManager<IdentityRole> roleManager)
        {
            foreach (var role in new[] { "Admin", "Student" })
            {
                if (!roleManager.RoleExistsAsync(role).Result)
                {
                    roleManager.CreateAsync(new IdentityRole(role)).Wait();
                }
            }
        }

        private static void AddUsers(UserManager<ApplicationUser> userManager, string adminPassword, string studentPassword)
        {
            // Şifreler kodda yazmaz, appsettings.Development.json dosyasından gelir
            if (string.IsNullOrEmpty(adminPassword) || string.IsNullOrEmpty(studentPassword))
            {
                Console.WriteLine("UYARI: 'AdminPassword' / 'StudentPassword' ayarı yok, kullanıcılar oluşturulmadı. README.md dosyasına bakın.");
                return;
            }

            CreateUser(userManager, "admin", "Sistem Yöneticisi", "0000", adminPassword, "Admin");
            CreateUser(userManager, "ayse", "Ayşe Yılmaz", "20251129001", studentPassword, "Student");
            CreateUser(userManager, "mehmet", "Mehmet Kaya", "20251129002", studentPassword, "Student");
            CreateUser(userManager, "zeynep", "Zeynep Demir", "20251129003", studentPassword, "Student");
        }

        private static void CreateUser(UserManager<ApplicationUser> userManager, string userName, string fullName,
            string studentNumber, string password, string role)
        {
            if (userManager.FindByNameAsync(userName).Result != null)
            {
                return;
            }
            // CreateAsync şifreyi otomatik hash'ler (PBKDF2)
            var user = new ApplicationUser { UserName = userName, FullName = fullName, StudentNumber = studentNumber };
            if (userManager.CreateAsync(user, password).Result.Succeeded)
            {
                userManager.AddToRoleAsync(user, role).Wait();
                // Ad soyad claim olarak cookie'ye girer, menüde göstermek için
                userManager.AddClaimAsync(user, new System.Security.Claims.Claim("FullName", fullName)).Wait();
            }
        }

        private static void AddExams(ApplicationDbContext db)
        {
            if (db.Exams.Any())
            {
                return;
            }

            db.Exams.Add(CreateExam("İnternet Programcılığı I - Vize", "ASP.NET Core MVC temel bilgileri.", 20, true,
                CreateQuestion("MVC kısaltmasındaki M harfi neyi temsil eder?", "Method", "Model", "Module", "Middleware", "B", 20),
                CreateQuestion("HTML içine C# kodu yazmayı sağlayan söz dizimi hangisidir?", "Razor", "Swagger", "Bootstrap", "JSON", "A", 20),
                CreateQuestion("Form verisini sunucuya göndermek için hangi HTTP metodu kullanılır?", "GET", "HEAD", "POST", "TRACE", "C", 20),
                CreateQuestion("ASP.NET Core uygulamasında servisler ve ara katmanlar hangi dosyada ayarlanır?", "Program.cs", "Site.css", "_Layout.cshtml", "launchSettings.json", "A", 20),
                CreateQuestion("Bootstrap nedir?", "Veritabanı sunucusu", "Programlama dili", "İşletim sistemi", "CSS çerçevesi", "D", 20)));

            db.Exams.Add(CreateExam("Veritabanı Yönetim Sistemleri - Quiz", "SQL ve ilişkisel veritabanı temelleri.", 30, false,
                CreateQuestion("Bir tabloda her satırı tekil olarak tanımlayan alana ne denir?", "Primary Key", "Foreign Key", "Index", "View", "A", 10),
                CreateQuestion("Tabloya yeni kayıt eklemek için hangi SQL komutu kullanılır?", "SELECT", "INSERT INTO", "DELETE", "DROP", "B", 10),
                CreateQuestion("İki tabloyu birbirine bağlayan sütuna ne denir?", "Trigger", "Index", "Foreign Key", "Schema", "C", 20),
                CreateQuestion("Bir tablodaki tüm kayıtları getirmek için hangi sorgu kullanılır?", "GET * FROM Students", "SHOW Students", "FIND * IN Students", "SELECT * FROM Students", "D", 30),
                CreateQuestion("Aşağıdakilerden hangisi bir ilişkisel veritabanı sunucusudur?", "Microsoft SQL Server", "Photoshop", "Google Chrome", "Visual Studio Code", "A", 30)));

            db.Exams.Add(CreateExam("Nesne Yönelimli Programlama (C#) - Vize", "Sınıf, nesne, kalıtım ve arayüzler.", 45, true,
                CreateQuestion("C#'ta bir sınıftan nesne oluşturmak için hangi anahtar kelime kullanılır?", "create", "new", "make", "object", "B", 20),
                CreateQuestion("Nesne oluşturulurken çalışan, adı sınıfla aynı olan metoda ne denir?", "Destructor", "Interface", "Constructor", "Property", "C", 20),
                CreateQuestion("Sadece metot imzalarını içeren ve sınıflara sözleşme koyan yapı hangisidir?", "Interface", "Enum", "Struct", "Namespace", "A", 20),
                CreateQuestion("C#'ta bir sınıfın başka bir sınıftan miras alması hangi işaretle yapılır?", "=>", "::", "//", ":", "D", 20),
                CreateQuestion("Bir üyeye sadece kendi sınıfı içinden erişilmesini sağlayan erişim belirleyici hangisidir?", "public", "private", "static", "void", "B", 20)));

            db.Exams.Add(CreateExam("Bilgisayar Ağları - Final", "Temel ağ kavramları ve protokoller.", 60, false,
                CreateQuestion("HTTP protokolünün varsayılan port numarası kaçtır?", "21", "25", "80", "3306", "C", 20),
                CreateQuestion("Alan adlarını IP adreslerine çeviren sisteme ne denir?", "DNS", "DHCP", "FTP", "SMTP", "A", 20),
                CreateQuestion("Web trafiğini şifreleyerek ileten güvenli protokol hangisidir?", "FTP", "HTTPS", "Telnet", "POP3", "B", 20),
                CreateQuestion("Router (yönlendirici) ne işe yarar?", "Dosyaları yedekler", "Web sayfası tasarlar", "Virüs temizler", "Farklı ağlar arasında paketleri yönlendirir", "D", 20),
                CreateQuestion("IPv4 adresi kaç bitten oluşur?", "32", "16", "64", "128", "A", 20)));

            db.Exams.Add(CreateExam("Algoritma ve Programlamaya Giriş - Quiz", "Değişkenler, döngüler ve koşullar.", 15, true,
                CreateQuestion("10 % 3 işleminin sonucu kaçtır?", "0", "1", "3", "3,33", "B", 20),
                CreateQuestion("Bir işlemi tekrar tekrar yapmak için hangi yapı kullanılır?", "if", "switch", "for", "return", "C", 20),
                CreateQuestion("Programda veri tutan, adı olan bellek alanına ne denir?", "Operatör", "Yorum satırı", "Döngü", "Değişken", "D", 20),
                CreateQuestion("C#'ta int veri tipi neyi tutar?", "Ondalıklı sayı", "Metin", "Tam sayı", "Mantıksal değer", "C", 20),
                CreateQuestion("Bir koşula göre farklı kod çalıştırmak için hangi yapı kullanılır?", "if - else", "foreach", "while", "break", "A", 20)));

            db.SaveChanges();
        }

        // Örnek sonuçlar: raporlar boş görünmesin diye 3 öğrenci iki aktif sınava girmiş sayılır
        private static void AddAttempts(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
        {
            if (db.Attempts.Any())
            {
                return;
            }

            var repository = new AttemptRepository(db);
            var exams = db.Exams.Where(e => e.IsActive).OrderBy(e => e.Id).Take(2).ToList();
            var students = new[] { "ayse", "mehmet", "zeynep" };

            for (int s = 0; s < students.Length; s++)
            {
                var user = userManager.FindByNameAsync(students[s]).Result;
                if (user == null)
                {
                    continue;
                }
                foreach (var exam in exams)
                {
                    var examWithQuestions = new ExamRepository(db).GetById(exam.Id);

                    // Her öğrenci farklı sayıda doğru yapar: s=0 -> 5, s=1 -> 4, s=2 -> 2 doğru
                    int correctCount = new[] { 5, 4, 2 }[s];
                    var selected = new Dictionary<int, string>();
                    int i = 0;
                    foreach (var question in examWithQuestions.Questions.OrderBy(q => q.Id))
                    {
                        selected[question.Id] = i < correctCount ? question.CorrectOption : (question.CorrectOption == "A" ? "B" : "A");
                        i++;
                    }
                    repository.Submit(user.Id, examWithQuestions, DateTime.Now.AddMinutes(-30 - s * 7), selected);
                }
            }
        }

        private static Exam CreateExam(string title, string description, int duration, bool isActive, params Question[] questions)
        {
            return new Exam
            {
                Title = title,
                Description = description,
                DurationMinutes = duration,
                IsActive = isActive,
                CreatedAt = DateTime.Now,
                Questions = questions.ToList()
            };
        }

        private static Question CreateQuestion(string text, string a, string b, string c, string d, string correct, int points)
        {
            return new Question
            {
                Text = text,
                OptionA = a,
                OptionB = b,
                OptionC = c,
                OptionD = d,
                CorrectOption = correct,
                Points = points
            };
        }
    }
}
