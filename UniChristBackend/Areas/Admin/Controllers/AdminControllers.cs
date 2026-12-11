using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniChristBackend.Data;
using UniChristBackend.Services;

namespace UniChristBackend.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "ADMIN")]
    public class DashboardController : Controller
    {
        private readonly UniChristDbContext _context;
        private readonly IGrievanceService _grievanceService;
        private readonly IParkingService _parkingService;
        private readonly ICafeteriaService _cafeteriaService;

        public DashboardController(
            UniChristDbContext context,
            IGrievanceService grievanceService,
            IParkingService parkingService,
            ICafeteriaService cafeteriaService)
        {
            _context = context;
            _grievanceService = grievanceService;
            _parkingService = parkingService;
            _cafeteriaService = cafeteriaService;
        }

        [HttpGet("/admin/dashboard")]
        [HttpGet("/Admin/Dashboard")]
        public async Task<IActionResult> Index()
        {
            ViewBag.TotalUsers = await _context.Users.CountAsync();
            ViewBag.TotalStudents = await _context.Students.CountAsync();
            ViewBag.TotalFaculty = await _context.Faculties.CountAsync();
            ViewBag.TotalGrievances = await _context.Grievances.CountAsync();
            ViewBag.TotalOrders = await _context.CafeteriaOrders.CountAsync();
            ViewBag.ParkingOccupied = await _context.ParkingSlots.CountAsync(p => p.IsOccupied);
            ViewBag.ParkingTotal = await _context.ParkingSlots.CountAsync();
            return View();
        }

        [HttpGet("/admin/users")]
        public async Task<IActionResult> Users()
        {
            var users = await _context.Users
                .Include(u => u.Role)
                .OrderBy(u => u.UserId)
                .ToListAsync();
            return View(users);
        }

        [HttpGet("/admin/approvals")]
        public async Task<IActionResult> Approvals()
        {
            var grievances = await _grievanceService.GetGrievancesAsync();
            return View(grievances);
        }

        [HttpGet("/admin/bookings")]
        public async Task<IActionResult> Bookings()
        {
            ViewBag.ParkingSlots = await _parkingService.GetSlotsAsync();
            ViewBag.Orders = await _cafeteriaService.GetAllActiveOrdersAsync();
            return View();
        }

        [HttpGet("/admin/logs")]
        public async Task<IActionResult> Logs()
        {
            var logs = await _context.GrievanceAuditLogs
                .Include(l => l.ChangedByUser)
                .OrderByDescending(l => l.ActionTimestamp)
                .Take(50)
                .ToListAsync();
            return View(logs);
        }
    }
}
