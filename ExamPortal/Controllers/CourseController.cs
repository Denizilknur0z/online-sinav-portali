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
    // Admin manages all courses; a teacher sees only their own courses and students
    [Authorize(Roles = "Admin,Teacher")]
    public class CourseController : Controller
    {
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly CourseRepository _courseRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IMapper _mapper;

        public CourseController(IStringLocalizer<SharedResource> localizer, CourseRepository courseRepository, UserManager<ApplicationUser> userManager, IMapper mapper)
        {
            _localizer = localizer;
            _courseRepository = courseRepository;
            _userManager = userManager;
            _mapper = mapper;
        }

        public IActionResult Index(string search, int page = 1)
        {
            string teacherId = User.IsInRole("Teacher") ? _userManager.GetUserId(User) : null;
            ViewBag.Search = search;
            return View(_courseRepository.GetList(teacherId, search, page));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Add()
        {
            return View(new CourseFormViewModel { Teachers = await GetTeachers() });
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Add(CourseFormViewModel model)
        {
            if (_courseRepository.CodeExists(model.Code ?? "", 0))
            {
                ModelState.AddModelError("Code", _localizer["Msg_CourseCodeTaken"].Value);
            }
            if (!ModelState.IsValid)
            {
                model.Teachers = await GetTeachers();
                return View(model);
            }
            _courseRepository.Add(_mapper.Map<Course>(model));
            TempData["Message"] = _localizer["Msg_CourseAdded"].Value;
            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id)
        {
            var course = _courseRepository.GetById(id);
            if (course == null)
            {
                return NotFound();
            }
            var model = _mapper.Map<CourseFormViewModel>(course);
            model.Teachers = await GetTeachers();
            return View(model);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Update(CourseFormViewModel model)
        {
            var course = _courseRepository.GetById(model.Id);
            if (course == null)
            {
                return NotFound();
            }
            if (_courseRepository.CodeExists(model.Code ?? "", model.Id))
            {
                ModelState.AddModelError("Code", _localizer["Msg_CourseCodeTaken"].Value);
            }
            if (!ModelState.IsValid)
            {
                model.Teachers = await GetTeachers();
                return View(model);
            }
            _mapper.Map(model, course);
            _courseRepository.Update(course);
            TempData["Message"] = _localizer["Msg_CourseUpdated"].Value;
            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult ToggleArchive(int id)
        {
            _courseRepository.ToggleArchive(id);
            TempData["Message"] = _localizer["Msg_CourseStatusChanged"].Value;
            return RedirectToAction("Index");
        }

        // Course students: a teacher sees only their own course; adding/removing students is an admin task
        public async Task<IActionResult> Students(int id)
        {
            var course = _courseRepository.GetById(id);
            if (course == null || (User.IsInRole("Teacher") && course.TeacherId != _userManager.GetUserId(User)))
            {
                return NotFound();
            }
            var enrolled = _courseRepository.GetStudents(id);
            var available = (await _userManager.GetUsersInRoleAsync("Student"))
                .Where(s => s.IsActive && !enrolled.Any(e => e.Id == s.Id)).OrderBy(s => s.FullName).ToList();
            return View(new CourseStudentsViewModel { Course = course, Enrolled = enrolled, Available = available });
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> AddStudent(int id, string studentId)
        {
            var student = await _userManager.FindByIdAsync(studentId ?? "");
            if (_courseRepository.GetById(id) == null || student == null || !await _userManager.IsInRoleAsync(student, "Student"))
            {
                return NotFound();
            }
            _courseRepository.AddStudent(id, studentId);
            return RedirectToAction("Students", new { id });
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult RemoveStudent(int id, string studentId)
        {
            _courseRepository.RemoveStudent(id, studentId);
            return RedirectToAction("Students", new { id });
        }

        private async Task<List<SelectListItem>> GetTeachers()
        {
            return (await _userManager.GetUsersInRoleAsync("Teacher")).Where(t => t.IsActive)
                .Select(t => new SelectListItem(t.FullName, t.Id)).ToList();
        }
    }
}
