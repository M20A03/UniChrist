using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniChristBackend.Data;
using UniChristBackend.Models;
using UniChristBackend.Services;

namespace UniChristBackend.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index() => View();
        public IActionResult Privacy() => View();
        [HttpGet("/placements")]
        [HttpGet("/Home/Placements")]
        public IActionResult Placements() => View();

        [HttpGet("/search")]
        [HttpGet("/Home/Search")]
        public IActionResult Search(string? q = null)
        {
            ViewBag.Query = q?.Trim();
            return View();
        }

        [HttpGet("/Home/NotFoundPage")]
        public IActionResult NotFoundPage()
        {
            Response.StatusCode = 404;
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error() => View();
    }

    public class AboutController : Controller
    {
        public IActionResult Index() => View();

        [HttpGet("/about/history")]
        public IActionResult History() => View();

        [HttpGet("/about/vision-mission")]
        public IActionResult VisionMission() => View();

        [HttpGet("/about/leadership")]
        public IActionResult Leadership() => View();
    }

    public class AcademicsController : Controller
    {
        public IActionResult Index() => View(PublicCatalogData.Schools);

        [HttpGet("/academics/schools")]
        [HttpGet("/academics/schools/{slug}")]
        public IActionResult Schools(string? slug = null)
        {
            if (!string.IsNullOrWhiteSpace(slug))
            {
                var match = PublicCatalogData.Schools.FirstOrDefault(s => s.Slug.Equals(slug, StringComparison.OrdinalIgnoreCase));
                if (match == null)
                {
                    Response.StatusCode = 404;
                    return View("~/Views/Home/NotFoundPage.cshtml");
                }
                ViewBag.SelectedSchool = match;
            }
            return View(PublicCatalogData.Schools);
        }

        [HttpGet("/academics/departments")]
        [HttpGet("/academics/departments/{slug}")]
        public IActionResult Departments(string? slug = null)
        {
            ViewBag.DepartmentSlug = slug;
            return View(PublicCatalogData.Schools);
        }

        [HttpGet("/academics/programme")]
        [HttpGet("/academics/programme/{code}")]
        public IActionResult Programme(string? code = null)
        {
            if (string.IsNullOrWhiteSpace(code) || !PublicCatalogData.Programmes.TryGetValue(code.Trim(), out var prog))
            {
                Response.StatusCode = 404;
                return View("~/Views/Home/NotFoundPage.cshtml");
            }
            return View(prog);
        }
    }

    public class AdmissionsController : Controller
    {
        public IActionResult Index() => View();

        [HttpGet("/admissions/process")]
        [HttpGet("/admissions/eligibility")]
        [HttpGet("/admissions/fees")]
        [HttpGet("/admissions/selection-process")]
        [HttpGet("/admissions/faq")]
        public IActionResult IndexSection() => View("Index");

        [HttpGet("/admissions/apply")]
        public IActionResult Apply() => View();
    }

    public class ResearchController : Controller
    {
        public IActionResult Index() => View();
    }

    public class CampusLifeController : Controller
    {
        [HttpGet("/campus-life")]
        [HttpGet("/CampusLife")]
        public IActionResult Index() => View();
    }

    public class NewsController : Controller
    {
        public IActionResult Index() => View(PublicCatalogData.NewsArticles);

        [HttpGet("/news/details/{slug}")]
        public IActionResult Details(string slug)
        {
            var article = PublicCatalogData.NewsArticles.FirstOrDefault(a => a.Slug.Equals(slug, StringComparison.OrdinalIgnoreCase));
            if (article == null)
            {
                Response.StatusCode = 404;
                return View("~/Views/Home/NotFoundPage.cshtml");
            }
            return View(article);
        }

        [HttpGet("/events")]
        public IActionResult Events() => View(PublicCatalogData.Events);

        [HttpGet("/events/details/{slug}")]
        public IActionResult EventDetails(string slug)
        {
            var ev = PublicCatalogData.Events.FirstOrDefault(e => e.Slug.Equals(slug, StringComparison.OrdinalIgnoreCase));
            if (ev == null)
            {
                Response.StatusCode = 404;
                return View("~/Views/Home/NotFoundPage.cshtml");
            }
            return View(ev);
        }

        [HttpGet("/announcements")]
        public IActionResult Announcements() => View(PublicCatalogData.NewsArticles);
    }

    public class ContactController : Controller
    {
        public IActionResult Index() => View();
    }

    public class AccountController : Controller
    {
        private readonly UniChristDbContext _context;
        private readonly IPasswordService _passwordService;

        public AccountController(UniChristDbContext context, IPasswordService passwordService)
        {
            _context = context;
            _passwordService = passwordService;
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectByRole(User.FindFirstValue(ClaimTypes.Role) ?? "STUDENT");
            }

            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string registerNumberOrEmail, string password, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (string.IsNullOrWhiteSpace(registerNumberOrEmail) || string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "Please enter both your Register Number / University Email and password.";
                return View();
            }

            var user = await _context.Users
                .Include(u => u.Role)
                .Include(u => u.StudentProfile)
                    .ThenInclude(s => s!.Department)
                .Include(u => u.FacultyProfile)
                    .ThenInclude(f => f!.Department)
                .FirstOrDefaultAsync(u =>
                    (u.RegisterNumber == registerNumberOrEmail.Trim() || u.Email == registerNumberOrEmail.Trim())
                    && u.IsActive);

            if (user == null || !_passwordService.VerifyPassword(user, password))
            {
                ViewBag.Error = "Invalid credentials or inactive account. Please verify your University ID and password.";
                return View();
            }

            var roleName = (user.Role?.RoleName ?? "STUDENT").ToUpperInvariant();
            var department = user.StudentProfile?.Department?.DeptName
                ?? user.FacultyProfile?.Department?.DeptName
                ?? "CHRIST (Deemed to be University) BYC";

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new(ClaimTypes.Name, user.FullName),
                new(ClaimTypes.Email, user.Email),
                new(ClaimTypes.Role, roleName),
                new("RegisterNumber", user.RegisterNumber),
                new("Department", department)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8)
                });

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }

            return RedirectByRole(roleName);
        }

        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LogoutPost()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult AccessDenied()
        {
            return View();
        }

        private IActionResult RedirectByRole(string role) => role.ToUpperInvariant() switch
        {
            "ADMIN" => RedirectToAction("Index", "Dashboard", new { area = "Admin" }),
            "HOD" => RedirectToAction("Index", "Dashboard", new { area = "HOD" }),
            "FACULTY" => RedirectToAction("Index", "Dashboard", new { area = "Faculty" }),
            _ => RedirectToAction("Index", "Dashboard", new { area = "Student" })
        };
    }
}
