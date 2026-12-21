using ExamPortal.Models;
using ExamPortal.Repositories;
using ExamPortal.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ExamPortal.Controllers
{
    // Teacher: results of their own exams. Admin can see all.
    [Authorize(Roles = "Admin,Teacher")]
    public class ResultController : Controller
    {
        private readonly ExamRepository _examRepository;
        private readonly AttemptRepository _attemptRepository;
        private readonly CourseRepository _courseRepository;
        private readonly UserManager<ApplicationUser> _userManager;

        public ResultController(ExamRepository examRepository, AttemptRepository attemptRepository,
            CourseRepository courseRepository, UserManager<ApplicationUser> userManager)
        {
            _examRepository = examRepository;
            _attemptRepository = attemptRepository;
            _courseRepository = courseRepository;
            _userManager = userManager;
        }

        // Submitted, in-progress and absent students plus basic statistics
        public IActionResult Index(int examId)
        {
            var exam = _examRepository.GetById(examId);
            if (exam == null || !CanSee(exam))
            {
                return NotFound();
            }

            var attempts = _attemptRepository.GetListByExamId(examId);
            var submitted = attempts.Where(a => a.SubmittedAt != null).ToList();
            var assignedIds = _examRepository.GetAssignedStudentIds(examId);
            var notParticipated = _courseRepository.GetStudents(exam.CourseId)
                .Where(s => assignedIds.Contains(s.Id) && !attempts.Any(a => a.UserId == s.Id)).ToList();

            var model = new ExamResultsViewModel
            {
                Exam = exam,
                Submitted = submitted,
                InProgress = attempts.Where(a => a.SubmittedAt == null).ToList(),
                NotParticipated = notParticipated
            };
            if (submitted.Count > 0)
            {
                model.Average = Math.Round(submitted.Average(a => a.Score), 1);
                model.Min = submitted.Min(a => a.Score);
                model.Max = submitted.Max(a => a.Score);
                model.PassRate = Math.Round(submitted.Count(a => a.Passed) * 100.0 / submitted.Count, 1);
            }
            return View(model);
        }

        // Which student gave which answer to which question and earned how many points
        public IActionResult Detail(int id)
        {
            var attempt = _attemptRepository.GetDetailById(id);
            if (attempt == null || attempt.SubmittedAt == null || !CanSee(attempt.Exam))
            {
                return NotFound();
            }
            return View(attempt);
        }

        private bool CanSee(Exam exam)
        {
            return User.IsInRole("Admin") || exam.Course.TeacherId == _userManager.GetUserId(User);
        }
    }
}
