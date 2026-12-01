using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace UniChristBackend.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "ADMIN")]
    public class DashboardController : Controller
    {
        public IActionResult Index() => View();
        public IActionResult Users() => View();
        public IActionResult Approvals() => View();
        public IActionResult Bookings() => View();
        public IActionResult Logs() => View();
    }
}
