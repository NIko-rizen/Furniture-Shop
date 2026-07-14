using ecommerce.Models.Entities;

namespace ecommerce.Models.ViewModels;

public class AdminOrderListViewModel
{
    public List<AdminOrderListItemViewModel> Orders { get; set; } = [];
    public OrderStatus? SelectedStatus { get; set; }
}

public class AdminOrderListItemViewModel
{
    public int Id { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public OrderStatus Status { get; set; }
    public string StatusDisplay { get; set; } = string.Empty;
    public decimal Total { get; set; }
    public DateTime CreatedAt { get; set; }
    public int ItemCount { get; set; }
    public string TimeAgo { get; set; } = string.Empty;
}
