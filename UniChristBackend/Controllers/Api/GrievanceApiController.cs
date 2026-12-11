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

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetGrievances([FromQuery] string? status = null, [FromQuery] int? studentId = null)
        {
            var list = await _grievanceService.GetGrievancesAsync(status, studentId);
            return Ok(list);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateGrievance([FromBody] CreateGrievanceDto request)
        {
            var (success, ticketId, message) = await _grievanceService.LodgeGrievanceAsync(request);
            if (!success) return BadRequest(new { message });
            return Ok(new { success = true, ticketId, message });
        }

        [Authorize(Roles = "FACULTY,HOD,ADMIN")]
        [HttpPost("{ticketId}/update-status")]
        public async Task<IActionResult> UpdateStatus(int ticketId, [FromBody] UpdateGrievanceStatusDto request)
        {
            var (success, message) = await _grievanceService.UpdateStatusAsync(ticketId, request);
            if (!success) return NotFound(new { message });
            return Ok(new { success = true, message });
        }

        [Authorize(Roles = "HOD,ADMIN")]
        [HttpPost("escalate-overdue")]
        public async Task<IActionResult> EscalateOverdue()
        {
            var count = await _grievanceService.RunOverdueEscalationCursorAsync();
            return Ok(new { success = true, escalatedCount = count });
        }
    }
}
