using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ecommerce.Data;
using ecommerce.Models.ViewModels;

namespace ecommerce.Controllers;

public class OrderController : Controller
{
    private readonly ApplicationDbContext _db;

    public OrderController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Confirmation(int id)
    {
        var order = await _db.Orders
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Product)
            .Include(o => o.DeliveryTimeSlot)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order is null)
            return View("NotFound");

        var model = new OrderConfirmationViewModel
        {
            Id = order.Id,
            CustomerName = order.CustomerName,
            Email = order.Email,
            Phone = order.Phone,
            DeliveryAddress = order.DeliveryAddress,
            RequestedDeliveryDate = order.RequestedDeliveryDate,
            DeliveryTimeSlotDisplay = order.DeliveryTimeSlot?.Display,
            Status = order.Status,
            Total = order.Total,
            CreatedAt = order.CreatedAt,
            Items = order.OrderItems.Select(oi => new OrderItemViewModel
            {
                ProductName = oi.Product.Name,
                Quantity = oi.Quantity,
                PriceAtOrder = oi.PriceAtOrder
            }).ToList()
        };

        return View(model);
    }

    public IActionResult Tracking(int? orderId, string? email)
    {
        var model = new OrderTrackingViewModel();
        if (orderId.HasValue) model.OrderId = orderId.Value;
        if (email is not null) model.Email = email;
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Tracking(OrderTrackingViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.HasSearched = true;
            model.IsFound = false;
            return View(model);
        }

        var order = await _db.Orders
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Product)
            .Include(o => o.DeliveryTimeSlot)
            .FirstOrDefaultAsync(o => o.Id == model.OrderId);

        if (order is not null && order.Email == model.Email)
        {
            model.HasSearched = true;
            model.IsFound = true;
            model.Status = order.Status;
            model.DeclineReason = order.DeclineReason;
            model.Total = order.Total;
            model.CreatedAt = order.CreatedAt;
            model.CustomerName = order.CustomerName;
            model.DeliveryAddress = order.DeliveryAddress;
            model.RequestedDeliveryDate = order.RequestedDeliveryDate;
            model.DeliveryTimeSlotDisplay = order.DeliveryTimeSlot?.Display;
            model.Items = order.OrderItems.Select(oi => new OrderItemViewModel
            {
                ProductName = oi.Product.Name,
                Quantity = oi.Quantity,
                PriceAtOrder = oi.PriceAtOrder
            }).ToList();
        }
        else
        {
            model.HasSearched = true;
            model.IsFound = false;
            ModelState.Clear();
        }

        return View(model);
    }
}
