using ExamPortal.Models;
using ExamPortal.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Microsoft.EntityFrameworkCore;

namespace ExamPortal.Controllers
{
    // Admin: manages teacher and student accounts
    [Authorize(Roles = "Admin")]
    public class UserController : Controller
    {
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly UserManager<ApplicationUser> _userManager;

        public UserController(IStringLocalizer<SharedResource> localizer, UserManager<ApplicationUser> userManager)
        {
            _localizer = localizer;
            _userManager = userManager;
        }

        // role: Teacher / Student / empty (all). An AJAX search request returns only the table.
        public async Task<IActionResult> Index(string search, string role, int page = 1)
        {
            var users = new List<ApplicationUser>();
            foreach (var roleName in new[] { "Teacher", "Student" })
            {
                if (string.IsNullOrEmpty(role) || role == roleName)
                {
                    users.AddRange(await _userManager.GetUsersInRoleAsync(roleName));
                }
            }
            if (!string.IsNullOrWhiteSpace(search))
            {
                users = users.Where(u => u.FullName.Contains(search, StringComparison.CurrentCultureIgnoreCase)
                    || u.UserName.Contains(search, StringComparison.CurrentCultureIgnoreCase)
                    || (u.StudentNumber ?? "").Contains(search)).ToList();
            }

            var paged = PagedList<ApplicationUser>.Create(users.OrderBy(u => u.FullName).AsQueryable(), page);
            var rows = new List<(ApplicationUser User, string Role)>();
            foreach (var user in paged.Items)
            {
                rows.Add((user, (await _userManager.GetRolesAsync(user)).First()));
            }
            var model = paged.WithItems(rows);

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("_UserTable", model);
            }
            return View(model);
        }

        public IActionResult Add()
        {
            return View(new UserFormViewModel { Role = "Student" });
        }

        [HttpPost]
        public async Task<IActionResult> Add(UserFormViewModel model)
        {
            if (model.Role != "Teacher" && model.Role != "Student")
            {
                ModelState.AddModelError("Role", _localizer["Msg_RoleInvalid"].Value);
            }
            if (string.IsNullOrEmpty(model.Password) || model.Password.Length < 6)
            {
                ModelState.AddModelError("Password", _localizer["Msg_PasswordTooShort"].Value);
            }
            if (await _userManager.FindByNameAsync(model.UserName ?? "") != null)
            {
                ModelState.AddModelError("UserName", _localizer["Msg_UserNameTaken"].Value);
            }
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = new ApplicationUser
            {
                UserName = model.UserName,
                FullName = model.FullName,
                StudentNumber = model.Role == "Student" ? model.StudentNumber : null,
                IsActive = true
            };
            await _userManager.CreateAsync(user, model.Password);
            await _userManager.AddToRoleAsync(user, model.Role);
            TempData["Message"] = _localizer["Msg_UserCreated"].Value;
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null || await _userManager.IsInRoleAsync(user, "Admin"))
            {
                return NotFound();
            }
            var role = (await _userManager.GetRolesAsync(user)).First();
            return View(new UserFormViewModel { Id = user.Id, FullName = user.FullName, StudentNumber = user.StudentNumber, UserName = user.UserName, Role = role });
        }

        // Only the name and student number can change (role and user name are fixed)
        [HttpPost]
        public async Task<IActionResult> Update(UserFormViewModel model)
        {
            var user = await _userManager.FindByIdAsync(model.Id);
            if (user == null || await _userManager.IsInRoleAsync(user, "Admin"))
            {
                return NotFound();
            }
            ModelState.Remove("Password");
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            user.FullName = model.FullName;
            if (await _userManager.IsInRoleAsync(user, "Student"))
            {
                user.StudentNumber = model.StudentNumber;
            }
            await _userManager.UpdateAsync(user);
            TempData["Message"] = _localizer["Msg_UserUpdated"].Value;
            return RedirectToAction("Index");
        }

        // AJAX: activate / deactivate the account. Admin accounts cannot be changed.
        [HttpPost]
        public async Task<IActionResult> ToggleActive(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null || await _userManager.IsInRoleAsync(user, "Admin"))
            {
                return NotFound();
            }
            user.IsActive = !user.IsActive;
            await _userManager.UpdateAsync(user);
            // Changing the security stamp also signs out open sessions
            await _userManager.UpdateSecurityStampAsync(user);
            return Json(new { value = user.IsActive });
        }
    }
}
