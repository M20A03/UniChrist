using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UniChristBackend.Services;
namespace UniChristBackend.Controllers;
[Authorize(Roles="MEDICAL_STAFF")]
[ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
public sealed class MedicalDeskController(CampusWorkflowService workflows):Controller
{
    [HttpGet("/medical/requests")]
    public async Task<IActionResult> Index(CancellationToken ct)=>View(await workflows.MedicalQueueAsync(ct));
    [HttpPost("/medical/requests"),ValidateAntiForgeryToken]
    public async Task<IActionResult> Review(int id,bool approve,CancellationToken ct)
    {
        if(!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier),out var actor))return Unauthorized();
        var ok=ModelState.IsValid&&await workflows.ReviewMedicalAsync(actor,id,approve,ct);TempData[ok?"Success":"Error"]=ok?"Request reviewed.":"Request no longer available.";return RedirectToAction(nameof(Index));
    }
}
