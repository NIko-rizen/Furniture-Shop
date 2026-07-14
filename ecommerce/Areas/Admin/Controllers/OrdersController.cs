using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ecommerce.Models.Entities;
using ecommerce.Models.ViewModels;
using ecommerce.Services;

namespace ecommerce.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class OrdersController : Controller
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    public async Task<IActionResult> Index(OrderStatus? status)
    {
        var orders = await _orderService.GetOrdersByStatusAsync(status);

        var model = new AdminOrderListViewModel
        {
            SelectedStatus = status,
            Orders = orders.Select(o => new AdminOrderListItemViewModel
            {
                Id = o.Id,
                CustomerName = o.CustomerName,
                Status = o.Status,
                StatusDisplay = FormatStatus(o.Status),
                Total = o.Total,
                CreatedAt = o.CreatedAt,
                ItemCount = o.OrderItems.Sum(oi => oi.Quantity)
            }).ToList()
        };

        return View(model);
    }

    public async Task<IActionResult> Detail(int id)
    {
        var order = await _orderService.GetOrderDetailAsync(id);
        if (order is null)
            return NotFound();

        var model = MapToDetailViewModel(order);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id)
    {
        var (success, error) = await _orderService.ApproveOrderAsync(id);

        if (!success)
        {
            TempData["Error"] = error;
            return RedirectToAction(nameof(Detail), new { id });
        }

        TempData["Success"] = "注文を承認しました。";
        return RedirectToAction(nameof(Detail), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Decline(int id, string declineReason)
    {
        var (success, error) = await _orderService.DeclineOrderAsync(id, declineReason);

        if (!success)
        {
            TempData["Error"] = error;
            return RedirectToAction(nameof(Detail), new { id });
        }

        TempData["Success"] = "注文を辞退しました。";
        return RedirectToAction(nameof(Detail), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, OrderStatus newStatus)
    {
        var (success, error) = await _orderService.UpdateOrderStatusAsync(id, newStatus);

        if (!success)
        {
            TempData["Error"] = error;
            return RedirectToAction(nameof(Detail), new { id });
        }

        TempData["Success"] = $"注文ステータスを {FormatStatus(newStatus)} に更新しました。";
        return RedirectToAction(nameof(Detail), new { id });
    }

    private AdminOrderDetailViewModel MapToDetailViewModel(Order order)
    {
        var allowedTransitions = GetAllowedTransitions(order.Status);

        return new AdminOrderDetailViewModel
        {
            Id = order.Id,
            CustomerName = order.CustomerName,
            Email = order.Email,
            Phone = order.Phone,
            DeliveryAddress = order.DeliveryAddress,
            RequestedDeliveryDate = order.RequestedDeliveryDate,
            DeliveryTimeSlotDisplay = order.DeliveryTimeSlot?.Display,
            Status = order.Status,
            StatusDisplay = FormatStatus(order.Status),
            DeclineReason = order.DeclineReason,
            Total = order.Total,
            CreatedAt = order.CreatedAt,
            Items = order.OrderItems.Select(oi => new OrderItemViewModel
            {
                ProductName = oi.Product?.Name ?? $"商品 #{oi.ProductId}",
                Quantity = oi.Quantity,
                PriceAtOrder = oi.PriceAtOrder
            }).ToList(),
            AllowedTransitions = allowedTransitions,
            IsTerminal = order.Status is OrderStatus.Delivered or OrderStatus.Declined,
            CanDecline = order.Status == OrderStatus.Pending,
            CanApprove = order.Status == OrderStatus.Pending
        };
    }

    private static List<AdminOrderStatusTransition> GetAllowedTransitions(OrderStatus current)
    {
        return current switch
        {
            OrderStatus.Confirmed => [new AdminOrderStatusTransition { Status = OrderStatus.OutForDelivery, DisplayName = "配送中" }],
            OrderStatus.OutForDelivery => [new AdminOrderStatusTransition { Status = OrderStatus.Delivered, DisplayName = "配達完了" }],
            _ => []
        };
    }

    private static string FormatStatus(OrderStatus status)
    {
        return status switch
        {
            OrderStatus.Pending => "保留中",
            OrderStatus.Confirmed => "確認済み",
            OrderStatus.OutForDelivery => "配送中",
            OrderStatus.Delivered => "配達完了",
            OrderStatus.Declined => "辞退",
            _ => status.ToString()
        };
    }
}
