using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Mvc;
using UniChristBackend.Services;
namespace UniChristBackend.Controllers;

[Authorize,ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
public sealed class NotificationsController(LiveWorkspaceService live):Controller
{
    private int Actor=>int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier),out var id)?id:0;
    private string Role=>User.FindFirstValue(ClaimTypes.Role)??"";
    [HttpGet("/notifications")]
    public async Task<IActionResult> Index(long before=0,CancellationToken ct=default)
    {
        if(Actor<=0)return Unauthorized();
        ViewBag.Before=before;
        return View(await live.ReadAsync(Actor,Role,before,ct));
    }
    [HttpGet("/notifications/feed")]
    public async Task<IActionResult> Feed(CancellationToken ct)
    {
        if(Actor<=0)return Unauthorized();
        return Json(await live.ReadAsync(Actor,Role,0,ct));
    }
    [HttpPost("/notifications/read"),ValidateAntiForgeryToken]
    public async Task<IActionResult> Read(long id,CancellationToken ct)
    {
        if(Actor<=0)return Unauthorized();
        if(!ModelState.IsValid||id<=0||!await live.MarkReadAsync(Actor,id,ct))return NotFound();
        return RedirectToAction(nameof(Index));
    }
    [HttpPost("/notifications/read-through"),ValidateAntiForgeryToken]
    public async Task<IActionResult> ReadThrough(long through,CancellationToken ct)
    {
        if(Actor<=0)return Unauthorized();
        if(!ModelState.IsValid||through<=0)return BadRequest();
        await live.MarkThroughAsync(Actor,through,ct);
        return RedirectToAction(nameof(Index));
    }
}
[ApiController,Authorize(AuthenticationSchemes=BearerTokenDefaults.AuthenticationScheme)]
[ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
[Route("api/notifications")]
public sealed class NotificationsApiController(LiveWorkspaceService live):ControllerBase
{
    private int Actor=>int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier),out var id)?id:0;
    [HttpGet]
    public async Task<IActionResult> Feed(long before=0,CancellationToken ct=default)
    {
        if(Actor<=0)return Unauthorized();
        return Ok(await live.ReadAsync(Actor,User.FindFirstValue(ClaimTypes.Role)??"",before,ct));
    }
    [HttpPost("{id:long}/read")]
    public async Task<IActionResult> Read(long id,CancellationToken ct)
    {
        if(Actor<=0)return Unauthorized();
        if(id<=0||!await live.MarkReadAsync(Actor,id,ct))return NotFound();
        return NoContent();
    }
}
