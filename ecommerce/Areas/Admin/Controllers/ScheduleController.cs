using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ecommerce.Models.Entities;
using ecommerce.Models.Enums;
using ecommerce.Models.ViewModels;
using ecommerce.Services;

namespace ecommerce.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class ScheduleController : Controller
{
    private readonly IDeliveryScheduleService _schedule;

    public ScheduleController(IDeliveryScheduleService schedule)
    {
        _schedule = schedule;
    }

    public async Task<IActionResult> Index()
    {
        var slots = await _schedule.GetTimeSlotsAsync();
        return View(slots);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddSlot(string name, TimeSpan startTime, TimeSpan endTime, int sortOrder)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            ModelState.AddModelError("", "名前は必須です。");
            return View();
        }

        await _schedule.CreateTimeSlotAsync(name, startTime, endTime, sortOrder);
        TempData["Success"] = "時間枠を作成しました。";
        return RedirectToAction("Index");
    }

    public async Task<IActionResult> EditSlot(int id)
    {
        var slot = await _schedule.GetTimeSlotByIdAsync(id);
        if (slot is null) return NotFound();
        return View(slot);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditSlot(int id, string name, TimeSpan startTime, TimeSpan endTime, int sortOrder)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            ModelState.AddModelError("", "名前は必須です。");
            return View(await _schedule.GetTimeSlotByIdAsync(id));
        }

        await _schedule.UpdateTimeSlotAsync(id, name, startTime, endTime, sortOrder);
        TempData["Success"] = "時間枠を更新しました。";
        return RedirectToAction("Index");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteSlot(int id)
    {
        await _schedule.DeleteTimeSlotAsync(id);
        TempData["Success"] = "時間枠を削除しました。";
        return RedirectToAction("Index");
    }

    public async Task<IActionResult> Calendar(int? year, int? month, DateTime? selectedDate)
    {
        var slots = await _schedule.GetTimeSlotsAsync();
        if (slots.Count == 0)
        {
            return RedirectToAction("Index");
        }

        var today = DateTime.Today;
        var targetYear = year ?? today.Year;
        var targetMonth = month ?? today.Month;

        if (targetMonth < 1) { targetMonth = 12; targetYear--; }
        if (targetMonth > 12) { targetMonth = 1; targetYear++; }

        var monthStatus = await _schedule.GetMonthStatusAsync(targetYear, targetMonth);
        var firstDayOfMonth = new DateTime(targetYear, targetMonth, 1);
        var daysInMonth = DateTime.DaysInMonth(targetYear, targetMonth);

        var calendarDays = BuildCalendarDays(firstDayOfMonth, daysInMonth, monthStatus, selectedDate);

        DateDetailViewModel? detail = null;
        if (selectedDate.HasValue)
        {
            detail = await _schedule.GetDateDetailAsync(selectedDate.Value);
        }

        var viewModel = new ScheduleCalendarViewModel
        {
            Year = targetYear,
            Month = targetMonth,
            MonthName = firstDayOfMonth.ToString("MMMM yyyy"),
            Days = calendarDays,
            SelectedDate = detail,
            TimeSlots = slots,
            CanGoPrevious = true,
            CanGoNext = true
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleBlock([FromForm] DateTime date, [FromForm] int slotId)
    {
        if (date.Date < DateTime.Today)
        {
            return Json(new { success = false, message = "過去の日付は変更できません。" });
        }

        var isAvailable = await _schedule.IsSlotAvailableAsync(date, slotId);
        if (isAvailable)
        {
            await _schedule.BlockSlotAsync(date, slotId, null);
        }
        else
        {
            await _schedule.UnblockSlotByDateAndSlotAsync(date, slotId);
        }

        return Json(new { success = true, isAvailable = !isAvailable });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> BlockDay([FromForm] DateTime date)
    {
        if (date.Date < DateTime.Today)
        {
            return Json(new { success = false, message = "過去の日付は変更できません。" });
        }

        await _schedule.BlockEntireDayAsync(date);
        return Json(new { success = true });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> OpenDay([FromForm] DateTime date)
    {
        if (date.Date < DateTime.Today)
        {
            return Json(new { success = false, message = "過去の日付は変更できません。" });
        }

        await _schedule.OpenEntireDayAsync(date);
        return Json(new { success = true });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> BulkEdit([FromBody] BulkEditViewModel model)
    {
        if (model.FromDate > model.ToDate)
        {
            return Json(new { success = false, message = "開始日は終了日より前でなければなりません。" });
        }

        if (model.SelectedSlotIds.Count == 0)
        {
            return Json(new { success = false, message = "少なくとも1つの時間枠を選択してください。" });
        }

        await _schedule.BulkUpdateAsync(model.FromDate, model.ToDate, model.SelectedSlotIds, model.Block);
        return Json(new { success = true });
    }

    [HttpGet]
    public async Task<IActionResult> GetDateDetail(DateTime date)
    {
        var detail = await _schedule.GetDateDetailAsync(date);
        return PartialView("_DateDetail", detail);
    }

    private List<CalendarDay> BuildCalendarDays(DateTime firstDayOfMonth, int daysInMonth,
        Dictionary<DateTime, DayStatus> monthStatus, DateTime? selectedDate)
    {
        var days = new List<CalendarDay>();
        var today = DateTime.Today;

        var startDayOfWeek = (int)firstDayOfMonth.DayOfWeek;
        var prevMonth = firstDayOfMonth.AddMonths(-1);
        var prevMonthDays = DateTime.DaysInMonth(prevMonth.Year, prevMonth.Month);

        for (var i = startDayOfWeek - 1; i >= 0; i--)
        {
            var date = new DateTime(prevMonth.Year, prevMonth.Month, prevMonthDays - i);
            days.Add(new CalendarDay
            {
                Date = date,
                DayNumber = date.Day,
                Status = DayStatus.PastDate,
                IsCurrentMonth = false,
                IsPast = true,
                IsSelected = selectedDate?.Date == date.Date,
                IsToday = date.Date == today
            });
        }

        for (var day = 1; day <= daysInMonth; day++)
        {
            var date = new DateTime(firstDayOfMonth.Year, firstDayOfMonth.Month, day);
            var status = monthStatus.GetValueOrDefault(date, DayStatus.FullyAvailable);
            days.Add(new CalendarDay
            {
                Date = date,
                DayNumber = day,
                Status = status,
                IsCurrentMonth = true,
                IsPast = date < today,
                IsSelected = selectedDate?.Date == date.Date,
                IsToday = date.Date == today
            });
        }

        var remainingCells = 42 - days.Count;
        for (var day = 1; day <= remainingCells; day++)
        {
            var nextMonth = firstDayOfMonth.AddMonths(1);
            var date = new DateTime(nextMonth.Year, nextMonth.Month, day);
            days.Add(new CalendarDay
            {
                Date = date,
                DayNumber = day,
                Status = DayStatus.PastDate,
                IsCurrentMonth = false,
                IsPast = true,
                IsSelected = selectedDate?.Date == date.Date,
                IsToday = false
            });
        }

        return days;
    }
}
