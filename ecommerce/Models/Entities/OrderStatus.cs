using System.ComponentModel.DataAnnotations;

namespace ecommerce.Models.Entities;

public enum OrderStatus
{
    [Display(Name = "保留中")]
    Pending,

    [Display(Name = "確認済み")]
    Confirmed,

    [Display(Name = "配送中")]
    OutForDelivery,

    [Display(Name = "配達完了")]
    Delivered,

    [Display(Name = "辞退")]
    Declined
}
