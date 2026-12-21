using Microsoft.AspNetCore.Mvc;

namespace ExamPortal.Controllers
{
    // Public interface: landing page. Signed-in users are redirected to their own page.
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            if (User.IsInRole("Admin") || User.IsInRole("Teacher"))
            {
                return RedirectToAction("Index", "Dashboard");
            }
            if (User.IsInRole("Student"))
            {
                return RedirectToAction("Index", "Attempt");
            }
            return View();
        }
    }
}
