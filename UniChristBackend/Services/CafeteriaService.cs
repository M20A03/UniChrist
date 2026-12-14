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
        Task<bool> UpdateOrderStatusAsync(int orderId, string newStatus, int? vendorActor = null, int? studentActor = null);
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
            return await _context.CafeteriaVendors.AsNoTracking()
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

            var requestKey=request.RequestKey?.ToString("N");
            if(request.RequestKey==Guid.Empty)return(false,"Invalid checkout reference.",null);
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                if (request.Items.Count > 50 || request.Items.Any(i => i.Quantity <= 0) || request.Items.Select(i => i.ItemId).Distinct().Count() != request.Items.Count)
                    return (false, "Use one positive quantity per item, up to 50 distinct items.", null);
                if(requestKey!=null&&await _context.CafeteriaCheckouts.AnyAsync(x=>x.UserId==request.UserId&&x.RequestKey==requestKey))
                    return(false,"This checkout has already been processed. Check your order history.",null);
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
                    var item = dbItems[reqItem.ItemId];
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

                var newOrder = new CafeteriaOrder
                {
                    UserId = request.UserId,
                    VendorId = request.VendorId,
                    OrderTimestamp = DateTime.UtcNow,
                    TokenNumber = 0, // Temporary, not committed or returned to clients.
                    TotalAmount = grandTotal,
                    PaymentMode = "PAY_AT_PICKUP", // This project does not process online payments.
                    OrderStatus = "PLACED",
                    OrderItems = orderItems
                };

                _context.CafeteriaOrders.Add(newOrder);
                // Persist order details before decrementing stock, so the academic stock-validation
                // trigger (if installed) sees the original available quantity.
                await _context.SaveChangesAsync();
                // New tokens derive from the globally unique order PK, above the legacy 101–1000 range.
                newOrder.TokenNumber = checked(newOrder.OrderId + 1000);
                if(requestKey!=null)_context.CafeteriaCheckouts.Add(new CafeteriaCheckout{UserId=request.UserId,RequestKey=requestKey,OrderId=newOrder.OrderId});
                foreach (var requested in request.Items)
                {
                    var item = dbItems[requested.ItemId];
                    item.CurrentStockQty -= requested.Quantity;
                    if (item.CurrentStockQty == 0) item.IsAvailable = false;
                }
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
            return await _context.CafeteriaOrders.AsNoTracking()
                .Include(o => o.Vendor)
                .Include(o => o.OrderItems).ThenInclude(oi => oi.Item)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.OrderTimestamp)
                .Take(20)
                .ToListAsync();
        }

        public async Task<List<CafeteriaOrder>> GetAllActiveOrdersAsync()
        {
            return await _context.CafeteriaOrders.AsNoTracking()
                .Include(o => o.Vendor)
                .Include(o => o.User)
                .Include(o => o.OrderItems).ThenInclude(oi => oi.Item)
                .OrderByDescending(o => o.OrderTimestamp)
                .Take(50)
                .ToListAsync();
        }

        public async Task<bool> UpdateOrderStatusAsync(int orderId, string newStatus, int? vendorActor = null, int? studentActor = null)
        {
            var target=newStatus?.Trim().ToUpperInvariant();
            if(target=="READY")target="READY_FOR_PICKUP";
            await using var tx=await _context.Database.BeginTransactionAsync();
            try
            {
                var order=await _context.CafeteriaOrders.Include(o=>o.OrderItems).ThenInclude(i=>i.Item).SingleOrDefaultAsync(o=>o.OrderId==orderId);
                if(order==null||(vendorActor.HasValue&&!await _context.VendorAssignments.AnyAsync(x=>x.UserId==vendorActor&&x.VendorId==order.VendorId))||(studentActor.HasValue&&(order.UserId!=studentActor||target!="CANCELLED")))return false;
                if(order.OrderStatus==target)return true;
                var allowed=order.OrderStatus switch {"PLACED"=>target is "PREPARING" or "READY_FOR_PICKUP" or "CANCELLED","PREPARING"=>target=="READY_FOR_PICKUP","READY_FOR_PICKUP" or "READY"=>target=="COMPLETED",_=>false};
                if(!allowed)return false;
                if(target=="CANCELLED")
                    foreach(var line in order.OrderItems){line.Item!.CurrentStockQty=checked(line.Item.CurrentStockQty+line.Quantity);line.Item.IsAvailable=true;}
                order.OrderStatus=target!;
                if(target=="READY_FOR_PICKUP")order.PickupReadyTime=DateTime.UtcNow;
                await _context.SaveChangesAsync();await tx.CommitAsync();return true;
            }
            catch(Exception ex) when(ex is DbUpdateException or MySqlConnector.MySqlException or OverflowException)
            {await tx.RollbackAsync();_context.ChangeTracker.Clear();return false;}
        }
    }
}
