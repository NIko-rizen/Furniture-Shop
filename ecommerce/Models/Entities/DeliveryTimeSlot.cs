using System.ComponentModel.DataAnnotations;

namespace ecommerce.Models.Entities;

public class DeliveryTimeSlot
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }

    public int SortOrder { get; set; }

    public string Display => $"{Name} ({StartTime:hh\\:mm} - {EndTime:hh\\:mm})";
}
