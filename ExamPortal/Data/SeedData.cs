using ExamPortal.Models;
using ExamPortal.Repositories;
using Microsoft.AspNetCore.Identity;

namespace ExamPortal.Data
{
    // Seed data: if the database is empty, adds roles, users, courses, exams and sample results.
    // Each step first checks whether the data already exists, so it never adds duplicates.
    public static class SeedData
    {
        public static void Run(ApplicationDbContext db, UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager, string adminPassword, string teacherPassword, string studentPassword)
        {
            AddRoles(roleManager);

            // Passwords are not written in code; they come from appsettings.Development.json
            if (string.IsNullOrEmpty(adminPassword) || string.IsNullOrEmpty(teacherPassword) || string.IsNullOrEmpty(studentPassword))
            {
                Console.WriteLine("WARNING: AdminPassword, TeacherPassword or StudentPassword setting is missing, sample data was not created. See README.md.");
                return;
            }

            AddUsers(userManager, adminPassword, teacherPassword, studentPassword);
            AddCoursesAndExams(db, userManager);
            AddAttempts(db, userManager);
        }

        private static void AddRoles(RoleManager<IdentityRole> roleManager)
        {
            foreach (var role in new[] { "Admin", "Teacher", "Student" })
            {
                if (!roleManager.RoleExistsAsync(role).Result)
                {
                    roleManager.CreateAsync(new IdentityRole(role)).Wait();
                }
            }
        }

        private static void AddUsers(UserManager<ApplicationUser> userManager, string adminPassword, string teacherPassword, string studentPassword)
        {
            CreateUser(userManager, "admin", "Sistem Yöneticisi", null, adminPassword, "Admin");
            CreateUser(userManager, "teacher", "Dr. Ali Hoca", null, teacherPassword, "Teacher");
            CreateUser(userManager, "ayse", "Ayşe Yılmaz", "20251129001", studentPassword, "Student");
            CreateUser(userManager, "mehmet", "Mehmet Kaya", "20251129002", studentPassword, "Student");
            CreateUser(userManager, "zeynep", "Zeynep Demir", "20251129003", studentPassword, "Student");
            // Not enrolled in any course: used to test the unassigned student behavior
            CreateUser(userManager, "can", "Can Öztürk", "20251129004", studentPassword, "Student");
        }

        private static void CreateUser(UserManager<ApplicationUser> userManager, string userName, string fullName,
            string studentNumber, string password, string role)
        {
            if (userManager.FindByNameAsync(userName).Result != null)
            {
                return;
            }
            // CreateAsync hashes the password automatically (PBKDF2)
            var user = new ApplicationUser { UserName = userName, FullName = fullName, StudentNumber = studentNumber, IsActive = true };
            if (userManager.CreateAsync(user, password).Result.Succeeded)
            {
                userManager.AddToRoleAsync(user, role).Wait();
            }
        }

        private static void AddCoursesAndExams(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
        {
            if (db.Courses.Any())
            {
                return;
            }

            var teacher = userManager.FindByNameAsync("teacher").Result;
            var students = new[] { "ayse", "mehmet", "zeynep" }.Select(n => userManager.FindByNameAsync(n).Result).ToList();

            var web = new Course { Code = "WEB101", Name = "İnternet Programcılığı I", TeacherId = teacher.Id, Enrollments = new List<CourseEnrollment>() };
            var sys = new Course { Code = "SYS201", Name = "Veritabanı ve Ağlar", TeacherId = teacher.Id, Enrollments = new List<CourseEnrollment>() };
            foreach (var student in students)
            {
                web.Enrollments.Add(new CourseEnrollment { StudentId = student.Id });
                sys.Enrollments.Add(new CourseEnrollment { StudentId = student.Id });
            }
            db.Courses.AddRange(web, sys);
            db.SaveChanges();

            var exams = new List<Exam>
            {
                CreateExam(web, "İnternet Programcılığı I - Vize", "ASP.NET Core MVC temel bilgileri.", ExamType.Midterm, 20, true, true,
                    CreateQuestion("MVC kısaltmasındaki M harfi neyi temsil eder?", "Method", "Model", "Module", "Middleware", "B", 20),
                    CreateQuestion("HTML içine C# kodu yazmayı sağlayan söz dizimi hangisidir?", "Razor", "Swagger", "Bootstrap", "JSON", "A", 20),
                    CreateQuestion("Form verisini sunucuya göndermek için hangi HTTP metodu kullanılır?", "GET", "HEAD", "POST", "TRACE", "C", 20),
                    CreateQuestion("ASP.NET Core uygulamasında servisler ve ara katmanlar hangi dosyada ayarlanır?", "Program.cs", "Site.css", "_Layout.cshtml", "launchSettings.json", "A", 20),
                    CreateQuestion("Bootstrap nedir?", "Veritabanı sunucusu", "Programlama dili", "İşletim sistemi", "CSS çerçevesi", "D", 20)),
                CreateExam(web, "Nesne Yönelimli Programlama (C#) - Vize", "Sınıf, nesne, kalıtım ve arayüzler.", ExamType.Midterm, 45, true, false,
                    CreateQuestion("C#'ta bir sınıftan nesne oluşturmak için hangi anahtar kelime kullanılır?", "create", "new", "make", "object", "B", 20),
                    CreateQuestion("Nesne oluşturulurken çalışan, adı sınıfla aynı olan metoda ne denir?", "Destructor", "Interface", "Constructor", "Property", "C", 20),
                    CreateQuestion("Sadece metot imzalarını içeren ve sınıflara sözleşme koyan yapı hangisidir?", "Interface", "Enum", "Struct", "Namespace", "A", 20),
                    CreateQuestion("C#'ta bir sınıfın başka bir sınıftan miras alması hangi işaretle yapılır?", "=>", "::", "//", ":", "D", 20),
                    CreateQuestion("Bir üyeye sadece kendi sınıfı içinden erişilmesini sağlayan erişim belirleyici hangisidir?", "public", "private", "static", "void", "B", 20)),
                CreateExam(web, "Algoritma ve Programlamaya Giriş - Quiz", "Değişkenler, döngüler ve koşullar.", ExamType.Quiz, 15, true, false,
                    CreateQuestion("10 % 3 işleminin sonucu kaçtır?", "0", "1", "3", "3,33", "B", 20),
                    CreateQuestion("Bir işlemi tekrar tekrar yapmak için hangi yapı kullanılır?", "if", "switch", "for", "return", "C", 20),
                    CreateQuestion("Programda veri tutan, adı olan bellek alanına ne denir?", "Operatör", "Yorum satırı", "Döngü", "Değişken", "D", 20),
                    CreateQuestion("C#'ta int veri tipi neyi tutar?", "Ondalıklı sayı", "Metin", "Tam sayı", "Mantıksal değer", "C", 20),
                    CreateQuestion("Bir koşula göre farklı kod çalıştırmak için hangi yapı kullanılır?", "if - else", "foreach", "while", "break", "A", 20)),
                CreateExam(sys, "Veritabanı Yönetim Sistemleri - Quiz", "SQL ve ilişkisel veritabanı temelleri.", ExamType.Quiz, 30, false, false,
                    CreateQuestion("Bir tabloda her satırı tekil olarak tanımlayan alana ne denir?", "Primary Key", "Foreign Key", "Index", "View", "A", 10),
                    CreateQuestion("Tabloya yeni kayıt eklemek için hangi SQL komutu kullanılır?", "SELECT", "INSERT INTO", "DELETE", "DROP", "B", 10),
                    CreateQuestion("İki tabloyu birbirine bağlayan sütuna ne denir?", "Trigger", "Index", "Foreign Key", "Schema", "C", 20),
                    CreateQuestion("Bir tablodaki tüm kayıtları getirmek için hangi sorgu kullanılır?", "GET * FROM Ogrenciler", "SHOW Ogrenciler", "FIND * IN Ogrenciler", "SELECT * FROM Ogrenciler", "D", 30),
                    CreateQuestion("Aşağıdakilerden hangisi bir ilişkisel veritabanı sunucusudur?", "Microsoft SQL Server", "Photoshop", "Google Chrome", "Visual Studio Code", "A", 30)),
                CreateExam(sys, "Bilgisayar Ağları - Final", "Temel ağ kavramları ve protokoller.", ExamType.Final, 60, false, false,
                    CreateQuestion("HTTP protokolünün varsayılan port numarası kaçtır?", "21", "25", "80", "3306", "C", 20),
                    CreateQuestion("Alan adlarını IP adreslerine çeviren sisteme ne denir?", "DNS", "DHCP", "FTP", "SMTP", "A", 20),
                    CreateQuestion("Web trafiğini şifreleyerek ileten güvenli protokol hangisidir?", "FTP", "HTTPS", "Telnet", "POP3", "B", 20),
                    CreateQuestion("Router (yönlendirici) ne işe yarar?", "Dosyaları yedekler", "Web sayfası tasarlar", "Virüs temizler", "Farklı ağlar arasında paketleri yönlendirir", "D", 20),
                    CreateQuestion("IPv4 adresi kaç bitten oluşur?", "32", "16", "64", "128", "A", 20))
            };
            // The second exam shows the options of each question in a different order per student
            exams[1].ShuffleOptions = true;
            exams[1].ShuffleQuestions = true;
            db.Exams.AddRange(exams);
            db.SaveChanges();

            // Every exam is assigned to the enrolled students of its course
            foreach (var exam in exams)
            {
                foreach (var student in students)
                {
                    db.ExamAssignments.Add(new ExamAssignment { ExamId = exam.Id, StudentId = student.Id });
                }
            }
            db.SaveChanges();
        }

        // Sample results: 3 students took the first and the third exam (Ayse 5, Mehmet 4, Zeynep 2 correct)
        private static void AddAttempts(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
        {
            if (db.Attempts.Any())
            {
                return;
            }

            var attempts = new AttemptRepository(db);
            var exams = new ExamRepository(db);
            var examIds = db.Exams.Where(e => e.Title.StartsWith("İnternet") || e.Title.StartsWith("Algoritma")).Select(e => e.Id).ToList();
            var correctCounts = new Dictionary<string, int> { { "ayse", 5 }, { "mehmet", 4 }, { "zeynep", 2 } };

            foreach (var item in correctCounts)
            {
                var user = userManager.FindByNameAsync(item.Key).Result;
                foreach (var examId in examIds)
                {
                    var exam = exams.GetById(examId);
                    var attempt = attempts.Start(exam, user.Id);
                    attempt = attempts.GetById(attempt.Id);

                    int i = 0;
                    foreach (var question in exam.Questions.OrderBy(q => q.Id))
                    {
                        string option = i < item.Value ? question.CorrectOption : (question.CorrectOption == "A" ? "B" : "A");
                        attempts.SaveAnswer(attempt, question.Id, option);
                        attempt = attempts.GetById(attempt.Id);
                        i++;
                    }
                    attempts.Finish(attempt, exam);
                }
            }
        }

        private static Exam CreateExam(Course course, string title, string description, ExamType type, int duration,
            bool isActive, bool resultsPublished, params Question[] questions)
        {
            return new Exam
            {
                CourseId = course.Id,
                Title = title,
                Description = description,
                ExamType = type,
                StartAt = DateTime.UtcNow.AddDays(-1),
                EndAt = DateTime.UtcNow.AddDays(60),
                DurationMinutes = duration,
                PassScore = 50,
                IsActive = isActive,
                ResultsPublished = resultsPublished,
                ShowCorrectAnswers = resultsPublished,
                CreatedAt = DateTime.UtcNow,
                Questions = questions.ToList()
            };
        }

        private static Question CreateQuestion(string text, string a, string b, string c, string d, string correct, int points)
        {
            return new Question { Text = text, OptionA = a, OptionB = b, OptionC = c, OptionD = d, CorrectOption = correct, Points = points };
        }
    }
}
