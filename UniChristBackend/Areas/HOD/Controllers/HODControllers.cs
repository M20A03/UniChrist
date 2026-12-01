using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace UniChristBackend.Areas.HOD.Controllers
{
    [Area("HOD")]
    [Authorize(Roles = "HOD,ADMIN")]
    public class DashboardController : Controller
    {
        public IActionResult Index() => View();
        public IActionResult Approvals() => View();
        public IActionResult Timetables() => View();
    }
}
