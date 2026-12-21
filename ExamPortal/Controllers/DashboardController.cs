using ExamPortal.Data;
using ExamPortal.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ExamPortal.Models;

namespace ExamPortal.Controllers
{
    [Authorize(Roles = "Admin,Teacher")]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public DashboardController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Admin sees the whole system, a teacher sees only their own courses
        public IActionResult Index()
        {
            string teacherId = User.IsInRole("Teacher") ? _userManager.GetUserId(User) : null;

            var courses = _context.Courses.Where(c => !c.IsArchived && (teacherId == null || c.TeacherId == teacherId));
            var exams = _context.Exams.Where(e => teacherId == null || e.Course.TeacherId == teacherId);
            var attempts = _context.Attempts.Where(a => a.SubmittedAt != null && (teacherId == null || a.Exam.Course.TeacherId == teacherId));

            var model = new DashboardViewModel
            {
                ActiveUserCount = _context.Users.Count(u => u.IsActive),
                CourseCount = courses.Count(),
                ExamCount = exams.Count(),
                ActiveExamCount = exams.Count(e => e.IsActive),
                CompletedAttemptCount = attempts.Count()
            };

            var scored = attempts.Where(a => a.TotalPoints > 0).ToList();
            model.AverageScorePercent = scored.Count == 0 ? 0 : Math.Round(scored.Average(a => a.Score * 100.0 / a.TotalPoints), 1);

            return View(model);
        }
    }
}
