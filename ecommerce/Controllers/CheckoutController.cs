using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ecommerce.Models.Entities;
using ecommerce.Services;
using ecommerce.Models.ViewModels;

namespace ecommerce.Controllers;

public class CheckoutController : Controller
{
    private readonly ICartService _cart;
    private readonly IOrderService _orderService;
    private readonly IDeliveryScheduleService _schedule;
    private readonly UserManager<ApplicationUser> _userManager;

    public CheckoutController(ICartService cart, IOrderService orderService, IDeliveryScheduleService schedule, UserManager<ApplicationUser> userManager)
    {
        _cart = cart;
        _orderService = orderService;
        _schedule = schedule;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var result = _cart.GetCartWithStockCheck();

        if (result.Available.Items.Count == 0)
            return RedirectToAction("Index", "Cart");

        if (result.Unavailable.Items.Count > 0)
        {
            TempData["CartMessage"] = "在庫切れの商品があるため、チェックアウトできません。カートをご確認ください。";
            return RedirectToAction("Index", "Cart");
        }

        var cart = result.Available;
        var tomorrow = DateTime.UtcNow.Date.AddDays(1);
        var nextAvailable = await _schedule.GetNextAvailableDateAsync(tomorrow);
        var defaultDate = nextAvailable ?? tomorrow;

        var availableSlots = await _schedule.GetAvailableSlotsForDateAsync(defaultDate);

        var model = new CheckoutViewModel
        {
            Items = cart.Items.Select(i => new CartItemViewModel
            {
                ProductId = i.ProductId,
                Name = i.Name,
                Price = i.Price,
                Quantity = i.Quantity,
                ImageUrl = i.ImageUrl,
                LineTotal = i.LineTotal
            }).ToList(),
            Subtotal = cart.Subtotal,
            RequestedDeliveryDate = defaultDate,
            MinDeliveryDate = nextAvailable ?? defaultDate,
            NoAvailableDates = nextAvailable is null,
            AvailableTimeSlots = availableSlots.Select(s => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
            {
                Value = s.Id.ToString(),
                Text = s.Display
            }).ToList()
        };

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Index(CheckoutViewModel model)
    {
        var result = _cart.GetCartWithStockCheck();

        if (result.Available.Items.Count == 0)
            return RedirectToAction("Index", "Cart");

        if (result.Unavailable.Items.Count > 0)
        {
            TempData["CartMessage"] = "在庫切れの商品があるため、チェックアウトできません。カートをご確認ください。";
            return RedirectToAction("Index", "Cart");
        }

        var cart = result.Available;
        model.Items = cart.Items.Select(i => new CartItemViewModel
        {
            ProductId = i.ProductId,
            Name = i.Name,
            Price = i.Price,
            Quantity = i.Quantity,
            ImageUrl = i.ImageUrl,
            LineTotal = i.LineTotal
        }).ToList();
        model.Subtotal = cart.Subtotal;

        var hasSlots = await _schedule.HasAvailableSlotsOnDateAsync(model.RequestedDeliveryDate);
        if (!hasSlots)
        {
            ModelState.AddModelError(nameof(model.RequestedDeliveryDate), "この日は配送にご利用いただけなくなりました。別の日付をお選びください。");
        }

        if (!ModelState.IsValid)
        {
            var availableSlots = await _schedule.GetAvailableSlotsForDateAsync(model.RequestedDeliveryDate);
            model.AvailableTimeSlots = availableSlots.Select(s => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
            {
                Value = s.Id.ToString(),
                Text = s.Display
            }).ToList();

            var tomorrow = DateTime.UtcNow.Date.AddDays(1);
            var nextAvailable = await _schedule.GetNextAvailableDateAsync(tomorrow);
            model.MinDeliveryDate = nextAvailable ?? tomorrow;
            model.NoAvailableDates = nextAvailable is null;

            return View(model);
        }

        if (model.DeliveryTimeSlotId.HasValue &&
            !await _schedule.IsSlotAvailableAsync(model.RequestedDeliveryDate, model.DeliveryTimeSlotId.Value))
        {
            ModelState.AddModelError(nameof(model.DeliveryTimeSlotId), "選択された時間枠はご利用いただけなくなりました。");
            var availableSlots = await _schedule.GetAvailableSlotsForDateAsync(model.RequestedDeliveryDate);
            model.AvailableTimeSlots = availableSlots.Select(s => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
            {
                Value = s.Id.ToString(),
                Text = s.Display
            }).ToList();

            var tomorrow = DateTime.UtcNow.Date.AddDays(1);
            var nextAvailable = await _schedule.GetNextAvailableDateAsync(tomorrow);
            model.MinDeliveryDate = nextAvailable ?? tomorrow;
            model.NoAvailableDates = nextAvailable is null;

            return View(model);
        }

        var userId = _userManager.GetUserId(User);

        var (success, orderId, error) = await _orderService.CreateOrderAsync(
            model.CustomerName,
            model.Email,
            model.Phone,
            model.DeliveryAddress,
            model.RequestedDeliveryDate,
            model.DeliveryTimeSlotId,
            cart.Items,
            userId);

        if (!success)
        {
            ModelState.AddModelError("", error ?? "注文を処理できませんでした。");
            return View(model);
        }

        _cart.Clear();
        TempData["OrderId"] = orderId;

        return RedirectToAction("Confirmation", "Order", new { id = orderId });
    }

    [HttpGet]
    public async Task<IActionResult> GetAvailableSlots(DateTime date)
    {
        var slots = await _schedule.GetAvailableSlotsForDateAsync(date);
        var result = slots.Select(s => new
        {
            id = s.Id,
            display = s.Display
        });
        return Json(new { slots = result, hasAvailableSlots = slots.Count > 0 });
    }
}
