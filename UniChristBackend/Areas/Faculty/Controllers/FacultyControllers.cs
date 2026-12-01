using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace UniChristBackend.Areas.Faculty.Controllers
{
    [Area("Faculty")]
    [Authorize(Roles = "FACULTY,HOD,ADMIN")]
    public class DashboardController : Controller
    {
        public IActionResult Index() => View();
        public IActionResult AttendanceRegister() => View();
        public IActionResult StudentRequests() => View();
    }
}
