using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniChristBackend.Data;
using UniChristBackend.Models;
using UniChristBackend.Services;

namespace UniChristBackend.Areas.HOD.Controllers
{
    [Area("HOD")]
    [Authorize(Roles = "HOD,ADMIN")]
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

        [HttpGet("/hod/dashboard")]
        public async Task<IActionResult> Index()
        {
            try
            {
                ViewBag.FacultyCount = await _context.Faculties.CountAsync();
                ViewBag.StudentCount = await _context.Students.CountAsync();
                ViewBag.PendingGrievances = (await _grievanceService.GetGrievancesAsync(reviewerId: User.IsInRole("ADMIN") ? null : CurrentUserId)).Count(g => g.Status == "PENDING" || g.Status == "IN_PROGRESS");
                ViewBag.LiveFaculty = await _facultyService.GetLiveFacultyLocationsAsync();
            }
            catch (Exception) when (_env.IsDevelopment())
            {
                ViewBag.DbOfflinePreview = true;
                ViewBag.FacultyCount = 0;
                ViewBag.StudentCount = 0;
                ViewBag.PendingGrievances = 0;
                ViewBag.LiveFaculty = new List<FacultyLiveLocationDto>();
            }
            return View();
        }

        [HttpGet("/hod/faculty")]
        public async Task<IActionResult> Faculty()
        {
            try
            {
                var faculties = await _context.Faculties
                    .Include(f => f.User)
                    .Include(f => f.Department)
                    .Include(f => f.CabinRoom).ThenInclude(r => r!.Block)
                    .Include(f => f.Timetables)
                    .ToListAsync();
                return View(faculties);
            }
            catch (Exception) when (_env.IsDevelopment())
            {
                ViewBag.DbOfflinePreview = true;
                return View(new List<UniChristBackend.Models.Faculty>());
            }
        }

        [HttpGet("/hod/approvals")]
        public async Task<IActionResult> Approvals()
        {
            try
            {
                var grievances = await _grievanceService.GetGrievancesAsync(reviewerId: User.IsInRole("ADMIN") ? null : CurrentUserId);
                return View(grievances);
            }
            catch (Exception) when (_env.IsDevelopment())
            {
                ViewBag.DbOfflinePreview = true;
                return View(new List<Grievance>());
            }
        }

        [HttpPost("/hod/approvals/escalate")]
        [Authorize(Roles = "ADMIN")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RunEscalationCursor()
        {
            var count = await _grievanceService.RunOverdueEscalationCursorAsync();
            TempData["Success"] = $"Executed sp_EscalateOverdueGrievancesCursor: {count} overdue grievance(s) escalated to HIGH priority.";
            return RedirectToAction(nameof(Approvals));
        }

        [HttpPost("/hod/approvals/update")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateGrievance(int ticketId, string newStatus, string? resolutionNotes)
        {
            var (success, message) = await _grievanceService.UpdateStatusAsync(ticketId, new UpdateGrievanceStatusDto
            {
                NewStatus = newStatus,
                ChangedByUserId = CurrentUserId,
                ResolutionNotes = resolutionNotes,
                ActionComment = $"HOD Action by {User.Identity?.Name}"
            }, reviewerId: User.IsInRole("ADMIN") ? null : CurrentUserId);

            TempData[success ? "Success" : "Error"] = message;
            return RedirectToAction(nameof(Approvals));
        }

        [HttpGet("/hod/analytics")]
        public IActionResult Analytics() => View();
    }
}
