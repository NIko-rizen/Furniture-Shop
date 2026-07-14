using ecommerce.Models.Enums;

namespace ecommerce.Models.ViewModels;

public class CalendarDay
{
    public DateTime Date { get; set; }
    public int DayNumber { get; set; }
    public DayStatus Status { get; set; }
    public bool IsCurrentMonth { get; set; }
    public bool IsPast { get; set; }
    public bool IsSelected { get; set; }
    public bool IsToday { get; set; }
}
