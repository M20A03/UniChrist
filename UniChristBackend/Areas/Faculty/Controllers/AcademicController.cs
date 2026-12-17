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
    [HttpGet("/faculty/resources")]
    public async Task<IActionResult> Resources([FromServices] ProjectDocumentService docs,CancellationToken ct)=>View(await docs.FacultyResourcesAsync(Actor,ct));
    [HttpPost("/faculty/resources"),ValidateAntiForgeryToken]
    public async Task<IActionResult> Publish(int scheduleId,string title,string kind,string url,[FromServices] ProjectDocumentService docs,CancellationToken ct)
    {
        var ok=ModelState.IsValid&&await docs.PublishAsync(Actor,scheduleId,title,kind,url,ct);TempData[ok?"Success":"Error"]=ok?"Resource published.":"Invalid resource or assignment.";return RedirectToAction(nameof(Resources));
    }
    [HttpPost("/faculty/resources/withdraw"),ValidateAntiForgeryToken]
    public async Task<IActionResult> Withdraw(int id,[FromServices] ProjectDocumentService docs,CancellationToken ct)
    {var ok=await docs.WithdrawAsync(Actor,id,ct);TempData[ok?"Success":"Error"]=ok?"Resource withdrawn.":"Resource not found.";return RedirectToAction(nameof(Resources));}
    [HttpGet("/faculty/attendance")]
    public async Task<IActionResult> Attendance(int? scheduleId,CancellationToken ct){ViewBag.IsMarks=false;return View("Records",await records.WorkspaceAsync(Actor,scheduleId,ct));}
    [HttpGet("/faculty/marks")]
    public async Task<IActionResult> Marks(int? scheduleId,CancellationToken ct){ViewBag.IsMarks=true;return View("Records",await records.WorkspaceAsync(Actor,scheduleId,ct));}
    [HttpPost("/faculty/attendance/batch"),ValidateAntiForgeryToken]
    public async Task<IActionResult> AttendanceBatch(int scheduleId,DateOnly date,int[]? presentStudentIds,CancellationToken ct)
    {
        var ok=ModelState.IsValid&&await records.AttendanceBatchAsync(Actor,scheduleId,date,presentStudentIds??Array.Empty<int>(),ct);
        TempData[ok?"Success":"Error"]=ok?"Class attendance saved in one transaction.":"No changes saved. Check the date and assigned class; use individual forms to correct a session that already has records." ;
        return LocalRedirect("/faculty/attendance?scheduleId="+scheduleId);
    }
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
