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
                var isAdmin=User.IsInRole("ADMIN");
                var scope = _context.Faculties.Where(f=>f.FacultyId==CurrentUserId).Select(f=>f.DeptId);
                ViewBag.FacultyCount = await _context.Faculties.CountAsync(f=>isAdmin||scope.Contains(f.DeptId));
                ViewBag.StudentCount = await _context.Students.CountAsync(s=>isAdmin||scope.Contains(s.DeptId));
                ViewBag.PendingGrievances = (await _grievanceService.GetGrievancesAsync(reviewerId: User.IsInRole("ADMIN") ? null : CurrentUserId)).Count(g => g.Status == "PENDING" || g.Status == "IN_PROGRESS");
                var facultyIds=await _context.Faculties.Where(f=>isAdmin||scope.Contains(f.DeptId)).Select(f=>f.FacultyId).ToListAsync();
                ViewBag.LiveFaculty = (await _facultyService.GetLiveFacultyLocationsAsync()).Where(f=>facultyIds.Contains(f.FacultyId)).ToList();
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
                var isAdmin=User.IsInRole("ADMIN");
                var deptScope = _context.Faculties.Where(f=>f.FacultyId==CurrentUserId).Select(f=>f.DeptId);
                var faculties = await _context.Faculties.AsNoTracking()
                    .Where(f=>isAdmin||deptScope.Contains(f.DeptId))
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
            TempData["Success"] = $"Escalated {count} overdue grievance(s) to HIGH priority.";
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
        public async Task<IActionResult> Analytics([FromServices] LeaveRequestService leave,CancellationToken ct)
        {
            var admin=User.IsInRole("ADMIN");
            var departments=_context.Faculties.Where(f=>f.FacultyId==CurrentUserId&&f.User!.IsActive).Select(f=>f.DeptId);
            var students=_context.Students.AsNoTracking().Where(s=>admin||departments.Contains(s.DeptId));
            var ids=students.Select(s=>s.StudentId);
            var attendance=await _context.AttendanceEntries.AsNoTracking().Where(x=>ids.Contains(x.StudentId))
                .GroupBy(x=>x.Schedule!.CourseCode).Select(g=>new DepartmentAttendance(g.Key,g.Count(),g.Count(x=>x.Present))).ToListAsync(ct);
            var scores=await _context.AssessmentScores.AsNoTracking().Where(x=>ids.Contains(x.StudentId))
                .GroupBy(x=>new{x.CourseCode,x.Term}).Select(g=>new DepartmentScore(g.Key.CourseCode,g.Key.Term,g.Count(),g.Sum(x=>x.Score),g.Sum(x=>x.Maximum))).ToListAsync(ct);
            var roster=await students.OrderBy(s=>s.User!.RegisterNumber).Select(s=>new DepartmentStudent(s.User!.RegisterNumber,s.User.FullName,s.Department!.DeptName,s.ClassSection,s.Semester,s.User.IsActive)).Take(300).ToListAsync(ct);
            return View(new DepartmentAnalytics(roster,attendance,scores,await leave.ReviewQueueAsync(CurrentUserId,admin,ct)));
        }

        [HttpPost("/hod/analytics/review"),ValidateAntiForgeryToken]
        public async Task<IActionResult> ReviewLeave(int requestId,string? decision,string? note,[FromServices] LeaveRequestService leave,CancellationToken ct)
        {
            if(!ModelState.IsValid)return BadRequest();
            var result=await leave.ReviewAsync(CurrentUserId,User.IsInRole("ADMIN"),requestId,decision,note,ct);
            TempData[result.Success?"Success":"Error"]=result.Message;
            return RedirectToAction(nameof(Analytics));
        }
    }
}
