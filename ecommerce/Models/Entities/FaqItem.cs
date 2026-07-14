using System.ComponentModel.DataAnnotations;

namespace ecommerce.Models.Entities;

public class FaqItem
{
    public int Id { get; set; }

    public int CategoryId { get; set; }

    [Required]
    [MaxLength(500)]
    public string Question { get; set; } = string.Empty;

    [Required]
    public string Answer { get; set; } = string.Empty;

    public FaqCategory Category { get; set; } = null!;
}
