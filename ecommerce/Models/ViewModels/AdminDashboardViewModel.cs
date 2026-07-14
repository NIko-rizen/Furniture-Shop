using ecommerce.Models.Entities;

namespace ecommerce.Models.ViewModels;

public class AdminDashboardViewModel
{
    public decimal MonthlyRevenue { get; set; }
    public int TotalOrders { get; set; }
    public int PendingOrders { get; set; }
    public int LowStockCount { get; set; }

    public List<DailyRevenue> RevenueTrend { get; set; } = [];
    public List<AdminOrderListItemViewModel> RecentOrders { get; set; } = [];

    public int ConfirmedOrders { get; set; }
    public int OutForDeliveryOrders { get; set; }
    public int DeliveredOrders { get; set; }
    public int DeclinedOrders { get; set; }

    public List<DashboardLowStockProduct> LowStockProducts { get; set; } = [];
}

public class DailyRevenue
{
    public DateTime Date { get; set; }
    public decimal Revenue { get; set; }
}

public class DashboardLowStockProduct
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Stock { get; set; }
    public decimal Price { get; set; }
}
