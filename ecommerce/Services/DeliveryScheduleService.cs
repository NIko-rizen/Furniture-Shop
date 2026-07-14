using ecommerce.Data;
using ecommerce.Models.Entities;
using ecommerce.Models.Enums;
using ecommerce.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace ecommerce.Services;

public class DeliveryScheduleService : IDeliveryScheduleService
{
    private readonly ApplicationDbContext _db;

    public DeliveryScheduleService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<List<DeliveryTimeSlot>> GetTimeSlotsAsync()
    {
        return await _db.DeliveryTimeSlots
            .OrderBy(s => s.SortOrder)
            .ToListAsync();
    }

    public async Task<DeliveryTimeSlot?> GetTimeSlotByIdAsync(int id)
    {
        return await _db.DeliveryTimeSlots.FindAsync(id);
    }

    public async Task<DeliveryTimeSlot> CreateTimeSlotAsync(string name, TimeSpan startTime, TimeSpan endTime, int sortOrder)
    {
        var slot = new DeliveryTimeSlot
        {
            Name = name,
            StartTime = startTime,
            EndTime = endTime,
            SortOrder = sortOrder
        };
        _db.DeliveryTimeSlots.Add(slot);
        await _db.SaveChangesAsync();
        return slot;
    }

    public async Task UpdateTimeSlotAsync(int id, string name, TimeSpan startTime, TimeSpan endTime, int sortOrder)
    {
        var slot = await _db.DeliveryTimeSlots.FindAsync(id);
        if (slot is null) return;
        slot.Name = name;
        slot.StartTime = startTime;
        slot.EndTime = endTime;
        slot.SortOrder = sortOrder;
        await _db.SaveChangesAsync();
    }

    public async Task DeleteTimeSlotAsync(int id)
    {
        var slot = await _db.DeliveryTimeSlots.FindAsync(id);
        if (slot is null) return;
        _db.DeliveryTimeSlots.Remove(slot);
        await _db.SaveChangesAsync();
    }

    public async Task<bool> IsSlotAvailableAsync(DateTime date, int slotId)
    {
        return !await _db.BlockedDeliverySlots
            .AnyAsync(b => b.Date.Date == date.Date && b.DeliveryTimeSlotId == slotId);
    }

    public async Task<List<DeliveryTimeSlot>> GetAvailableSlotsForDateAsync(DateTime date)
    {
        var blockedSlotIds = await _db.BlockedDeliverySlots
            .Where(b => b.Date.Date == date.Date)
            .Select(b => b.DeliveryTimeSlotId)
            .ToListAsync();

        return await _db.DeliveryTimeSlots
            .Where(s => !blockedSlotIds.Contains(s.Id))
            .OrderBy(s => s.SortOrder)
            .ToListAsync();
    }

    public async Task BlockSlotAsync(DateTime date, int slotId, string? reason)
    {
        var alreadyBlocked = await _db.BlockedDeliverySlots
            .AnyAsync(b => b.Date.Date == date.Date && b.DeliveryTimeSlotId == slotId);
        if (alreadyBlocked) return;

        _db.BlockedDeliverySlots.Add(new BlockedDeliverySlot
        {
            Date = date.Date,
            DeliveryTimeSlotId = slotId,
            Reason = reason
        });
        await _db.SaveChangesAsync();
    }

    public async Task UnblockSlotAsync(int blockedSlotId)
    {
        var blocked = await _db.BlockedDeliverySlots.FindAsync(blockedSlotId);
        if (blocked is null) return;
        _db.BlockedDeliverySlots.Remove(blocked);
        await _db.SaveChangesAsync();
    }

    public async Task<List<BlockedDeliverySlot>> GetBlockedSlotsAsync(DateTime start, DateTime end)
    {
        return await _db.BlockedDeliverySlots
            .Include(b => b.TimeSlot)
            .Where(b => b.Date.Date >= start.Date && b.Date.Date <= end.Date)
            .OrderBy(b => b.Date)
            .ThenBy(b => b.TimeSlot.SortOrder)
            .ToListAsync();
    }

    public async Task<Dictionary<DateTime, List<int>>> GetBlockedSlotIdsByDateAsync(DateTime start, DateTime end)
    {
        return await _db.BlockedDeliverySlots
            .Where(b => b.Date.Date >= start.Date && b.Date.Date <= end.Date)
            .GroupBy(b => b.Date.Date)
            .ToDictionaryAsync(g => g.Key, g => g.Select(b => b.DeliveryTimeSlotId).ToList());
    }

    public async Task<Dictionary<DateTime, DayStatus>> GetMonthStatusAsync(int year, int month)
    {
        var totalSlots = await _db.DeliveryTimeSlots.CountAsync();
        var firstDay = new DateTime(year, month, 1);
        var lastDay = firstDay.AddMonths(1).AddDays(-1);

        var blockedCounts = await _db.BlockedDeliverySlots
            .Where(b => b.Date.Date >= firstDay && b.Date.Date <= lastDay)
            .GroupBy(b => b.Date.Date)
            .Select(g => new { Date = g.Key, Count = g.Count() })
            .ToListAsync();

        var result = new Dictionary<DateTime, DayStatus>();

        for (var d = firstDay; d <= lastDay; d = d.AddDays(1))
        {
            var blocked = blockedCounts.FirstOrDefault(b => b.Date == d);
            if (d < DateTime.Today)
            {
                result[d] = DayStatus.PastDate;
            }
            else if (blocked is null)
            {
                result[d] = DayStatus.FullyAvailable;
            }
            else if (blocked.Count >= totalSlots)
            {
                result[d] = DayStatus.FullyBlocked;
            }
            else
            {
                result[d] = DayStatus.PartiallyAvailable;
            }
        }

        return result;
    }

    public async Task<List<SlotToggleViewModel>> GetDateSlotStatesAsync(DateTime date)
    {
        var blockedIds = await _db.BlockedDeliverySlots
            .Where(b => b.Date.Date == date.Date)
            .Select(b => b.DeliveryTimeSlotId)
            .ToListAsync();

        return await _db.DeliveryTimeSlots
            .OrderBy(s => s.SortOrder)
            .Select(s => new SlotToggleViewModel
            {
                SlotId = s.Id,
                Name = s.Name,
                DisplayTime = s.StartTime.ToString(@"hh\:mm") + " - " + s.EndTime.ToString(@"hh\:mm"),
                IsAvailable = !blockedIds.Contains(s.Id)
            })
            .ToListAsync();
    }

    public async Task<DateDetailViewModel> GetDateDetailAsync(DateTime date)
    {
        var slots = await GetDateSlotStatesAsync(date);
        var totalSlots = slots.Count;
        var blockedCount = slots.Count(s => !s.IsAvailable);

        DayStatus status;
        if (date.Date < DateTime.Today)
            status = DayStatus.PastDate;
        else if (blockedCount == 0)
            status = DayStatus.FullyAvailable;
        else if (blockedCount >= totalSlots)
            status = DayStatus.FullyBlocked;
        else
            status = DayStatus.PartiallyAvailable;

        return new DateDetailViewModel
        {
            Date = date,
            DayOfWeek = date.ToString("dddd"),
            FormattedDate = date.ToString("MMMM d, yyyy"),
            CurrentStatus = status,
            Slots = slots
        };
    }

    public async Task BulkUpdateAsync(DateTime from, DateTime to, List<int> slotIds, bool block)
    {
        var current = from.Date;
        while (current <= to.Date)
        {
            foreach (var slotId in slotIds)
            {
                if (block)
                {
                    await BlockSlotAsync(current, slotId, null);
                }
                else
                {
                    await UnblockSlotByDateAndSlotAsync(current, slotId);
                }
            }
            current = current.AddDays(1);
        }
    }

    public async Task BlockEntireDayAsync(DateTime date)
    {
        var slots = await _db.DeliveryTimeSlots.ToListAsync();
        foreach (var slot in slots)
        {
            await BlockSlotAsync(date, slot.Id, null);
        }
    }

    public async Task OpenEntireDayAsync(DateTime date)
    {
        var blocked = await _db.BlockedDeliverySlots
            .Where(b => b.Date.Date == date.Date)
            .ToListAsync();

        _db.BlockedDeliverySlots.RemoveRange(blocked);
        await _db.SaveChangesAsync();
    }

    public async Task UnblockSlotByDateAndSlotAsync(DateTime date, int slotId)
    {
        var blocked = await _db.BlockedDeliverySlots
            .FirstOrDefaultAsync(b => b.Date.Date == date.Date && b.DeliveryTimeSlotId == slotId);
        if (blocked is not null)
        {
            _db.BlockedDeliverySlots.Remove(blocked);
            await _db.SaveChangesAsync();
        }
    }

    public async Task<DateTime?> GetNextAvailableDateAsync(DateTime fromDate)
    {
        var totalSlots = await _db.DeliveryTimeSlots.CountAsync();
        if (totalSlots == 0) return null;

        var endDate = fromDate.AddDays(60);

        var blockedCounts = await _db.BlockedDeliverySlots
            .Where(b => b.Date.Date >= fromDate.Date && b.Date.Date <= endDate.Date)
            .GroupBy(b => b.Date.Date)
            .Select(g => new { Date = g.Key, Count = g.Count() })
            .ToListAsync();

        for (var d = fromDate.Date; d <= endDate.Date; d = d.AddDays(1))
        {
            var blocked = blockedCounts.FirstOrDefault(b => b.Date == d);
            var blockedCount = blocked?.Count ?? 0;
            if (blockedCount < totalSlots)
                return d;
        }

        return null;
    }

    public async Task<bool> HasAvailableSlotsOnDateAsync(DateTime date)
    {
        var totalSlots = await _db.DeliveryTimeSlots.CountAsync();
        if (totalSlots == 0) return false;

        var blockedCount = await _db.BlockedDeliverySlots
            .CountAsync(b => b.Date.Date == date.Date);

        return blockedCount < totalSlots;
    }
}
