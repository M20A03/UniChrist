using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UniChristBackend.Models;
using UniChristBackend.Services;

namespace UniChristBackend.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    public class GrievanceApiController : ControllerBase
    {
        private readonly IGrievanceService _grievanceService;

        public GrievanceApiController(IGrievanceService grievanceService)
        {
            _grievanceService = grievanceService;
        }

        [Authorize(AuthenticationSchemes = BearerTokenDefaults.AuthenticationScheme)]
        [HttpGet]
                public async Task<IActionResult> GetGrievances([FromQuery] string? status = null, [FromQuery] int? studentId = null)
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var actor) || actor <= 0) return Unauthorized();
            if (!User.IsInRole("ADMIN")) { if (!User.IsInRole("STUDENT")) return Forbid(BearerTokenDefaults.AuthenticationScheme); studentId = actor; }
            var list = await _grievanceService.GetGrievancesAsync(status, studentId);
            return Ok(list);
        }

        [Authorize(AuthenticationSchemes = BearerTokenDefaults.AuthenticationScheme)]
        [HttpPost]
        public async Task<IActionResult> CreateGrievance([FromBody] CreateGrievanceDto request)
        {
            if (!User.IsInRole("STUDENT")) return Forbid(BearerTokenDefaults.AuthenticationScheme);
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var actor) || actor <= 0) return Unauthorized();
            request.StudentId = actor;
            var (success, ticketId, message) = await _grievanceService.LodgeGrievanceAsync(request);
            if (!success) return BadRequest(new { message });
            return Ok(new { success = true, ticketId, message });
        }

        [Authorize(AuthenticationSchemes = BearerTokenDefaults.AuthenticationScheme, Roles = "ADMIN")]
        [HttpPost("{ticketId}/update-status")]
        public async Task<IActionResult> UpdateStatus(int ticketId, [FromBody] UpdateGrievanceStatusDto request)
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var actor) || actor <= 0) return Unauthorized();
            request.ChangedByUserId = actor;
            var (success, message) = await _grievanceService.UpdateStatusAsync(ticketId, request);
            if (!success) return NotFound(new { message });
            return Ok(new { success = true, message });
        }

        [Authorize(AuthenticationSchemes = BearerTokenDefaults.AuthenticationScheme, Roles = "ADMIN")]
        [HttpPost("escalate-overdue")]
        public async Task<IActionResult> EscalateOverdue()
        {
            var count = await _grievanceService.RunOverdueEscalationCursorAsync();
            return Ok(new { success = true, escalatedCount = count });
        }
    }
}
