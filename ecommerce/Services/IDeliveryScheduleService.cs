using ecommerce.Models.Entities;
using ecommerce.Models.Enums;
using ecommerce.Models.ViewModels;

namespace ecommerce.Services;

public interface IDeliveryScheduleService
{
    Task<List<DeliveryTimeSlot>> GetTimeSlotsAsync();
    Task<DeliveryTimeSlot?> GetTimeSlotByIdAsync(int id);
    Task<DeliveryTimeSlot> CreateTimeSlotAsync(string name, TimeSpan startTime, TimeSpan endTime, int sortOrder);
    Task UpdateTimeSlotAsync(int id, string name, TimeSpan startTime, TimeSpan endTime, int sortOrder);
    Task DeleteTimeSlotAsync(int id);
    Task<bool> IsSlotAvailableAsync(DateTime date, int slotId);
    Task<List<DeliveryTimeSlot>> GetAvailableSlotsForDateAsync(DateTime date);
    Task BlockSlotAsync(DateTime date, int slotId, string? reason);
    Task UnblockSlotAsync(int blockedSlotId);
    Task<List<BlockedDeliverySlot>> GetBlockedSlotsAsync(DateTime start, DateTime end);
    Task<Dictionary<DateTime, List<int>>> GetBlockedSlotIdsByDateAsync(DateTime start, DateTime end);
    Task<Dictionary<DateTime, DayStatus>> GetMonthStatusAsync(int year, int month);
    Task<List<SlotToggleViewModel>> GetDateSlotStatesAsync(DateTime date);
    Task BulkUpdateAsync(DateTime from, DateTime to, List<int> slotIds, bool block);
    Task BlockEntireDayAsync(DateTime date);
    Task OpenEntireDayAsync(DateTime date);
    Task<DateDetailViewModel> GetDateDetailAsync(DateTime date);
    Task UnblockSlotByDateAndSlotAsync(DateTime date, int slotId);
    Task<DateTime?> GetNextAvailableDateAsync(DateTime fromDate);
    Task<bool> HasAvailableSlotsOnDateAsync(DateTime date);
}
