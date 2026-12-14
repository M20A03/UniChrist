using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UniChristBackend.Services;
namespace UniChristBackend.Controllers;
[Authorize(Roles="STUDENT,PRINT_STAFF")]
[ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
public sealed class ProjectPrintController(ProjectDocumentService documents):Controller
{
    private int Actor=>int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier),out var id)?id:0;
    [HttpGet("/student/printing"),Authorize(Roles="STUDENT")]
    public async Task<IActionResult> Student(CancellationToken ct){ViewBag.Enabled=documents.PrintingEnabled;return View(await documents.MineAsync(Actor,ct));}
    [HttpPost("/student/printing"),Authorize(Roles="STUDENT"),ValidateAntiForgeryToken,RequestSizeLimit(3*1024*1024),RequestFormLimits(MultipartBodyLengthLimit=2*1024*1024)]
    public async Task<IActionResult> Submit(IFormFile? file,int pages,int copies,string mode,string binding,CancellationToken ct)=>Result(ModelState.IsValid&&await documents.SubmitAsync(Actor,file,pages,copies,mode,binding,ct),"/student/printing");
    [HttpGet("/printing/desk"),Authorize(Roles="PRINT_STAFF")]
    public async Task<IActionResult> Desk(CancellationToken ct)=>View(await documents.QueueAsync(ct));
    [HttpGet("/printing/document/{id:int}")]
    public async Task<IActionResult> Download(int id,CancellationToken ct)
    {
        var bytes=await documents.DownloadAsync(Actor,User.IsInRole("PRINT_STAFF"),id,ct);if(bytes==null)return NotFound();
        Response.Headers["X-Content-Type-Options"]="nosniff";return File(bytes,"application/octet-stream",$"project-print-{id}.pdf");
    }
    [HttpPost("/printing/review"),Authorize(Roles="PRINT_STAFF"),ValidateAntiForgeryToken]
    public async Task<IActionResult> Review(int id,string action,int? verifiedPages,decimal? quote,CancellationToken ct)=>Result(ModelState.IsValid&&await documents.ReviewAsync(Actor,id,action,verifiedPages,quote,true,ct),"/printing/desk");
    [HttpPost("/printing/student-action"),Authorize(Roles="STUDENT"),ValidateAntiForgeryToken]
    public async Task<IActionResult> StudentAction(int id,string action,CancellationToken ct)=>Result(await documents.ReviewAsync(Actor,id,action,null,null,false,ct),"/student/printing");
    [HttpPost("/printing/cleanup"),Authorize(Roles="PRINT_STAFF"),ValidateAntiForgeryToken]
    public async Task<IActionResult> Cleanup(CancellationToken ct){await documents.CleanupAsync(ct);return Result(true,"/printing/desk");}
    private IActionResult Result(bool ok,string url){TempData[ok?"Success":"Error"]=ok?"Project record saved.":"Request could not be saved. Check availability and input.";return LocalRedirect(url);}
}
