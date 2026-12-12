using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniChristBackend.Data;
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
    }

    public class AcademicsController : Controller
    {
        public IActionResult Index() => View();

        [HttpGet("/academics/programme")]
        [HttpGet("/academics/programme/{code}")]
        public IActionResult Programme(string? code = "BCA")
        {
            ViewBag.ProgrammeCode = (code ?? "BCA").ToUpperInvariant();
            return View();
        }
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
        [HttpGet("/campus-life")]
        [HttpGet("/CampusLife")]
        public IActionResult Index() => View();
    }

    public class NewsController : Controller
    {
        public IActionResult Index() => View();

        [HttpGet("/news/details/{id?}")]
        public IActionResult Details(string? id = "1")
        {
            ViewBag.ArticleId = id ?? "1";
            return View();
        }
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
