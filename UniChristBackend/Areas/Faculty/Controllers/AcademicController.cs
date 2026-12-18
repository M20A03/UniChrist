using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UniChristBackend.Services;
using UniChristBackend.Models;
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
    public async Task<IActionResult> Attendance(int? scheduleId, DateOnly? date, CancellationToken ct)
    {
        ViewBag.IsMarks = false;
        ViewBag.AttendanceSessionDate = date?.ToString("yyyy-MM-dd") ?? "";
        return View("Records", await records.WorkspaceAsync(Actor, scheduleId, date, ct));
    }
    [HttpGet("/faculty/marks")]
    public async Task<IActionResult> Marks(int? scheduleId, string? term, string? assessment, decimal? maximum, CancellationToken ct)
    {
        ViewBag.IsMarks = true;
        var termValue = term?.Trim().ToUpperInvariant() ?? "";
        var assessmentValue = assessment?.Trim().ToUpperInvariant() ?? "";
        var workspace = await records.WorkspaceAsync(Actor, scheduleId, null, termValue, assessmentValue, ct);
        var savedMaximum = workspace.Scores.FirstOrDefault()?.Maximum;
        ViewBag.MarkTerm = termValue;
        ViewBag.MarkAssessment = assessmentValue;
        ViewBag.MarkMaximum = maximum.HasValue
            ? maximum.Value.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture)
            : (!string.IsNullOrWhiteSpace(termValue) && !string.IsNullOrWhiteSpace(assessmentValue) && savedMaximum.HasValue
                ? savedMaximum.Value.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture)
                : "");
        return View("Records", workspace);
    }
    [HttpPost("/faculty/attendance/batch"), ValidateAntiForgeryToken]
    public async Task<IActionResult> AttendanceBatch(int scheduleId, DateOnly date, List<AttendanceBatchEntryInput>? entries, CancellationToken ct)
    {
        var ok = ModelState.IsValid && entries != null &&
            await records.AttendanceBatchAsync(Actor, scheduleId, date, entries, ct);
        if (ok)
        {
            TempData["Success"] = "Attendance updated for the selected class session.";
            return LocalRedirect($"/faculty/attendance?scheduleId={scheduleId}&date={date:yyyy-MM-dd}");
        }

        ViewBag.IsMarks = false;
        ViewBag.AttendanceSessionDate = date.ToString("yyyy-MM-dd");
        ViewBag.SubmittedAttendanceEntries = entries ?? [];
        ViewBag.AttendanceError = "We couldn't save the register. Your selections are still here; review them and try again.";
        return View("Records", await records.WorkspaceAsync(Actor, scheduleId, date, ct));
    }
    [HttpPost("/faculty/attendance"),ValidateAntiForgeryToken]
    public async Task<IActionResult> Attendance(int scheduleId,int studentId,DateOnly date,bool present,CancellationToken ct)
    {
        var ok=ModelState.IsValid&&await records.AttendanceAsync(Actor,scheduleId,studentId,date,present,ct);TempData[ok?"Success":"Error"]=ok?"Attendance saved.":"Invalid date, student, schedule or concurrent change.";return LocalRedirect("/faculty/attendance?scheduleId="+scheduleId+"&date="+date.ToString("yyyy-MM-dd"));
    }
    [HttpPost("/faculty/marks/batch"), ValidateAntiForgeryToken]
    public async Task<IActionResult> MarksBatch(int scheduleId, string? term, string? assessment, decimal maximum, List<AssessmentBatchEntryInput>? entries, CancellationToken ct)
    {
        var termValue = term?.Trim().ToUpperInvariant() ?? "";
        var assessmentValue = assessment?.Trim().ToUpperInvariant() ?? "";
        var ok = ModelState.IsValid && entries != null &&
            await records.ScoresBatchAsync(Actor, scheduleId, termValue, assessmentValue, maximum, entries, ct);
        if (ok)
        {
            TempData["Success"] = "Scores saved. Students can see the updated results immediately.";
            return LocalRedirect($"/faculty/marks?scheduleId={scheduleId}&term={Uri.EscapeDataString(termValue)}&assessment={Uri.EscapeDataString(assessmentValue)}&maximum={maximum.ToString(System.Globalization.CultureInfo.InvariantCulture)}");
        }

        ViewBag.IsMarks = true;
        ViewBag.MarkTerm = termValue;
        ViewBag.MarkAssessment = assessmentValue;
        ViewBag.MarkMaximum = maximum.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);
        ViewBag.SubmittedScoreEntries = entries ?? [];
        ViewBag.MarksError = "We couldn't save the assessment register. Check the scores and maximum, then try again. Your entries are still here.";
        return View("Records", await records.WorkspaceAsync(Actor, scheduleId, null, termValue, assessmentValue, ct));
    }

    [HttpPost("/faculty/marks"),ValidateAntiForgeryToken]
    public async Task<IActionResult> Marks(int scheduleId,int studentId,string term,string assessment,decimal score,decimal maximum,CancellationToken ct)
    {
        var ok=ModelState.IsValid&&await records.ScoreAsync(Actor,scheduleId,studentId,term,assessment,score,maximum,ct);TempData[ok?"Success":"Error"]=ok?"Assessment saved.":"Invalid assessment, scope, score or concurrent change.";return LocalRedirect("/faculty/marks?scheduleId="+scheduleId);
    }
}
