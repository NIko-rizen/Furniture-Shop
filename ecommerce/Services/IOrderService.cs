using ecommerce.Models;
using ecommerce.Models.Entities;

namespace ecommerce.Services;

public interface IOrderService
{
    Task<(bool Success, int OrderId, string? Error)> CreateOrderAsync(
        string customerName,
        string email,
        string phone,
        string deliveryAddress,
        DateTime requestedDeliveryDate,
        int? deliveryTimeSlotId,
        List<CartItem> items,
        string? userId = null);

    Task<List<Order>> GetOrdersByStatusAsync(OrderStatus? status);

    Task<Order?> GetOrderDetailAsync(int orderId);

    Task<(bool Success, string? Error)> ApproveOrderAsync(int orderId);

    Task<(bool Success, string? Error)> DeclineOrderAsync(int orderId, string declineReason);

    Task<(bool Success, string? Error)> UpdateOrderStatusAsync(int orderId, OrderStatus newStatus);
}
