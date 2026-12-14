using Microsoft.EntityFrameworkCore;
using UniChristBackend.Data;
using UniChristBackend.Models;

namespace UniChristBackend.Services
{
    public interface ICafeteriaService
    {
        Task<List<CafeteriaVendor>> GetMenuAsync();
        Task<(bool Success, string? Error, OrderResponseDto? Order)> PlaceOrderAsync(CreateOrderRequestDto request);
        Task<List<CafeteriaOrder>> GetUserOrdersAsync(int userId);
        Task<List<CafeteriaOrder>> GetAllActiveOrdersAsync();
        Task<bool> UpdateOrderStatusAsync(int orderId, string newStatus);
    }

    public class CafeteriaService : ICafeteriaService
    {
        private readonly UniChristDbContext _context;

        public CafeteriaService(UniChristDbContext context)
        {
            _context = context;
        }

        public async Task<List<CafeteriaVendor>> GetMenuAsync()
        {
            return await _context.CafeteriaVendors
                .Include(v => v.Block)
                .Include(v => v.Items)
                .Where(v => v.IsOpen)
                .ToListAsync();
        }

        public async Task<(bool Success, string? Error, OrderResponseDto? Order)> PlaceOrderAsync(CreateOrderRequestDto request)
        {
            if (request.Items == null || !request.Items.Any())
            {
                return (false, "Cart is empty. Please select at least one item.", null);
            }

            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                if (request.Items.Count > 50 || request.Items.Any(i => i.Quantity <= 0) || request.Items.Select(i => i.ItemId).Distinct().Count() != request.Items.Count)
                    return (false, "Use one positive quantity per item, up to 50 distinct items.", null);
                var vendor = await _context.CafeteriaVendors.FindAsync(request.VendorId);
                if (vendor == null || !vendor.IsOpen)
                    return (false, "Selected outlet is unavailable.", null);
                if (!await _context.Users.AnyAsync(u => u.UserId == request.UserId && u.IsActive))
                    return (false, "An active account is required.", null);
                var itemIds = request.Items.Select(i => i.ItemId).ToList();
                var dbItems = await _context.CafeteriaItems
                    .Where(i => itemIds.Contains(i.ItemId))
                    .ToDictionaryAsync(i => i.ItemId);

                // Validate the entire cart before mutating tracked inventory.
                foreach (var requested in request.Items)
                {
                    if (!dbItems.TryGetValue(requested.ItemId, out var product) || product.VendorId != request.VendorId)
                        return (false, "Every item must belong to the selected outlet.", null);
                    if (!product.IsAvailable || product.CurrentStockQty < requested.Quantity)
                        return (false, $"Insufficient stock for {product.ItemName}. Available: {product.CurrentStockQty}", null);
                }

                decimal grandTotal = 0;
                var orderItems = new List<CafeteriaOrderItem>();

                foreach (var reqItem in request.Items)
                {
                    if (reqItem.Quantity <= 0)
                    {
                        return (false, "Item quantity must be at least 1.", null);
                    }

                    if (!dbItems.TryGetValue(reqItem.ItemId, out var item))
                    {
                        return (false, $"Item ID {reqItem.ItemId} does not exist.", null);
                    }

                    if (!item.IsAvailable || item.CurrentStockQty < reqItem.Quantity)
                    {
                        return (false, $"Insufficient stock for {item.ItemName}. Available: {item.CurrentStockQty}", null);
                    }

                    item.CurrentStockQty -= reqItem.Quantity;
                    if (item.CurrentStockQty == 0)
                    {
                        item.IsAvailable = false;
                    }

                    var subtotal = item.Price * reqItem.Quantity;
                    grandTotal += subtotal;

                    orderItems.Add(new CafeteriaOrderItem
                    {
                        ItemId = item.ItemId,
                        Quantity = reqItem.Quantity,
                        UnitPrice = item.Price,
                        Subtotal = subtotal
                    });
                }

                var todayOrdersCount = await _context.CafeteriaOrders
                    .CountAsync(o => o.OrderTimestamp.Date == DateTime.UtcNow.Date);
                var tokenNumber = 100 + (todayOrdersCount % 900) + 1;

                var newOrder = new CafeteriaOrder
                {
                    UserId = request.UserId,
                    VendorId = request.VendorId,
                    OrderTimestamp = DateTime.UtcNow,
                    TokenNumber = tokenNumber,
                    TotalAmount = grandTotal,
                    PaymentMode = string.IsNullOrWhiteSpace(request.PaymentMode) ? "CAMPUS_DIGITAL_WALLET" : request.PaymentMode,
                    OrderStatus = "PLACED",
                    OrderItems = orderItems
                };

                _context.CafeteriaOrders.Add(newOrder);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return (true, null, new OrderResponseDto
                {
                    OrderId = newOrder.OrderId,
                    TokenNumber = newOrder.TokenNumber,
                    TotalAmount = newOrder.TotalAmount,
                    Status = newOrder.OrderStatus,
                    OrderTime = newOrder.OrderTimestamp,
                    VendorName = vendor?.VendorName ?? "Campus Cafeteria",
                    ItemSummaries = orderItems.Select(oi => $"{dbItems[oi.ItemId].ItemName} x {oi.Quantity} (INR {oi.Subtotal:F2})").ToList()
                });
            }
            catch (DbUpdateConcurrencyException)
            {
                await transaction.RollbackAsync();
                _context.ChangeTracker.Clear();
                return (false, "Stock changed while placing the order. Refresh the menu and try again.", null);
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                _context.ChangeTracker.Clear();
                return (false, "Order could not be completed. Refresh the menu and try again.", null);
            }
        }

        public async Task<List<CafeteriaOrder>> GetUserOrdersAsync(int userId)
        {
            return await _context.CafeteriaOrders
                .Include(o => o.Vendor)
                .Include(o => o.OrderItems).ThenInclude(oi => oi.Item)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.OrderTimestamp)
                .Take(20)
                .ToListAsync();
        }

        public async Task<List<CafeteriaOrder>> GetAllActiveOrdersAsync()
        {
            return await _context.CafeteriaOrders
                .Include(o => o.Vendor)
                .Include(o => o.User)
                .Include(o => o.OrderItems).ThenInclude(oi => oi.Item)
                .OrderByDescending(o => o.OrderTimestamp)
                .Take(50)
                .ToListAsync();
        }

        public async Task<bool> UpdateOrderStatusAsync(int orderId, string newStatus)
        {
            var order = await _context.CafeteriaOrders.FindAsync(orderId);
            if (order == null) return false;

            order.OrderStatus = newStatus.ToUpperInvariant();
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
