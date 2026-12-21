using ExamPortal.Models;
using ExamPortal.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace ExamPortal.Controllers
{
    public class AccountController : Controller
    {
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AccountController(IStringLocalizer<SharedResource> localizer, UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            _localizer = localizer;
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.FindByNameAsync(model.UserName);
            if (user != null && !user.IsActive)
            {
                ModelState.AddModelError("", _localizer["Msg_AccountInactive"].Value);
                return View(model);
            }

            // Identity compares the password with the stored hash
            var result = await _signInManager.PasswordSignInAsync(model.UserName, model.Password, false, false);
            if (!result.Succeeded)
            {
                ModelState.AddModelError("", _localizer["Msg_LoginFailed"].Value);
                return View(model);
            }

            return RedirectToAction("Index", "Home");
        }

        public IActionResult Register()
        {
            return View();
        }

        // Everyone who registers becomes a Student; only an admin can create Admin and Teacher accounts
        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (await _userManager.FindByNameAsync(model.UserName) != null)
            {
                ModelState.AddModelError("", _localizer["Msg_UserNameTaken"].Value);
                return View(model);
            }

            var user = new ApplicationUser
            {
                UserName = model.UserName,
                FullName = model.FullName,
                StudentNumber = model.StudentNumber,
                IsActive = true
            };
            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                // The user name was checked above; the only remaining error is the password rule
                ModelState.AddModelError("", _localizer["Msg_PasswordTooShort"].Value);
                return View(model);
            }

            await _userManager.AddToRoleAsync(user, "Student");
            await _signInManager.SignInAsync(user, false);
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }

        [Authorize]
        public IActionResult ChangePassword()
        {
            return View();
        }

        // The current password is checked by Identity; the user stays signed in afterwards
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var user = await _userManager.GetUserAsync(User);
            var result = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
            if (!result.Succeeded)
            {
                ModelState.AddModelError("", _localizer["Msg_ChangePasswordFailed"].Value);
                return View(model);
            }
            await _signInManager.RefreshSignInAsync(user);
            TempData["Message"] = _localizer["Msg_PasswordChanged"].Value;
            return RedirectToAction("Index", "Home");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
