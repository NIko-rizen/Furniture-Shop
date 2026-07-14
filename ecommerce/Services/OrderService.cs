using Microsoft.EntityFrameworkCore;
using ecommerce.Data;
using ecommerce.Models;
using ecommerce.Models.Entities;

namespace ecommerce.Services;

public class OrderService : IOrderService
{
    private readonly ApplicationDbContext _db;
    private readonly IInventoryService _inventory;

    public OrderService(ApplicationDbContext db, IInventoryService inventory)
    {
        _db = db;
        _inventory = inventory;
    }

    public async Task<(bool Success, int OrderId, string? Error)> CreateOrderAsync(
        string customerName,
        string email,
        string phone,
        string deliveryAddress,
        DateTime requestedDeliveryDate,
        int? deliveryTimeSlotId,
        List<CartItem> items,
        string? userId = null)
    {
        if (items.Count == 0)
            return (false, 0, "Your cart is empty.");

        await using var transaction = await _db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);

        try
        {
            var orderItems = new List<OrderItem>();
            decimal total = 0;

            foreach (var cartItem in items)
            {
                var product = await _db.Products.FirstOrDefaultAsync(p => p.Id == cartItem.ProductId);

                if (product is null)
                    return (false, 0, $"Product '{cartItem.Name}' is no longer available.");

                if (product.Stock < cartItem.Quantity)
                    return (false, 0, $"Not enough stock for '{product.Name}'. Only {product.Stock} remaining.");

                product.Stock -= cartItem.Quantity;

                var orderItem = new OrderItem
                {
                    ProductId = product.Id,
                    Quantity = cartItem.Quantity,
                    PriceAtOrder = product.Price
                };

                orderItems.Add(orderItem);
                total += cartItem.Quantity * product.Price;
            }

            var order = new Order
            {
                CustomerName = customerName,
                Email = email,
                Phone = phone,
                DeliveryAddress = deliveryAddress,
                RequestedDeliveryDate = requestedDeliveryDate,
                DeliveryTimeSlotId = deliveryTimeSlotId,
                Status = OrderStatus.Pending,
                Total = total,
                CreatedAt = DateTime.UtcNow,
                ApplicationUserId = userId,
                OrderItems = orderItems
            };

            _db.Orders.Add(order);
            await _db.SaveChangesAsync();
            await transaction.CommitAsync();

            return (true, order.Id, null);
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<List<Order>> GetOrdersByStatusAsync(OrderStatus? status)
    {
        var query = _db.Orders
            .Include(o => o.OrderItems)
            .AsQueryable();

        if (status.HasValue)
            query = query.Where(o => o.Status == status.Value);

        return await query
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();
    }

    public async Task<Order?> GetOrderDetailAsync(int orderId)
    {
        return await _db.Orders
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Product)
            .Include(o => o.DeliveryTimeSlot)
            .FirstOrDefaultAsync(o => o.Id == orderId);
    }

    public async Task<(bool Success, string? Error)> ApproveOrderAsync(int orderId)
    {
        var order = await _db.Orders.FindAsync(orderId);
        if (order is null)
            return (false, "Order not found.");

        if (order.Status != OrderStatus.Pending)
            return (false, $"Cannot approve an order with status '{order.Status}'. Only Pending orders can be approved.");

        order.Status = OrderStatus.Confirmed;
        await _db.SaveChangesAsync();

        return (true, null);
    }

    public async Task<(bool Success, string? Error)> DeclineOrderAsync(int orderId, string declineReason)
    {
        if (string.IsNullOrWhiteSpace(declineReason))
            return (false, "A decline reason is required.");

        var order = await _db.Orders
            .Include(o => o.OrderItems)
            .FirstOrDefaultAsync(o => o.Id == orderId);

        if (order is null)
            return (false, "Order not found.");

        if (order.Status != OrderStatus.Pending)
            return (false, $"Cannot decline an order with status '{order.Status}'. Only Pending orders can be declined.");

        order.Status = OrderStatus.Declined;
        order.DeclineReason = declineReason;

        foreach (var item in order.OrderItems)
        {
            await _inventory.RestoreStockAsync(item.ProductId, item.Quantity);
        }

        await _db.SaveChangesAsync();

        return (true, null);
    }

    public async Task<(bool Success, string? Error)> UpdateOrderStatusAsync(int orderId, OrderStatus newStatus)
    {
        var order = await _db.Orders.FindAsync(orderId);
        if (order is null)
            return (false, "Order not found.");

        var (isValid, error) = IsValidTransition(order.Status, newStatus);
        if (!isValid)
            return (false, error);

        order.Status = newStatus;
        await _db.SaveChangesAsync();

        return (true, null);
    }

    private static (bool IsValid, string? Error) IsValidTransition(OrderStatus current, OrderStatus next)
    {
        if (current == next)
            return (false, $"Order is already '{next}'.");

        if (current == OrderStatus.Declined)
            return (false, "Declined orders cannot be updated.");

        if (current == OrderStatus.Delivered)
            return (false, "Delivered orders cannot be updated.");

        if (current == OrderStatus.Pending && next == OrderStatus.Confirmed)
            return (true, null);

        if (current == OrderStatus.Confirmed && next == OrderStatus.OutForDelivery)
            return (true, null);

        if (current == OrderStatus.OutForDelivery && next == OrderStatus.Delivered)
            return (true, null);

        return (false, $"Cannot transition from '{current}' to '{next}'.");
    }
}
