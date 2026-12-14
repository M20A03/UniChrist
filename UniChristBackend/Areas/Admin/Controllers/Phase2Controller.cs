using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UniChristBackend.Services;
namespace UniChristBackend.Areas.Admin.Controllers;
[Area("Admin"),Authorize(Roles="ADMIN")]
[ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
public sealed class Phase2Controller(CampusWorkflowService workflows):Controller
{
    private int Actor=>int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier),out var id)?id:0;
    [HttpGet("/admin/campus-workflows")]
    public async Task<IActionResult> Index(CancellationToken ct)=>View(await workflows.AdminAsync(ct));
    [HttpPost("/admin/campus-workflows/offering"),ValidateAntiForgeryToken]
    public async Task<IActionResult> Offering(string kind,string title,string description,decimal price,int capacity,CancellationToken ct)=>Result(ModelState.IsValid&&await workflows.AddOfferingAsync(kind,title,description,price,capacity,ct));
    [HttpPost("/admin/campus-workflows/close"),ValidateAntiForgeryToken]
    public async Task<IActionResult> Close(int id,CancellationToken ct)=>Result(await workflows.CloseOfferingAsync(id,ct));
    [HttpPost("/admin/campus-workflows/review"),ValidateAntiForgeryToken]
    public async Task<IActionResult> Review(string type,int id,bool approve,CancellationToken ct)=>Result(type switch {
        "RESERVATION"=>await workflows.ReviewReservationAsync(Actor,id,approve,ct),
        "REPORT"=>await workflows.ModerateReportAsync(id,approve,ct),
        "CLAIM"=>await workflows.ReviewClaimAsync(Actor,id,approve,ct),_=>false});
    [HttpPost("/admin/campus-workflows/library"),ValidateAntiForgeryToken]
    public async Task<IActionResult> Library(int id,string action,DateOnly? due,CancellationToken ct)=>Result(ModelState.IsValid&&await workflows.ReviewLibraryAsync(Actor,id,action,due,ct));
    private IActionResult Result(bool ok){TempData[ok?"Success":"Error"]=ok?"Project record updated.":"Invalid request or concurrent change. Refresh before retrying.";return RedirectToAction(nameof(Index));}
}
