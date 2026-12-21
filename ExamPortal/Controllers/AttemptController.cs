using ExamPortal.Hubs;
using ExamPortal.Models;
using ExamPortal.Repositories;
using ExamPortal.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace ExamPortal.Controllers
{
    // Öğrenci arayüzü: sınava gir, sonucu gör
    [Authorize(Roles = "Student")]
    public class AttemptController : Controller
    {
        private readonly ExamRepository _examRepository;
        private readonly AttemptRepository _attemptRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IHubContext<ResultHub> _hubContext;

        public AttemptController(ExamRepository examRepository, AttemptRepository attemptRepository,
            UserManager<ApplicationUser> userManager, IHubContext<ResultHub> hubContext)
        {
            _examRepository = examRepository;
            _attemptRepository = attemptRepository;
            _userManager = userManager;
            _hubContext = hubContext;
        }

        // Öğrencinin kendi sonuçları
        public IActionResult Index()
        {
            var attempts = _attemptRepository.GetListByUserId(_userManager.GetUserId(User));
            return View(attempts);
        }

        // Sınav çözme sayfası
        public IActionResult Take(int id)
        {
            var exam = _examRepository.GetById(id);
            if (exam == null || !exam.IsActive)
            {
                return NotFound();
            }
            // Aynı sınava ikinci kez girilemez
            if (_attemptRepository.HasAttempt(_userManager.GetUserId(User), id))
            {
                TempData["Message"] = "Bu sınava daha önce girdiniz.";
                return RedirectToAction("Index");
            }
            return View(new TakeExamViewModel { Exam = exam, StartedAt = DateTime.Now });
        }

        [HttpPost]
        public async Task<IActionResult> Submit(int examId, DateTime startedAt)
        {
            var exam = _examRepository.GetById(examId);
            var userId = _userManager.GetUserId(User);
            if (exam == null || !exam.IsActive || _attemptRepository.HasAttempt(userId, examId))
            {
                return RedirectToAction("Index");
            }

            // Süre + 1 dakika tolerans geçtiyse sınav kabul edilmez
            if (DateTime.Now > startedAt.AddMinutes(exam.DurationMinutes + 1))
            {
                TempData["Message"] = "Süre dolduğu için sınav kabul edilmedi.";
                return RedirectToAction("Index", "Home");
            }

            // Form alanları "answers[5]=B" şeklinde gelir: soru id 5, seçilen şık B
            var answers = new Dictionary<int, string>();
            foreach (var question in exam.Questions)
            {
                string option = Request.Form["answers[" + question.Id + "]"];
                if (option == "A" || option == "B" || option == "C" || option == "D")
                {
                    answers[question.Id] = option;
                }
            }

            var attempt = _attemptRepository.Submit(userId, exam, startedAt, answers);

            // SignalR: yönetici paneline canlı bildirim gönder
            var user = await _userManager.GetUserAsync(User);
            await _hubContext.Clients.All.SendAsync("AttemptSubmitted", user.FullName, exam.Title, attempt.Score, attempt.TotalPoints);

            return RedirectToAction("Result", new { id = attempt.Id });
        }

        // Sonuç: soru başına doğru/yanlış ve puan
        public IActionResult Result(int id)
        {
            var attempt = _attemptRepository.GetDetailById(id);
            if (attempt == null || attempt.UserId != _userManager.GetUserId(User))
            {
                return NotFound();
            }
            return View(attempt);
        }
    }
}
