using ExamPortal.Models;
using ExamPortal.Repositories;
using ExamPortal.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExamPortal.Controllers
{
    [Authorize(Roles = "Admin")]
    public class QuestionController : Controller
    {
        private readonly QuestionRepository _questionRepository;
        private readonly ExamRepository _examRepository;

        public QuestionController(QuestionRepository questionRepository, ExamRepository examRepository)
        {
            _questionRepository = questionRepository;
            _examRepository = examRepository;
        }

        public IActionResult Index(int examId)
        {
            var exam = _examRepository.GetById(examId);
            if (exam == null)
            {
                return NotFound();
            }
            var model = new ExamQuestionsViewModel
            {
                Exam = exam,
                Questions = _questionRepository.GetListByExamId(examId)
            };
            return View(model);
        }

        public IActionResult Add(int examId)
        {
            var exam = _examRepository.GetById(examId);
            if (exam == null)
            {
                return NotFound();
            }
            ViewBag.ExamTitle = exam.Title;
            return View(new Question { ExamId = examId, CorrectOption = "A", Points = 10 });
        }

        [HttpPost]
        public IActionResult Add(Question model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.ExamTitle = _examRepository.GetById(model.ExamId)?.Title;
                return View(model);
            }
            _questionRepository.Add(model);
            TempData["Message"] = "Soru eklendi.";
            return RedirectToAction("Index", new { examId = model.ExamId });
        }

        public IActionResult Update(int id)
        {
            var question = _questionRepository.GetById(id);
            if (question == null)
            {
                return NotFound();
            }
            ViewBag.ExamTitle = _examRepository.GetById(question.ExamId)?.Title;
            return View(question);
        }

        [HttpPost]
        public IActionResult Update(Question model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.ExamTitle = _examRepository.GetById(model.ExamId)?.Title;
                return View(model);
            }
            _questionRepository.Update(model);
            TempData["Message"] = "Soru güncellendi.";
            return RedirectToAction("Index", new { examId = model.ExamId });
        }

        public IActionResult Delete(int id)
        {
            var question = _questionRepository.GetById(id);
            if (question == null)
            {
                return NotFound();
            }
            return View(question);
        }

        [HttpPost]
        public IActionResult Delete(Question model)
        {
            _questionRepository.Delete(model.Id);
            TempData["Message"] = "Soru silindi.";
            return RedirectToAction("Index", new { examId = model.ExamId });
        }
    }
}
