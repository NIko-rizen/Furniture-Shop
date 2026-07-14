using ecommerce.Models.Entities;

namespace ecommerce.Models.ViewModels;

public class ScheduleCalendarViewModel
{
    public int Year { get; set; }
    public int Month { get; set; }
    public string MonthName { get; set; } = string.Empty;
    public List<CalendarDay> Days { get; set; } = new();
    public DateDetailViewModel? SelectedDate { get; set; }
    public List<DeliveryTimeSlot> TimeSlots { get; set; } = new();
    public bool CanGoPrevious { get; set; }
    public bool CanGoNext { get; set; }
}
