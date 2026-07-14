using System.ComponentModel.DataAnnotations;

namespace ecommerce.Models.Entities;

public class FaqCategory
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public List<FaqItem> Items { get; set; } = new();
}
