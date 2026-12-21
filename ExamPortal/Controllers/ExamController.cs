using ExamPortal.Models;
using ExamPortal.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExamPortal.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ExamController : Controller
    {
        private readonly ExamRepository _examRepository;

        public ExamController(ExamRepository examRepository)
        {
            _examRepository = examRepository;
        }

        public IActionResult Index()
        {
            var exams = _examRepository.GetList();
            return View(exams);
        }

        public IActionResult Add()
        {
            return View(new Exam { DurationMinutes = 30, IsActive = true });
        }

        [HttpPost]
        public IActionResult Add(Exam model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            _examRepository.Add(model);
            TempData["Message"] = "Sınav eklendi.";
            return RedirectToAction("Index");
        }

        public IActionResult Update(int id)
        {
            var exam = _examRepository.GetById(id);
            if (exam == null)
            {
                return NotFound();
            }
            return View(exam);
        }

        [HttpPost]
        public IActionResult Update(Exam model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            _examRepository.Update(model);
            TempData["Message"] = "Sınav güncellendi.";
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var exam = _examRepository.GetById(id);
            if (exam == null)
            {
                return NotFound();
            }
            return View(exam);
        }

        [HttpPost]
        public IActionResult Delete(Exam model)
        {
            _examRepository.Delete(model.Id);
            TempData["Message"] = "Sınav silindi.";
            return RedirectToAction("Index");
        }

        // AJAX: sayfa yenilenmeden aktif/pasif değiştirir
        [HttpPost]
        public IActionResult ToggleActive(int id)
        {
            var isActive = _examRepository.ToggleActive(id);
            if (isActive == null)
            {
                return NotFound();
            }
            return Json(new { isActive = isActive.Value });
        }
    }
}
