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
            return Ok(vendors);
        }

        [Authorize]
        [HttpPost("order")]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequestDto request)
        {
            var (success, error, order) = await _cafeteriaService.PlaceOrderAsync(request);
            if (!success)
            {
                return BadRequest(new { message = error });
            }
            return Ok(order);
        }

        [Authorize]
        [HttpGet("orders/{userId}")]
        public async Task<IActionResult> GetUserOrders(int userId)
        {
            var orders = await _cafeteriaService.GetUserOrdersAsync(userId);
            return Ok(orders);
        }

        [Authorize(Roles = "VENDOR,ADMIN")]
        [HttpPost("orders/{orderId}/status")]
        public async Task<IActionResult> UpdateOrderStatus(int orderId, [FromBody] string newStatus)
        {
            var updated = await _cafeteriaService.UpdateOrderStatusAsync(orderId, newStatus);
            if (!updated) return NotFound(new { message = "Order not found." });
            return Ok(new { success = true, orderId, status = newStatus });
        }
    }
}
