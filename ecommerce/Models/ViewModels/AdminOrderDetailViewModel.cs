using ecommerce.Models.Entities;

namespace ecommerce.Models.ViewModels;

public class AdminOrderDetailViewModel
{
    public int Id { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string DeliveryAddress { get; set; } = string.Empty;
    public DateTime RequestedDeliveryDate { get; set; }
    public string? DeliveryTimeSlotDisplay { get; set; }
    public OrderStatus Status { get; set; }
    public string StatusDisplay { get; set; } = string.Empty;
    public string? DeclineReason { get; set; }
    public decimal Total { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<OrderItemViewModel> Items { get; set; } = [];
    public List<AdminOrderStatusTransition> AllowedTransitions { get; set; } = [];
    public bool IsTerminal { get; set; }
    public bool CanDecline { get; set; }
    public bool CanApprove { get; set; }
}

public class AdminOrderStatusTransition
{
    public OrderStatus Status { get; set; }
    public string DisplayName { get; set; } = string.Empty;
}
