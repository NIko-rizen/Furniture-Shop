using System.ComponentModel.DataAnnotations;

namespace ecommerce.Models.Entities;

public class CartEntity
{
    [Key]
    public Guid Id { get; set; }

    public string? ApplicationUserId { get; set; }

    public string? GuestId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public ApplicationUser? ApplicationUser { get; set; }

    public ICollection<CartItemEntity> CartItems { get; set; } = new List<CartItemEntity>();
}
