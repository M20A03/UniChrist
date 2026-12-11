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

        [HttpGet("/hod/dashboard")]
        [HttpGet("/HOD/Dashboard")]
        public async Task<IActionResult> Index()
        {
            ViewBag.FacultyCount = await _context.Faculties.CountAsync();
            ViewBag.StudentCount = await _context.Students.CountAsync();
            ViewBag.PendingGrievances = await _context.Grievances.CountAsync(g => g.Status == "PENDING" || g.Status == "IN_PROGRESS");
            ViewBag.LiveFaculty = await _facultyService.GetLiveFacultyLocationsAsync();
            return View();
        }

        [HttpGet("/hod/faculty")]
        public async Task<IActionResult> Faculty()
        {
            var faculties = await _context.Faculties
                .Include(f => f.User)
                .Include(f => f.Department)
                .Include(f => f.CabinRoom).ThenInclude(r => r!.Block)
                .Include(f => f.Timetables)
                .ToListAsync();
            return View(faculties);
        }

        [HttpGet("/hod/approvals")]
        public async Task<IActionResult> Approvals()
        {
            var grievances = await _grievanceService.GetGrievancesAsync();
            return View(grievances);
        }

        [HttpPost("/hod/approvals/escalate")]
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
            });

            TempData[success ? "Success" : "Error"] = message;
            return RedirectToAction(nameof(Approvals));
        }

        [HttpGet("/hod/analytics")]
        public IActionResult Analytics() => View();
    }
}
