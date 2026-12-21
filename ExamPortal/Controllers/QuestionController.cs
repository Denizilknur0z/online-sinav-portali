using AutoMapper;
using ExamPortal.Models;
using ExamPortal.Repositories;
using ExamPortal.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace ExamPortal.Controllers
{
    // Questions belong directly to an exam. A teacher manages only the questions of their own exams.
    [Authorize(Roles = "Teacher")]
    public class QuestionController : Controller
    {
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly QuestionRepository _questionRepository;
        private readonly ExamRepository _examRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IMapper _mapper;

        public QuestionController(IStringLocalizer<SharedResource> localizer, QuestionRepository questionRepository, ExamRepository examRepository,
            UserManager<ApplicationUser> userManager, IMapper mapper)
        {
            _localizer = localizer;
            _questionRepository = questionRepository;
            _examRepository = examRepository;
            _userManager = userManager;
            _mapper = mapper;
        }

        public IActionResult Index(int examId)
        {
            var exam = GetOwnExam(examId);
            if (exam == null)
            {
                return NotFound();
            }
            var model = new ExamQuestionsViewModel
            {
                Exam = exam,
                Questions = _questionRepository.GetListByExamId(examId),
                Locked = _examRepository.HasAttempts(examId)
            };
            return View(model);
        }

        public IActionResult Add(int examId)
        {
            var exam = GetOwnExam(examId);
            if (exam == null || _examRepository.HasAttempts(examId))
            {
                return NotFound();
            }
            ViewBag.ExamTitle = exam.Title;
            return View(new QuestionFormViewModel { ExamId = examId, CorrectOption = "A", Points = 10 });
        }

        [HttpPost]
        public IActionResult Add(QuestionFormViewModel model)
        {
            var exam = GetOwnExam(model.ExamId);
            if (exam == null || _examRepository.HasAttempts(model.ExamId))
            {
                return NotFound();
            }
            if (!ModelState.IsValid)
            {
                ViewBag.ExamTitle = exam.Title;
                return View(model);
            }
            model.Id = 0;
            _questionRepository.Add(_mapper.Map<Question>(model));
            TempData["Message"] = _localizer["Msg_QuestionAdded"].Value;
            return RedirectToAction("Index", new { examId = model.ExamId });
        }

        public IActionResult Update(int id)
        {
            var question = _questionRepository.GetById(id);
            var exam = question == null ? null : GetOwnExam(question.ExamId);
            if (exam == null || _examRepository.HasAttempts(exam.Id))
            {
                return NotFound();
            }
            ViewBag.ExamTitle = exam.Title;
            return View(_mapper.Map<QuestionFormViewModel>(question));
        }

        [HttpPost]
        public IActionResult Update(QuestionFormViewModel model)
        {
            var question = _questionRepository.GetById(model.Id);
            var exam = question == null ? null : GetOwnExam(question.ExamId);
            if (exam == null || _examRepository.HasAttempts(exam.Id))
            {
                return NotFound();
            }
            if (!ModelState.IsValid)
            {
                ViewBag.ExamTitle = exam.Title;
                model.ExamId = exam.Id;
                return View(model);
            }
            model.ExamId = exam.Id;   // the exam a question belongs to cannot be changed from the form
            _mapper.Map(model, question);
            _questionRepository.Update(question);
            TempData["Message"] = _localizer["Msg_QuestionUpdated"].Value;
            return RedirectToAction("Index", new { examId = exam.Id });
        }

        public IActionResult Delete(int id)
        {
            var question = _questionRepository.GetById(id);
            var exam = question == null ? null : GetOwnExam(question.ExamId);
            if (exam == null || _examRepository.HasAttempts(exam.Id))
            {
                return NotFound();
            }
            return View(question);
        }

        [HttpPost]
        public IActionResult Delete(Question model)
        {
            var question = _questionRepository.GetById(model.Id);
            var exam = question == null ? null : GetOwnExam(question.ExamId);
            if (exam == null || _examRepository.HasAttempts(exam.Id))
            {
                return NotFound();
            }
            _questionRepository.Delete(question.Id);
            TempData["Message"] = _localizer["Msg_QuestionDeleted"].Value;
            return RedirectToAction("Index", new { examId = exam.Id });
        }

        private Exam GetOwnExam(int examId)
        {
            var exam = _examRepository.GetById(examId);
            if (exam == null || exam.Course.TeacherId != _userManager.GetUserId(User))
            {
                return null;
            }
            return exam;
        }
    }
}
