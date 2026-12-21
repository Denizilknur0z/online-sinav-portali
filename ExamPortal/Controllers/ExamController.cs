using AutoMapper;
using ExamPortal.Models;
using ExamPortal.Repositories;
using ExamPortal.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ExamPortal.Controllers
{
    // Admin lists all exams (read-only); a teacher manages only the exams of their own courses
    [Authorize(Roles = "Admin,Teacher")]
    public class ExamController : Controller
    {
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly ExamRepository _examRepository;
        private readonly CourseRepository _courseRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IMapper _mapper;

        public ExamController(IStringLocalizer<SharedResource> localizer, ExamRepository examRepository, CourseRepository courseRepository,
            UserManager<ApplicationUser> userManager, IMapper mapper)
        {
            _localizer = localizer;
            _examRepository = examRepository;
            _courseRepository = courseRepository;
            _userManager = userManager;
            _mapper = mapper;
        }

        public IActionResult Index(string search, int page = 1)
        {
            string teacherId = User.IsInRole("Teacher") ? _userManager.GetUserId(User) : null;
            ViewBag.Search = search;
            var paged = _examRepository.GetList(teacherId, search, page);
            return View(paged.WithItems(_mapper.Map<List<ExamListItemViewModel>>(paged.Items)));
        }

        [Authorize(Roles = "Teacher")]
        public IActionResult Add()
        {
            var model = new ExamFormViewModel
            {
                StartAt = DateTime.Now.Date.AddHours(9),
                EndAt = DateTime.Now.Date.AddDays(7).AddHours(18),
                DurationMinutes = 30,
                PassScore = 50
            };
            model.Courses = GetCourses();
            return View(model);
        }

        [Authorize(Roles = "Teacher")]
        [HttpPost]
        public IActionResult Add(ExamFormViewModel model)
        {
            CheckCourse(model);
            if (!ModelState.IsValid)
            {
                model.Courses = GetCourses();
                return View(model);
            }
            var exam = _mapper.Map<Exam>(model);
            exam.IsActive = false;   // a new exam starts as a draft; publish it after adding questions and assigning students
            _examRepository.Add(exam);
            TempData["Message"] = _localizer["Msg_ExamAdded"].Value;
            return RedirectToAction("Index", "Question", new { examId = exam.Id });
        }

        [Authorize(Roles = "Teacher")]
        public IActionResult Update(int id)
        {
            var exam = GetOwnExam(id);
            if (exam == null)
            {
                return NotFound();
            }
            var model = _mapper.Map<ExamFormViewModel>(exam);
            model.Courses = GetCourses();
            ViewBag.Locked = _examRepository.HasAttempts(id);
            return View(model);
        }

        [Authorize(Roles = "Teacher")]
        [HttpPost]
        public IActionResult Update(ExamFormViewModel model)
        {
            var exam = GetOwnExam(model.Id);
            if (exam == null)
            {
                return NotFound();
            }

            // If a student has taken the exam, the course and pass score cannot change (keeps past results consistent)
            bool locked = _examRepository.HasAttempts(exam.Id);
            if (locked)
            {
                model.CourseId = exam.CourseId;
                model.PassScore = exam.PassScore;
            }
            CheckCourse(model);
            if (!ModelState.IsValid)
            {
                model.Courses = GetCourses();
                ViewBag.Locked = locked;
                return View(model);
            }

            _mapper.Map(model, exam);
            _examRepository.Update(exam);
            TempData["Message"] = _localizer["Msg_ExamUpdated"].Value;
            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Teacher")]
        public IActionResult Delete(int id)
        {
            var exam = GetOwnExam(id);
            if (exam == null)
            {
                return NotFound();
            }
            ViewBag.HasAttempts = _examRepository.HasAttempts(id);
            return View(exam);
        }

        [Authorize(Roles = "Teacher")]
        [HttpPost]
        public IActionResult Delete(Exam model)
        {
            var exam = GetOwnExam(model.Id);
            if (exam == null)
            {
                return NotFound();
            }
            // Never delete student results: an exam that has attempts cannot be deleted
            if (_examRepository.HasAttempts(exam.Id))
            {
                TempData["Message"] = _localizer["Msg_ExamHasAttempts"].Value;
                return RedirectToAction("Index");
            }
            _examRepository.Delete(exam.Id);
            TempData["Message"] = _localizer["Msg_ExamDeleted"].Value;
            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Teacher")]
        [HttpPost]
        public IActionResult Copy(int id)
        {
            var exam = GetOwnExam(id);
            if (exam == null)
            {
                return NotFound();
            }
            var copy = _examRepository.Copy(exam, " (copy)");
            TempData["Message"] = _localizer["Msg_ExamCopied"].Value;
            return RedirectToAction("Update", new { id = copy.Id });
        }

        // AJAX: publish / unpublish the exam
        [Authorize(Roles = "Teacher")]
        [HttpPost]
        public IActionResult ToggleActive(int id)
        {
            if (GetOwnExam(id) == null)
            {
                return NotFound();
            }
            return Json(new { value = _examRepository.ToggleActive(id) });
        }

        // AJAX: publish / hide the results for students
        [Authorize(Roles = "Teacher")]
        [HttpPost]
        public IActionResult TogglePublish(int id)
        {
            if (GetOwnExam(id) == null)
            {
                return NotFound();
            }
            return Json(new { value = _examRepository.ToggleResultsPublished(id) });
        }

        [Authorize(Roles = "Teacher")]
        public IActionResult Assign(int id)
        {
            var exam = GetOwnExam(id);
            if (exam == null)
            {
                return NotFound();
            }
            var model = new ExamAssignViewModel
            {
                Exam = exam,
                Students = _courseRepository.GetStudents(exam.CourseId),
                AssignedIds = _examRepository.GetAssignedStudentIds(id)
            };
            return View(model);
        }

        // Only enrolled students of the course can be assigned
        [Authorize(Roles = "Teacher")]
        [HttpPost]
        public IActionResult Assign(int id, List<string> studentIds)
        {
            var exam = GetOwnExam(id);
            if (exam == null)
            {
                return NotFound();
            }
            var enrolledIds = _courseRepository.GetStudents(exam.CourseId).Select(s => s.Id).ToList();
            var selected = (studentIds ?? new List<string>()).Where(s => enrolledIds.Contains(s)).Distinct().ToList();
            _examRepository.SetAssignments(id, selected);
            TempData["Message"] = _localizer["Msg_Assigned", selected.Count].Value;
            return RedirectToAction("Index");
        }

        // A teacher can reach only the exams of their own courses (someone else's exam returns 404)
        private Exam GetOwnExam(int id)
        {
            var exam = _examRepository.GetById(id);
            if (exam == null || exam.Course.TeacherId != _userManager.GetUserId(User))
            {
                return null;
            }
            return exam;
        }

        private List<SelectListItem> GetCourses()
        {
            return _courseRepository.GetActiveByTeacher(_userManager.GetUserId(User))
                .Select(c => new SelectListItem(c.Code + " - " + c.Name, c.Id.ToString())).ToList();
        }

        // The selected course must belong to the teacher
        private void CheckCourse(ExamFormViewModel model)
        {
            var course = _courseRepository.GetById(model.CourseId);
            if (course == null || course.TeacherId != _userManager.GetUserId(User))
            {
                ModelState.AddModelError("CourseId", _localizer["Msg_InvalidCourse"].Value);
            }
        }
    }
}
