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
    public class CafeteriaApiController : ControllerBase
    {
        private readonly ICafeteriaService _cafeteriaService;

        public CafeteriaApiController(ICafeteriaService cafeteriaService)
        {
            _cafeteriaService = cafeteriaService;
        }

        [HttpGet("menu")]
        public async Task<IActionResult> GetMenu()
        {
            var vendors = await _cafeteriaService.GetMenuAsync();
            return Ok(vendors.Select(v => new { v.VendorId, v.VendorName, v.BlockId, v.IsOpen, Items = v.Items.Where(i => i.IsAvailable).Select(i => new { i.ItemId, i.VendorId, i.ItemName, i.Category, i.Price, i.IsAvailable, i.CurrentStockQty }) }));
        }

        [Authorize(AuthenticationSchemes = BearerTokenDefaults.AuthenticationScheme)]
        [HttpPost("order")]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequestDto request)
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var actor) || actor <= 0) return Unauthorized();
            request.UserId = actor;
            var (success, error, order) = await _cafeteriaService.PlaceOrderAsync(request);
            if (!success)
            {
                return BadRequest(new { message = error });
            }
            return Ok(order);
        }

        [Authorize(AuthenticationSchemes = BearerTokenDefaults.AuthenticationScheme)]
        [HttpGet("orders/{userId}")]
        public async Task<IActionResult> GetUserOrders(int userId)
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var actor) || actor <= 0) return Unauthorized();
            if (actor != userId && !User.IsInRole("ADMIN")) return Forbid(BearerTokenDefaults.AuthenticationScheme);
            var orders = await _cafeteriaService.GetUserOrdersAsync(userId);
            return Ok(orders);
        }

        [Authorize(AuthenticationSchemes = BearerTokenDefaults.AuthenticationScheme, Roles = "ADMIN,VENDOR")]
        [HttpPost("orders/{orderId}/status")]
        public async Task<IActionResult> UpdateOrderStatus(int orderId, [FromBody] string newStatus)
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var actor)) return Unauthorized();
            var updated = await _cafeteriaService.UpdateOrderStatusAsync(orderId, newStatus, vendorActor: User.IsInRole("VENDOR") ? actor : null);
            if (!updated) return NotFound(new { message = "Order not found." });
            return Ok(new { success = true, orderId });
        }
    }
}
