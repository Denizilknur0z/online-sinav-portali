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
            CreateUser(userManager, "admin", "System Admin", null, adminPassword, "Admin");
            CreateUser(userManager, "teacher", "Dr. Alan Hall", null, teacherPassword, "Teacher");
            CreateUser(userManager, "alice", "Alice Johnson", "20251129001", studentPassword, "Student");
            CreateUser(userManager, "bob", "Bob Smith", "20251129002", studentPassword, "Student");
            CreateUser(userManager, "carol", "Carol White", "20251129003", studentPassword, "Student");
            // Not enrolled in any course: used to test the unassigned student behavior
            CreateUser(userManager, "dave", "Dave Brown", "20251129004", studentPassword, "Student");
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
            var students = new[] { "alice", "bob", "carol" }.Select(n => userManager.FindByNameAsync(n).Result).ToList();

            var web = new Course { Code = "WEB101", Name = "Web Programming I", TeacherId = teacher.Id, Enrollments = new List<CourseEnrollment>() };
            var sys = new Course { Code = "SYS201", Name = "Databases and Networks", TeacherId = teacher.Id, Enrollments = new List<CourseEnrollment>() };
            foreach (var student in students)
            {
                web.Enrollments.Add(new CourseEnrollment { StudentId = student.Id });
                sys.Enrollments.Add(new CourseEnrollment { StudentId = student.Id });
            }
            db.Courses.AddRange(web, sys);
            db.SaveChanges();

            var exams = new List<Exam>
            {
                CreateExam(web, "Web Programming I - Midterm", "ASP.NET Core MVC basics.", ExamType.Midterm, 20, true, true,
                    CreateQuestion("What does the M in MVC stand for?", "Method", "Model", "Module", "Middleware", "B", 20),
                    CreateQuestion("Which syntax lets you write C# inside HTML?", "Razor", "Swagger", "Bootstrap", "JSON", "A", 20),
                    CreateQuestion("Which HTTP method is used to send form data to the server?", "GET", "HEAD", "POST", "TRACE", "C", 20),
                    CreateQuestion("In which file are services and middleware configured in ASP.NET Core?", "Program.cs", "Site.css", "_Layout.cshtml", "launchSettings.json", "A", 20),
                    CreateQuestion("What is Bootstrap?", "A database server", "A programming language", "An operating system", "A CSS framework", "D", 20)),
                CreateExam(web, "Object-Oriented Programming (C#) - Midterm", "Classes, objects, inheritance and interfaces.", ExamType.Midterm, 45, true, false,
                    CreateQuestion("Which keyword creates an object from a class in C#?", "create", "new", "make", "object", "B", 20),
                    CreateQuestion("What is the method with the same name as the class, run when an object is created?", "Destructor", "Interface", "Constructor", "Property", "C", 20),
                    CreateQuestion("Which structure contains only method signatures and sets a contract for classes?", "Interface", "Enum", "Struct", "Namespace", "A", 20),
                    CreateQuestion("Which symbol makes a class inherit from another class in C#?", "=>", "::", "//", ":", "D", 20),
                    CreateQuestion("Which access modifier allows access only from inside the same class?", "public", "private", "static", "void", "B", 20)),
                CreateExam(web, "Programming Basics - Quiz", "Variables, loops and conditions.", ExamType.Quiz, 15, true, false,
                    CreateQuestion("What is the result of 10 % 3?", "0", "1", "3", "3.33", "B", 20),
                    CreateQuestion("Which structure repeats an operation?", "if", "switch", "for", "return", "C", 20),
                    CreateQuestion("What is a named memory location that holds data called?", "Operator", "Comment", "Loop", "Variable", "D", 20),
                    CreateQuestion("What does the int type hold in C#?", "Decimal number", "Text", "Whole number", "Boolean value", "C", 20),
                    CreateQuestion("Which structure runs different code depending on a condition?", "if - else", "foreach", "while", "break", "A", 20)),
                CreateExam(sys, "Database Systems - Quiz", "SQL and relational database basics.", ExamType.Quiz, 30, false, false,
                    CreateQuestion("What is the field that uniquely identifies each row in a table?", "Primary Key", "Foreign Key", "Index", "View", "A", 10),
                    CreateQuestion("Which SQL command adds a new record to a table?", "SELECT", "INSERT INTO", "DELETE", "DROP", "B", 10),
                    CreateQuestion("What is the column that links two tables called?", "Trigger", "Index", "Foreign Key", "Schema", "C", 20),
                    CreateQuestion("Which query returns all records of a table?", "GET * FROM Students", "SHOW Students", "FIND * IN Students", "SELECT * FROM Students", "D", 30),
                    CreateQuestion("Which of these is a relational database server?", "Microsoft SQL Server", "Photoshop", "Google Chrome", "Visual Studio Code", "A", 30)),
                CreateExam(sys, "Computer Networks - Final", "Basic networking concepts and protocols.", ExamType.Final, 60, false, false,
                    CreateQuestion("What is the default port of the HTTP protocol?", "21", "25", "80", "3306", "C", 20),
                    CreateQuestion("Which system translates domain names to IP addresses?", "DNS", "DHCP", "FTP", "SMTP", "A", 20),
                    CreateQuestion("Which protocol carries web traffic securely, encrypted?", "FTP", "HTTPS", "Telnet", "POP3", "B", 20),
                    CreateQuestion("What does a router do?", "Backs up files", "Designs web pages", "Removes viruses", "Forwards packets between different networks", "D", 20),
                    CreateQuestion("How many bits does an IPv4 address have?", "32", "16", "64", "128", "A", 20))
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

        // Sample results: 3 students took the first and the third exam (Alice 5, Bob 4, Carol 2 correct)
        private static void AddAttempts(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
        {
            if (db.Attempts.Any())
            {
                return;
            }

            var attempts = new AttemptRepository(db);
            var exams = new ExamRepository(db);
            var examIds = db.Exams.Where(e => e.Title.StartsWith("Web") || e.Title.StartsWith("Programming")).Select(e => e.Id).ToList();
            var correctCounts = new Dictionary<string, int> { { "alice", 5 }, { "bob", 4 }, { "carol", 2 } };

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
