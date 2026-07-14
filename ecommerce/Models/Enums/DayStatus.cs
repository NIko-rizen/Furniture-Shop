using System.ComponentModel.DataAnnotations;

namespace ecommerce.Models.Enums;

public enum DayStatus
{
    [Display(Name = "利用可能")]
    FullyAvailable,

    [Display(Name = "一部利用可能")]
    PartiallyAvailable,

    [Display(Name = "完全ブロック中")]
    FullyBlocked,

    [Display(Name = "過去の日付")]
    PastDate
}
