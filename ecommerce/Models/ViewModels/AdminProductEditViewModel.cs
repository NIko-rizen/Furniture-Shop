using System.ComponentModel.DataAnnotations;

namespace ecommerce.Models.ViewModels;

public class AdminProductEditViewModel
{
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    [Required]
    [Range(0.01, double.MaxValue)]
    public decimal Price { get; set; }

    [Required]
    [Range(0, int.MaxValue)]
    public int Stock { get; set; }

    [Range(0, double.MaxValue)]
    public decimal? Weight { get; set; }

    [MaxLength(100)]
    public string? Dimensions { get; set; }

    [MaxLength(100)]
    public string? Material { get; set; }

    [MaxLength(50)]
    public string? Color { get; set; }

    [Required]
    public int CategoryId { get; set; }

    public bool IsActive { get; set; } = true;

    public bool IsFeatured { get; set; }

    public List<AdminProductImageViewModel> ExistingImages { get; set; } = [];

    public List<CategoryOption> Categories { get; set; } = [];
}

public class AdminProductImageViewModel
{
    public int Id { get; set; }
    public string Url { get; set; } = string.Empty;
}

public class CategoryOption
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}