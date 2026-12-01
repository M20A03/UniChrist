using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace UniChristBackend.Areas.Student.Controllers
{
    [Area("Student")]
    [Authorize(Roles = "STUDENT,ADMIN")]
    public class DashboardController : Controller
    {
        public IActionResult Index() => View();
    }

    [Area("Student")]
    [Authorize(Roles = "STUDENT,ADMIN")]
    public class AttendanceController : Controller
    {
        public IActionResult Index() => View();
    }

    [Area("Student")]
    [Authorize(Roles = "STUDENT,ADMIN")]
    public class FormsController : Controller
    {
        public IActionResult Index() => View();
    }

    [Area("Student")]
    [Authorize(Roles = "STUDENT,ADMIN")]
    public class CampusController : Controller
    {
        public IActionResult Timetable() => View();
        public IActionResult Map() => View();
        public IActionResult Cafeteria() => View();
    }
}
