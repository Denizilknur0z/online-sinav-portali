using ExamPortal.Models;
using ExamPortal.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ExamPortal.Controllers
{
    // Genel arayüz: aktif sınavları herkes görür
    public class HomeController : Controller
    {
        private readonly ExamRepository _examRepository;
        private readonly AttemptRepository _attemptRepository;
        private readonly UserManager<ApplicationUser> _userManager;

        public HomeController(ExamRepository examRepository, AttemptRepository attemptRepository,
            UserManager<ApplicationUser> userManager)
        {
            _examRepository = examRepository;
            _attemptRepository = attemptRepository;
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            // Yönetici ana sayfa yerine panele gider
            if (User.IsInRole("Admin"))
            {
                return RedirectToAction("Index", "Dashboard");
            }

            var exams = _examRepository.GetActiveList();

            // Giriş yapmış öğrenci için girdiği sınavların id'leri (butonu "Sonuç" yapmak için)
            var takenExamIds = new List<int>();
            if (User.Identity.IsAuthenticated)
            {
                var userId = _userManager.GetUserId(User);
                takenExamIds = _attemptRepository.GetListByUserId(userId).Select(a => a.ExamId).ToList();
            }
            ViewBag.TakenExamIds = takenExamIds;

            return View(exams);
        }
    }
}
