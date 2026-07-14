namespace ecommerce.Models.ViewModels;

public class AdminProductListViewModel
{
    public List<AdminProductListItemViewModel> Products { get; set; } = [];
}

public class AdminProductListItemViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public string? CategoryName { get; set; }
    public bool IsActive { get; set; }
    public bool IsFeatured { get; set; }
    public string? ImageUrl { get; set; }
}