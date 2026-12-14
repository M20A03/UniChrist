using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniChristBackend.Data;

namespace UniChristBackend.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class InfrastructureApiController(UniChristDbContext db) : ControllerBase
{
    [HttpGet("status")]
    public async Task<IActionResult> GetInfrastructureTelemetry(CancellationToken ct)
    {
        try
        {
            await db.Users.AsNoTracking().AnyAsync(ct);
            await db.LeaveRequests.AsNoTracking().AnyAsync(ct);
            return Ok(new { status = "ready", application = "ASP.NET Core", database = "MySQL", scope = "Database schema connectivity only" });
        }
        catch (Exception) when (!ct.IsCancellationRequested)
        {
            return StatusCode(503, new { status = "not_ready", scope = "Database schema connectivity only" });
        }
    }
}
