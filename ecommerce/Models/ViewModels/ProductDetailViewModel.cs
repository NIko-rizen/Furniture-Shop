namespace ecommerce.Models.ViewModels;

public class ProductDetailViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Description { get; set; } = string.Empty;
    public string? Material { get; set; }
    public string? Color { get; set; }
    public string? Dimensions { get; set; }
    public decimal? Weight { get; set; }
    public int Stock { get; set; }
    public bool InStock => Stock > 0;
    public string? CategoryName { get; set; }
    public string? CategorySlug { get; set; }
    public List<string> ImageUrls { get; set; } = [];
}
