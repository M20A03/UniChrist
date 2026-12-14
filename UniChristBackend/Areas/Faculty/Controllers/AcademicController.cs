using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UniChristBackend.Services;
namespace UniChristBackend.Areas.Faculty.Controllers;
[Area("Faculty"),Authorize(Roles="FACULTY,HOD")]
[ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
public sealed class AcademicController(AcademicRecordsService records):Controller
{
    private int Actor=>int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier),out var id)?id:0;
    [HttpGet("/faculty/attendance")]
    public async Task<IActionResult> Attendance(int? scheduleId,CancellationToken ct){ViewBag.IsMarks=false;return View("Records",await records.WorkspaceAsync(Actor,scheduleId,ct));}
    [HttpGet("/faculty/marks")]
    public async Task<IActionResult> Marks(int? scheduleId,CancellationToken ct){ViewBag.IsMarks=true;return View("Records",await records.WorkspaceAsync(Actor,scheduleId,ct));}
    [HttpPost("/faculty/attendance"),ValidateAntiForgeryToken]
    public async Task<IActionResult> Attendance(int scheduleId,int studentId,DateOnly date,bool present,CancellationToken ct)
    {
        var ok=ModelState.IsValid&&await records.AttendanceAsync(Actor,scheduleId,studentId,date,present,ct);TempData[ok?"Success":"Error"]=ok?"Attendance saved.":"Invalid date, student, schedule or concurrent change.";return LocalRedirect("/faculty/attendance?scheduleId="+scheduleId);
    }
    [HttpPost("/faculty/marks"),ValidateAntiForgeryToken]
    public async Task<IActionResult> Marks(int scheduleId,int studentId,string term,string assessment,decimal score,decimal maximum,CancellationToken ct)
    {
        var ok=ModelState.IsValid&&await records.ScoreAsync(Actor,scheduleId,studentId,term,assessment,score,maximum,ct);TempData[ok?"Success":"Error"]=ok?"Assessment saved.":"Invalid assessment, scope, score or concurrent change.";return LocalRedirect("/faculty/marks?scheduleId="+scheduleId);
    }
}
