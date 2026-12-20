using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UniChristBackend.Services;
namespace UniChristBackend.Areas.Student.Controllers;

[Area("Student"), Authorize(Roles="STUDENT")]
[ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
public sealed class Phase2Controller(CampusWorkflowService workflows, AcademicRecordsService academic) : Controller
{
    private int Actor => int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier),out var id)?id:0;
    private IActionResult Result(bool ok,string path){TempData[ok?"Success":"Error"]=ok?"Project record saved.":"Request could not be saved. Check availability and input, then refresh.";return LocalRedirect(path);}
    [HttpGet("/student/bookstore")]
    public async Task<IActionResult> Bookstore(CancellationToken ct)=>View("Catalogue",await workflows.CatalogueAsync(Actor,"STORE",ct));
    [HttpGet("/student/registrations/{kind}")]
    public async Task<IActionResult> Registrations(string kind,CancellationToken ct)
    {
        var type=kind.ToUpperInvariant();if(type is not ("EVENT" or "CLUB"))return NotFound();
        return View("Catalogue",await workflows.CatalogueAsync(Actor,type,ct));
    }
    [HttpPost("/student/reservations"),ValidateAntiForgeryToken]
    public async Task<IActionResult> Reserve(string kind,int offeringId,CancellationToken ct)
    {
        if(!CampusWorkflowService.ValidKind(kind))return BadRequest();
        return Result(ModelState.IsValid&&await workflows.ReserveAsync(Actor,kind,offeringId,ct),kind=="STORE"?"/student/bookstore":"/student/registrations/"+kind.ToLowerInvariant());
    }
    [HttpGet("/student/medical")]
    public async Task<IActionResult> Medical(CancellationToken ct)=>View(await workflows.MedicalMineAsync(Actor,ct));
    [HttpPost("/student/medical"),ValidateAntiForgeryToken]
    public async Task<IActionResult> Medical(DateOnly date,string slot,CancellationToken ct)=>Result(ModelState.IsValid&&await workflows.MedicalAsync(Actor,date,slot,ct),"/student/medical");
    [HttpGet("/student/lostfound")]
    public async Task<IActionResult> LostFound(CancellationToken ct)=>View(await workflows.LostAsync(Actor,ct));
    [HttpPost("/student/lostfound/report"),ValidateAntiForgeryToken]
    public async Task<IActionResult> Report(string kind,string title,string location,CancellationToken ct)=>Result(ModelState.IsValid&&await workflows.ReportAsync(Actor,kind,title,location,ct),"/student/lostfound");
    [HttpPost("/student/lostfound/claim"),ValidateAntiForgeryToken]
    public async Task<IActionResult> Claim(int reportId,string evidence,CancellationToken ct)=>Result(ModelState.IsValid&&await workflows.ClaimAsync(Actor,reportId,evidence,ct),"/student/lostfound");
    [HttpPost("/student/library/reserve"),ValidateAntiForgeryToken]
    public async Task<IActionResult> Library(int bookId,CancellationToken ct)=>Result(ModelState.IsValid&&await workflows.LibraryAsync(Actor,bookId,ct),"/student/library");
    [HttpPost("/student/library/cancel"),ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelLibrary(int id,CancellationToken ct)=>Result(ModelState.IsValid&&await workflows.CancelLibraryAsync(Actor,id,ct),"/student/library");
    [HttpPost("/student/library/renew"),ValidateAntiForgeryToken]
    public async Task<IActionResult> RenewLibrary(int id,CancellationToken ct)=>Result(ModelState.IsValid&&await workflows.RenewLibraryAsync(Actor,id,ct),"/student/library");
    [HttpGet("/student/attendance")]
    public async Task<IActionResult> Attendance(CancellationToken ct)=>View(await academic.MineAsync(Actor,ct));
    [HttpGet("/student/marks")]
    public async Task<IActionResult> Marks(CancellationToken ct)=>View(await academic.MineAsync(Actor,ct));

    [HttpGet("/student/academic/records")]
    public async Task<IActionResult> AcademicSnapshot(CancellationToken ct)
    {
        if (Actor <= 0) return Unauthorized();
        var snapshot = await academic.SnapshotAsync(Actor, ct);
        return Json(new
        {
            attendance = snapshot.Attendance.Select(x => new
            {
                id = x.Id,
                date = x.SessionDate.ToString("dd MMM yyyy"),
                course = x.Schedule?.CourseCode ?? "Course",
                period = x.Schedule?.PeriodNumber,
                present = x.Present,
                updatedAt = x.UpdatedAt
            }),
            scores = snapshot.Scores.Select(x => new
            {
                id = x.Id,
                course = x.CourseCode,
                term = x.Term,
                assessment = x.Assessment,
                score = x.Score,
                maximum = x.Maximum,
                updatedAt = x.UpdatedAt
            }),
            summary = new
            {
                total = snapshot.AttendanceTotal,
                present = snapshot.AttendancePresent,
                percentage = snapshot.AttendanceTotal == 0 ? (decimal?)null : Math.Round(100m * snapshot.AttendancePresent / snapshot.AttendanceTotal, 1)
            }
        });
    }
}
