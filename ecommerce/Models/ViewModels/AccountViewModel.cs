using ecommerce.Models.Entities;

namespace ecommerce.Models.ViewModels;

public class AccountViewModel
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public List<AccountOrderViewModel> Orders { get; set; } = [];

    public int TotalOrders => Orders.Count;
    public int PendingOrders => Orders.Count(o => o.Status == OrderStatus.Pending);
    public decimal TotalSpent => Orders
        .Where(o => o.Status is OrderStatus.Confirmed or OrderStatus.OutForDelivery or OrderStatus.Delivered)
        .Sum(o => o.Total);
}

public class AccountOrderViewModel
{
    public int Id { get; set; }
    public OrderStatus Status { get; set; }
    public string StatusDisplay => Status switch
    {
        OrderStatus.Pending => "Pending",
        OrderStatus.Confirmed => "Confirmed",
        OrderStatus.OutForDelivery => "Out for delivery",
        OrderStatus.Delivered => "Delivered & paid",
        OrderStatus.Declined => "Declined",
        _ => Status.ToString()
    };
    public decimal Total { get; set; }
    public DateTime CreatedAt { get; set; }
    public int ItemCount { get; set; }
}
