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
    public class ParkingApiController : ControllerBase
    {
        private readonly IParkingService _parkingService;

        public ParkingApiController(IParkingService parkingService)
        {
            _parkingService = parkingService;
        }

        [HttpGet("slots")]
        public async Task<IActionResult> GetSlots()
        {
            var slots = await _parkingService.GetSlotsAsync();
            var total = slots.Count;
            var occupied = slots.Count(s => s.IsOccupied);
            var available = total - occupied;

            return Ok(new
            {
                totalSlots = total,
                occupiedSlots = occupied,
                availableSlots = available,
                slots = slots.Select(s => new { s.SlotId, s.BlockId, s.SlotCode, s.VehicleType, s.IsEvCharging, s.IsOccupied })
            });
        }

        [Authorize(AuthenticationSchemes = BearerTokenDefaults.AuthenticationScheme, Roles = "SECURITY_STAFF,ADMIN")]
        [HttpGet("logs")]
        public async Task<IActionResult> GetLogs()
        {
            var logs = await _parkingService.GetRecentLogsAsync();
            return Ok(logs);
        }

        [Authorize(AuthenticationSchemes = BearerTokenDefaults.AuthenticationScheme, Roles = "SECURITY_STAFF,ADMIN")]
        [HttpPost("toggle")]
        public async Task<IActionResult> ToggleSlot([FromBody] ToggleParkingSlotDto request)
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var actor) || actor <= 0) return Unauthorized();
            request.UserId = actor;
            var (success, message, slot) = await _parkingService.ToggleSlotAsync(request);
            if (!success || slot == null)
            {
                return NotFound(new { message });
            }

            return Ok(new
            {
                success = true,
                slotId = slot.SlotId,
                slotCode = slot.SlotCode,
                isOccupied = slot.IsOccupied,
                message
            });
        }
    }
}
