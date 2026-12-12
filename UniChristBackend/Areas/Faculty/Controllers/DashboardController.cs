using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniChristBackend.Data;
using UniChristBackend.Models;
using UniChristBackend.Services;

namespace UniChristBackend.Areas.Faculty.Controllers
{
    [Area("Faculty")]
    [Authorize(Roles = "FACULTY,HOD,ADMIN")]
    public class DashboardController : Controller
    {
        private readonly UniChristDbContext _context;
        private readonly IFacultyLocationService _facultyService;
        private readonly IGrievanceService _grievanceService;

        public DashboardController(
            UniChristDbContext context,
            IFacultyLocationService facultyService,
            IGrievanceService grievanceService)
        {
            _context = context;
            _facultyService = facultyService;
            _grievanceService = grievanceService;
        }

        private int CurrentUserId => int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;

        [HttpGet("/faculty/dashboard")]
        [HttpGet("/Faculty/Dashboard")]
        public async Task<IActionResult> Index()
        {
            ViewBag.Timetable = await _facultyService.GetFacultyTimetableAsync(CurrentUserId);
            ViewBag.LiveLocations = await _facultyService.GetLiveFacultyLocationsAsync();
            ViewBag.OpenGrievances = await _grievanceService.GetGrievancesAsync(status: "IN_PROGRESS");
            return View();
        }

        [HttpGet("/faculty/timetable")]
        public async Task<IActionResult> Timetable()
        {
            var tt = await _facultyService.GetFacultyTimetableAsync(CurrentUserId);
            return View(tt);
        }

        [HttpGet("/faculty/location")]
        public async Task<IActionResult> Location()
        {
            ViewBag.Rooms = await _context.CampusRooms.Include(r => r.Block).OrderBy(r => r.RoomNumber).ToListAsync();
            var live = await _facultyService.GetLiveFacultyLocationsAsync();
            return View(live);
        }

        [HttpPost("/faculty/location/override")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetOverride(string statusType, int? assignedRoomId, string? notes, int durationMinutes = 60)
        {
            await _facultyService.AddOverrideAsync(new SimulateOverrideDto
            {
                FacultyId = CurrentUserId,
                StatusType = statusType,
                AssignedRoomId = assignedRoomId,
                Notes = notes,
                DurationMinutes = durationMinutes
            });

            TempData["Success"] = $"Availability override ({statusType}) active for {durationMinutes} minutes.";
            return RedirectToAction(nameof(Location));
        }

        [HttpGet("/faculty/attendance")]
        public IActionResult Attendance() => View();

        [HttpGet("/faculty/marks")]
        public IActionResult Marks() => View();

        [HttpGet("/faculty/requests")]
        public IActionResult Requests() => View();

        [HttpGet("/faculty/grievances")]
        public async Task<IActionResult> Grievances()
        {
            var list = await _grievanceService.GetGrievancesAsync();
            return View(list);
        }

        [HttpPost("/faculty/grievances/update")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateGrievance(int ticketId, string newStatus, string? resolutionNotes)
        {
            var (success, message) = await _grievanceService.UpdateStatusAsync(ticketId, new UpdateGrievanceStatusDto
            {
                NewStatus = newStatus,
                ChangedByUserId = CurrentUserId,
                ResolutionNotes = resolutionNotes,
                ActionComment = $"Updated by Faculty ({User.Identity?.Name})"
            });

            TempData[success ? "Success" : "Error"] = message;
            return RedirectToAction(nameof(Grievances));
        }
    }
}
