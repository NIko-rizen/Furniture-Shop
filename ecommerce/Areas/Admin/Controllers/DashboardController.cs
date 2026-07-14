using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ecommerce.Data;
using ecommerce.Models.Entities;
using ecommerce.Models.ViewModels;
using System.Text.Json;

namespace ecommerce.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class DashboardController : Controller
{
    private readonly ApplicationDbContext _db;

    public DashboardController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var now = DateTime.UtcNow;
        var monthStart = new DateTime(now.Year, now.Month, 1);

        var model = new AdminDashboardViewModel
        {
            MonthlyRevenue = await _db.Orders
                .Where(o => o.Status == OrderStatus.Delivered && o.CreatedAt >= monthStart)
                .SumAsync(o => (decimal?)o.Total) ?? 0,

            TotalOrders = await _db.Orders.CountAsync(),

            PendingOrders = await _db.Orders.CountAsync(o => o.Status == OrderStatus.Pending),

            LowStockCount = await _db.Products.CountAsync(p => p.Stock > 0 && p.Stock < 5),

            ConfirmedOrders = await _db.Orders.CountAsync(o => o.Status == OrderStatus.Confirmed),
            OutForDeliveryOrders = await _db.Orders.CountAsync(o => o.Status == OrderStatus.OutForDelivery),
            DeliveredOrders = await _db.Orders.CountAsync(o => o.Status == OrderStatus.Delivered),
            DeclinedOrders = await _db.Orders.CountAsync(o => o.Status == OrderStatus.Declined),

            LowStockProducts = await _db.Products
                .Where(p => p.Stock > 0 && p.Stock < 5)
                .OrderBy(p => p.Stock)
                .Select(p => new DashboardLowStockProduct
                {
                    Id = p.Id,
                    Name = p.Name,
                    Stock = p.Stock,
                    Price = p.Price
                })
                .ToListAsync()
        };

        var thirtyDaysAgo = now.AddDays(-30);
        var deliveredOrders = await _db.Orders
            .Where(o => o.Status == OrderStatus.Delivered && o.CreatedAt >= thirtyDaysAgo)
            .Select(o => new { o.CreatedAt, o.Total })
            .ToListAsync();

        var groupedByDay = deliveredOrders
            .GroupBy(o => o.CreatedAt.Date)
            .Select(g => new DailyRevenue { Date = g.Key, Revenue = g.Sum(o => o.Total) })
            .ToDictionary(d => d.Date);

        var trend = new List<DailyRevenue>();
        for (var date = thirtyDaysAgo.Date; date <= now.Date; date = date.AddDays(1))
        {
            trend.Add(groupedByDay.TryGetValue(date, out var daily)
                ? daily
                : new DailyRevenue { Date = date, Revenue = 0 });
        }
        model.RevenueTrend = trend;

        var recentOrderData = await _db.Orders
            .Include(o => o.OrderItems)
            .OrderByDescending(o => o.CreatedAt)
            .Take(5)
            .ToListAsync();

        model.RecentOrders = recentOrderData.Select(o => new AdminOrderListItemViewModel
        {
            Id = o.Id,
            CustomerName = o.CustomerName,
            Status = o.Status,
            StatusDisplay = FormatStatus(o.Status),
            Total = o.Total,
            CreatedAt = o.CreatedAt,
            ItemCount = o.OrderItems.Sum(oi => oi.Quantity),
            TimeAgo = FormatTimeAgo(o.CreatedAt)
        }).ToList();

        return View(model);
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

    private static string FormatTimeAgo(DateTime dateTime)
    {
        var utc = DateTime.SpecifyKind(dateTime, DateTimeKind.Utc);
        var diff = DateTime.UtcNow - utc;

        if (diff.TotalMinutes < 1) return "たった今";
        if (diff.TotalMinutes < 60) return $"{(int)diff.TotalMinutes}分前";
        if (diff.TotalHours < 24) return $"{(int)diff.TotalHours}時間前";
        if (diff.TotalDays < 2) return "昨日";
        return dateTime.ToString("M月d日");
    }
}
