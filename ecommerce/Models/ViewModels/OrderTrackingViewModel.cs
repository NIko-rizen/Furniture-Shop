using System.ComponentModel.DataAnnotations;
using ecommerce.Models.Entities;

namespace ecommerce.Models.ViewModels;

public class OrderTrackingViewModel
{
    [Required(ErrorMessage = "注文IDは必須です。")]
    [Display(Name = "注文ID")]
    public int OrderId { get; set; }

    [Required(ErrorMessage = "メールアドレスは必須です。")]
    [EmailAddress(ErrorMessage = "有効なメールアドレスを入力してください。")]
    public string Email { get; set; } = string.Empty;

    public bool HasSearched { get; set; }
    public bool IsFound { get; set; }
    public OrderStatus Status { get; set; }
    public string? StatusDisplay => Status switch
    {
        OrderStatus.Pending => "保留中",
        OrderStatus.Confirmed => "確認済み",
        OrderStatus.OutForDelivery => "配送中",
        OrderStatus.Delivered => "配達完了",
        OrderStatus.Declined => "辞退",
        _ => Status.ToString()
    };
    public string? DeclineReason { get; set; }
    public decimal Total { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string DeliveryAddress { get; set; } = string.Empty;
    public DateTime RequestedDeliveryDate { get; set; }
    public string? DeliveryTimeSlotDisplay { get; set; }
    public List<OrderItemViewModel> Items { get; set; } = [];
}
