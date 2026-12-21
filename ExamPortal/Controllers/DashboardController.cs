using ExamPortal.Data;
using ExamPortal.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ExamPortal.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var model = new DashboardViewModel
            {
                ExamCount = _context.Exams.Count(),
                ActiveExamCount = _context.Exams.Count(e => e.IsActive),
                QuestionCount = _context.Questions.Count(),
                StudentCount = (from ur in _context.UserRoles
                                join r in _context.Roles on ur.RoleId equals r.Id
                                where r.Name == "Student"
                                select ur.UserId).Count(),
                AttemptCount = _context.Attempts.Count()
            };

            // Ortalama başarı yüzdesi (tüm girişlerin puan / toplam puan oranı)
            var attempts = _context.Attempts.Where(a => a.TotalPoints > 0).ToList();
            model.AverageScorePercent = attempts.Count == 0 ? 0 : Math.Round(attempts.Average(a => a.Score * 100.0 / a.TotalPoints), 1);

            return View(model);
        }
    }
}
