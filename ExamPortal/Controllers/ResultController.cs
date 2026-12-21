using ExamPortal.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExamPortal.Controllers
{
    // Yönetici: tüm öğrencilerin sonuçları
    [Authorize(Roles = "Admin")]
    public class ResultController : Controller
    {
        private readonly AttemptRepository _attemptRepository;

        public ResultController(AttemptRepository attemptRepository)
        {
            _attemptRepository = attemptRepository;
        }

        public IActionResult Index()
        {
            return View(_attemptRepository.GetList());
        }

        // Hangi öğrenci hangi soruya ne cevap verdi, kaç puan aldı
        public IActionResult Detail(int id)
        {
            var attempt = _attemptRepository.GetDetailById(id);
            if (attempt == null)
            {
                return NotFound();
            }
            return View(attempt);
        }
    }
}
