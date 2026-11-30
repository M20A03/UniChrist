using Microsoft.AspNetCore.Mvc;

namespace UniChristBackend.Areas.Student.Controllers
{
    [Area("Student")]
    public class DashboardController : Controller
    {
        public IActionResult Index() => View();
    }

    [Area("Student")]
    public class AttendanceController : Controller
    {
        public IActionResult Index() => View();
    }

    [Area("Student")]
    public class FormsController : Controller
    {
        public IActionResult Index() => View();
    }

    [Area("Student")]
    public class CampusController : Controller
    {
        public IActionResult Timetable() => View();
        public IActionResult Map() => View();
        public IActionResult Cafeteria() => View();
    }
}
