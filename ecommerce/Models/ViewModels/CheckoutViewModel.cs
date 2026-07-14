using System.ComponentModel.DataAnnotations;

namespace ecommerce.Models.ViewModels;

public class CheckoutViewModel
{
    [Required(ErrorMessage = "お名前は必須です。")]
    [MaxLength(200)]
    public string CustomerName { get; set; } = string.Empty;

    [Required(ErrorMessage = "メールアドレスは必須です。")]
    [MaxLength(200)]
    [EmailAddress(ErrorMessage = "有効なメールアドレスを入力してください。")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "電話番号は必須です。")]
    [MaxLength(50)]
    [Phone(ErrorMessage = "有効な電話番号を入力してください。")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "配送先住所は必須です。")]
    [MaxLength(500)]
    public string DeliveryAddress { get; set; } = string.Empty;

    [Required(ErrorMessage = "希望配送日は必須です。")]
    [DataType(DataType.Date)]
    [Display(Name = "希望配送日")]
    public DateTime RequestedDeliveryDate { get; set; }

    [Required(ErrorMessage = "配送時間枠を選択してください。")]
    [Display(Name = "配送時間枠")]
    public int? DeliveryTimeSlotId { get; set; }

    public DateTime MinDeliveryDate { get; set; }
    public bool NoAvailableDates { get; set; }

    public List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem> AvailableTimeSlots { get; set; } = [];

    public List<CartItemViewModel> Items { get; set; } = [];
    public decimal Subtotal { get; set; }
}
