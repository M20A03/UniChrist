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
        private readonly IWebHostEnvironment _env;

        public DashboardController(
            UniChristDbContext context,
            IFacultyLocationService facultyService,
            IGrievanceService grievanceService,
            IWebHostEnvironment env)
        {
            _context = context;
            _facultyService = facultyService;
            _grievanceService = grievanceService;
            _env = env;
        }

        private int CurrentUserId => int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;

        [HttpGet("/faculty/dashboard")]
        public async Task<IActionResult> Index()
        {
            try
            {
                ViewBag.Timetable = await _facultyService.GetFacultyTimetableAsync(CurrentUserId);
                ViewBag.LiveLocations = await _facultyService.GetLiveFacultyLocationsAsync();
                ViewBag.OpenGrievances = await _grievanceService.GetGrievancesAsync(status: "IN_PROGRESS", reviewerId: User.IsInRole("ADMIN") ? null : CurrentUserId);
            }
            catch (Exception) when (_env.IsDevelopment())
            {
                ViewBag.DbOfflinePreview = true;
                ViewBag.Timetable = new List<FacultyTimetable>();
                ViewBag.LiveLocations = new List<FacultyLiveLocationDto>();
                ViewBag.OpenGrievances = new List<Grievance>();
            }
            return View();
        }

        [HttpGet("/faculty/timetable")]
        public async Task<IActionResult> Timetable()
        {
            try
            {
                var tt = await _facultyService.GetFacultyTimetableAsync(CurrentUserId);
                return View(tt);
            }
            catch (Exception) when (_env.IsDevelopment())
            {
                ViewBag.DbOfflinePreview = true;
                return View(new List<FacultyTimetable>());
            }
        }

        [HttpGet("/faculty/location")]
        public async Task<IActionResult> Location()
        {
            try
            {
                ViewBag.Rooms = await _context.CampusRooms.Include(r => r.Block).OrderBy(r => r.RoomNumber).ToListAsync();
                var live = await _facultyService.GetLiveFacultyLocationsAsync();
                return View(live);
            }
            catch (Exception) when (_env.IsDevelopment())
            {
                ViewBag.DbOfflinePreview = true;
                ViewBag.Rooms = new List<CampusRoom>();
                return View(new List<FacultyLiveLocationDto>());
            }
        }

        [HttpPost("/faculty/location/override")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetOverride(string statusType, int? assignedRoomId, string? notes, int durationMinutes = 60)
        {
            try
            {
                await _facultyService.AddOverrideAsync(new SimulateOverrideDto
            {
                FacultyId = CurrentUserId,
                StatusType = statusType,
                AssignedRoomId = assignedRoomId,
                Notes = notes,
                DurationMinutes = durationMinutes
                });
            }
            catch (ArgumentException ex) { TempData["Error"] = ex.Message; return RedirectToAction(nameof(Location)); }

            TempData["Success"] = $"Availability override ({statusType}) active for {durationMinutes} minutes.";
            return RedirectToAction(nameof(Location));
        }



        [HttpGet("/faculty/requests")]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public async Task<IActionResult> Requests([FromServices] LeaveRequestService leave, CancellationToken ct)
        {
            if (CurrentUserId <= 0) return Unauthorized();
            var rows = await leave.ReviewQueueAsync(CurrentUserId, User.IsInRole("ADMIN"), ct);
            if (Request.Query["fragment"] == "rows") return PartialView("_LeaveQueue", rows);
            return View(rows);
        }

        [HttpPost("/faculty/requests/review")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReviewRequest(int requestId, string? decision, string? note, [FromServices] LeaveRequestService leave, CancellationToken ct)
        {
            if (CurrentUserId <= 0) return Unauthorized();
            var (ok, message) = await leave.ReviewAsync(CurrentUserId, User.IsInRole("ADMIN"), requestId, decision, note, ct);
            TempData[ok ? "Success" : "Error"] = message;
            var state = Request.Query["review-state"].ToString();
            var kind = Request.Query["review-kind"].ToString();
            var filters = new Dictionary<string, string?>();
            if (state is "PENDING" or "APPROVED" or "REJECTED") filters["review-state"] = state;
            if (kind is "BLUE" or "YELLOW") filters["review-kind"] = kind;
            return LocalRedirect("/faculty/requests" + QueryString.Create(filters) + "#request-" + requestId);
        }

        [HttpGet("/faculty/grievances")]
        public async Task<IActionResult> Grievances()
        {
            try
            {
                var list = await _grievanceService.GetGrievancesAsync(reviewerId: User.IsInRole("ADMIN") ? null : CurrentUserId);
                return View(list);
            }
            catch (Exception) when (_env.IsDevelopment())
            {
                ViewBag.DbOfflinePreview = true;
                return View(new List<Grievance>());
            }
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
            }, reviewerId: User.IsInRole("ADMIN") ? null : CurrentUserId);

            TempData[success ? "Success" : "Error"] = message;
            return RedirectToAction(nameof(Grievances));
        }
    }
}
