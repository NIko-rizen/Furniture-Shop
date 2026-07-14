using System.ComponentModel.DataAnnotations;

namespace ecommerce.Models.Entities;

public class ProductImage
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    [Required]
    [MaxLength(500)]
    public string Url { get; set; } = string.Empty;

    public Product Product { get; set; } = null!;
}
