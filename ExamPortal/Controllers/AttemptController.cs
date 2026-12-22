using AutoMapper;
using ExamPortal.Hubs;
using ExamPortal.Models;
using ExamPortal.Repositories;
using ExamPortal.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Microsoft.AspNetCore.SignalR;

namespace ExamPortal.Controllers
{
    // Student interface: see assigned exams, take them, see the result
    [Authorize(Roles = "Student")]
    public class AttemptController : Controller
    {
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly ExamRepository _examRepository;
        private readonly AttemptRepository _attemptRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IHubContext<ResultHub> _hubContext;
        private readonly IMapper _mapper;

        public AttemptController(IStringLocalizer<SharedResource> localizer, ExamRepository examRepository, AttemptRepository attemptRepository,
            UserManager<ApplicationUser> userManager, IHubContext<ResultHub> hubContext, IMapper mapper)
        {
            _localizer = localizer;
            _examRepository = examRepository;
            _attemptRepository = attemptRepository;
            _userManager = userManager;
            _hubContext = hubContext;
            _mapper = mapper;
        }

        // Upcoming, open, in-progress, completed and missed exams
        public IActionResult Index(string filter)
        {
            var userId = _userManager.GetUserId(User);
            var now = DateTime.UtcNow;
            var list = new List<StudentExamViewModel>();

            foreach (var exam in _examRepository.GetAssignedList(userId))
            {
                var attempt = _attemptRepository.GetByUserAndExam(userId, exam.Id);
                if (attempt != null && attempt.SubmittedAt == null && now > attempt.DeadlineAt)
                {
                    // An expired but unsubmitted attempt is finished automatically
                    _attemptRepository.Finish(_attemptRepository.GetById(attempt.Id), exam);
                    attempt = _attemptRepository.GetByUserAndExam(userId, exam.Id);
                }

                string state;
                if (attempt != null) state = attempt.SubmittedAt != null ? "Completed" : "InProgress";
                else if (now < exam.StartAt) state = "Upcoming";
                else if (now > exam.EndAt) state = "Missed";
                else state = "Open";

                list.Add(new StudentExamViewModel { Exam = exam, Attempt = attempt, State = state });
            }
            ViewBag.Filter = filter;
            return View(list);
        }

        // The server starts the attempt; the rules are checked here
        [HttpPost]
        public IActionResult Start(int examId)
        {
            var userId = _userManager.GetUserId(User);
            var exam = _examRepository.GetById(examId);
            if (exam == null || !exam.IsActive || !_examRepository.IsAssigned(examId, userId))
            {
                return NotFound();   // an unassigned student can neither see nor start the exam
            }

            var attempt = _attemptRepository.GetByUserAndExam(userId, examId);
            if (attempt == null)
            {
                var now = DateTime.UtcNow;
                if (now < exam.StartAt || now > exam.EndAt)
                {
                    TempData["Message"] = _localizer["Msg_ExamOutsideTimeRange"].Value;
                    return RedirectToAction("Index");
                }
                if (exam.Questions.Count == 0)
                {
                    TempData["Message"] = _localizer["Msg_ExamNoQuestions"].Value;
                    return RedirectToAction("Index");
                }
                attempt = _attemptRepository.Start(exam, userId);
            }

            // If already started, continue where it stopped; if finished, go to the result
            if (attempt.SubmittedAt != null)
            {
                return RedirectToAction("Result", new { id = attempt.Id });
            }
            return RedirectToAction("Take", new { id = attempt.Id });
        }

        // Exam screen: the server calculates the remaining time, so a page refresh does not change it
        public IActionResult Take(int id)
        {
            var attempt = GetOwnAttempt(id);
            if (attempt == null)
            {
                return NotFound();
            }
            var exam = _examRepository.GetById(attempt.ExamId);
            if (attempt.SubmittedAt != null)
            {
                return RedirectToAction("Result", new { id });
            }
            if (DateTime.UtcNow > attempt.DeadlineAt)
            {
                _attemptRepository.Finish(attempt, exam);
                return RedirectToAction("Result", new { id });
            }

            var model = new TakeExamViewModel
            {
                AttemptId = id,
                Title = exam.Title,
                RemainingSeconds = (int)(attempt.DeadlineAt - DateTime.UtcNow).TotalSeconds,
                Questions = _mapper.Map<List<TakeQuestionViewModel>>(OrderQuestions(exam, id))
            };
            foreach (var question in model.Questions)
            {
                question.Options = BuildOptions(exam.Questions.First(q => q.Id == question.Id), id, exam.ShuffleOptions);
                question.Selected = attempt.Answers.FirstOrDefault(a => a.QuestionId == question.Id)?.SelectedOption;
            }
            return View(model);
        }

        // AJAX autosave: an answer arriving after the deadline is rejected
        [HttpPost]
        public IActionResult SaveAnswer(int attemptId, int questionId, string option)
        {
            var attempt = GetOwnAttempt(attemptId);
            if (attempt == null)
            {
                return NotFound();
            }
            if (attempt.SubmittedAt != null || DateTime.UtcNow > attempt.DeadlineAt)
            {
                return StatusCode(409, new { message = _localizer["Msg_TimeUp"].Value });
            }
            var exam = _examRepository.GetById(attempt.ExamId);
            if (!exam.Questions.Any(q => q.Id == questionId) || !(option == "A" || option == "B" || option == "C" || option == "D"))
            {
                return BadRequest(new { message = _localizer["Msg_InvalidAnswer"].Value });
            }
            _attemptRepository.SaveAnswer(attempt, questionId, option);
            return Json(new { saved = true });
        }

        // Double submit creates no second result: a finished attempt goes straight to the result
        [HttpPost]
        public async Task<IActionResult> Submit(int id)
        {
            var attempt = GetOwnAttempt(id);
            if (attempt == null)
            {
                return NotFound();
            }
            if (attempt.SubmittedAt != null)
            {
                return RedirectToAction("Result", new { id });
            }

            var exam = _examRepository.GetById(attempt.ExamId);

            // Form answers (for any that were not autosaved) are accepted only before the deadline (5 s tolerance)
            if (Request.HasFormContentType && DateTime.UtcNow <= attempt.DeadlineAt.AddSeconds(5))
            {
                foreach (var question in exam.Questions)
                {
                    string option = Request.Form["answers[" + question.Id + "]"];
                    if (option == "A" || option == "B" || option == "C" || option == "D")
                    {
                        _attemptRepository.SaveAnswer(attempt, question.Id, option);
                    }
                }
            }

            _attemptRepository.Finish(_attemptRepository.GetById(id), exam);

            // SignalR: live notification only to the course teacher
            var user = await _userManager.GetUserAsync(User);
            var finished = _attemptRepository.GetById(id);
            await _hubContext.Clients.User(exam.Course.TeacherId)
                .SendAsync("AttemptSubmitted", user.FullName, exam.Title, finished.Score, finished.TotalPoints);

            return RedirectToAction("Result", new { id });
        }

        // Result: visible only if the teacher published it; correct answers need a separate permission
        public IActionResult Result(int id)
        {
            var attempt = _attemptRepository.GetDetailById(id);
            if (attempt == null || attempt.UserId != _userManager.GetUserId(User) || attempt.SubmittedAt == null)
            {
                return NotFound();
            }
            ViewBag.Published = attempt.Exam.ResultsPublished;
            ViewBag.ShowCorrect = attempt.Exam.ResultsPublished && attempt.Exam.ShowCorrectAnswers;
            return View(attempt);
        }

        // Question order: by id, or shuffled with a seed that depends only on the attempt,
        // so a refresh keeps the same order while every student gets a different one.
        private static List<Question> OrderQuestions(Exam exam, int attemptId)
        {
            var questions = exam.Questions.OrderBy(q => q.Id).ToList();
            if (exam.ShuffleQuestions)
            {
                var random = new Random(attemptId * 7919);
                questions = questions.OrderBy(q => random.Next()).ToList();
            }
            return questions;
        }

        // Options in display order. With shuffling, the order depends only on (attempt, question),
        // so a page refresh shows the same order while every student gets a different one.
        private static List<TakeOptionViewModel> BuildOptions(Question question, int attemptId, bool shuffle)
        {
            var options = new List<TakeOptionViewModel>
            {
                new TakeOptionViewModel { Letter = "A", Text = question.OptionA },
                new TakeOptionViewModel { Letter = "B", Text = question.OptionB },
                new TakeOptionViewModel { Letter = "C", Text = question.OptionC },
                new TakeOptionViewModel { Letter = "D", Text = question.OptionD }
            };
            if (shuffle)
            {
                var random = new Random(attemptId * 100003 + question.Id);
                options = options.OrderBy(o => random.Next()).ToList();
            }
            return options;
        }

        // Another student's attempt cannot be accessed
        private Attempt GetOwnAttempt(int id)
        {
            var attempt = _attemptRepository.GetById(id);
            if (attempt == null || attempt.UserId != _userManager.GetUserId(User))
            {
                return null;
            }
            return attempt;
        }
    }
}
