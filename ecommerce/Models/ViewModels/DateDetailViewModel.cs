using ecommerce.Models.Enums;

namespace ecommerce.Models.ViewModels;

public class DateDetailViewModel
{
    public DateTime Date { get; set; }
    public string DayOfWeek { get; set; } = string.Empty;
    public string FormattedDate { get; set; } = string.Empty;
    public DayStatus CurrentStatus { get; set; }
    public List<SlotToggleViewModel> Slots { get; set; } = new();
}
