using System.ComponentModel.DataAnnotations;

namespace ecommerce.Models.Entities;

public class BlockedDeliverySlot
{
    public int Id { get; set; }

    [Required]
    public DateTime Date { get; set; }

    public int DeliveryTimeSlotId { get; set; }

    public DeliveryTimeSlot TimeSlot { get; set; } = null!;

    [MaxLength(500)]
    public string? Reason { get; set; }
}
