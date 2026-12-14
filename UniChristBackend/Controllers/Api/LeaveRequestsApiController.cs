using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniChristBackend.Data;
using UniChristBackend.Services;

namespace UniChristBackend.Controllers.Api;

[ApiController]
[Route("api/leave-requests")]
[Authorize(AuthenticationSchemes = BearerTokenDefaults.AuthenticationScheme)]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class LeaveRequestsApiController(LeaveRequestService leave, UniChristDbContext db) : ControllerBase
{
    private int Actor => int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;
    private Task<bool> ActiveAsync(CancellationToken ct) => db.Users.AnyAsync(u => u.UserId == Actor && u.IsActive, ct);

    [HttpGet("mine")]
    [Authorize(Roles = "STUDENT")]
    public async Task<IActionResult> Mine(CancellationToken ct)
    {
        if (Actor <= 0 || !await ActiveAsync(ct)) return Unauthorized();
        return Ok(await leave.MineAsync(Actor, ct));
    }

    [HttpPost]
    [Authorize(Roles = "STUDENT")]
    public async Task<IActionResult> Submit([FromBody] LeaveSubmission input, CancellationToken ct)
    {
        if (Actor <= 0 || !await ActiveAsync(ct)) return Unauthorized();
        var (ok, message) = await leave.SubmitAsync(Actor, input.FormType, input.AbsenceDate, input.Reason, ct);
        return ok ? Ok(new { success = true, message }) : BadRequest(new { success = false, message });
    }

    [HttpGet("review-queue")]
    [Authorize(Roles = "FACULTY,HOD,ADMIN")]
    public async Task<IActionResult> ReviewQueue(CancellationToken ct)
    {
        if (Actor <= 0 || !await ActiveAsync(ct)) return Unauthorized();
        return Ok(await leave.ReviewQueueAsync(Actor, User.IsInRole("ADMIN"), ct));
    }

    [HttpPost("{requestId:int}/review")]
    [Authorize(Roles = "FACULTY,HOD,ADMIN")]
    public async Task<IActionResult> Review(int requestId, [FromBody] LeaveDecision input, CancellationToken ct)
    {
        if (Actor <= 0 || !await ActiveAsync(ct)) return Unauthorized();
        var (ok, message) = await leave.ReviewAsync(Actor, User.IsInRole("ADMIN"), requestId, input.Decision, input.Note, ct);
        return ok ? Ok(new { success = true, message }) : BadRequest(new { success = false, message });
    }

    public sealed record LeaveSubmission(string? FormType, DateOnly? AbsenceDate, string? Reason);
    public sealed record LeaveDecision(string? Decision, string? Note);
}
