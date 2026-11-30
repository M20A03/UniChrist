using Microsoft.AspNetCore.Mvc;

namespace UniChristBackend.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index() => View();
        public IActionResult Privacy() => View();
    }

    public class AboutController : Controller
    {
        public IActionResult Index() => View();
    }

    public class AcademicsController : Controller
    {
        public IActionResult Index() => View();
    }

    public class AdmissionsController : Controller
    {
        public IActionResult Index() => View();
    }

    public class ResearchController : Controller
    {
        public IActionResult Index() => View();
    }

    public class CampusLifeController : Controller
    {
        public IActionResult Index() => View();
    }

    public class NewsController : Controller
    {
        public IActionResult Index() => View();
    }

    public class ContactController : Controller
    {
        public IActionResult Index() => View();
    }

    public class AccountController : Controller
    {
        public IActionResult Login() => View();
        public IActionResult Logout() => RedirectToAction("Index", "Home");
    }
}
