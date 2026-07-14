using ecommerce.Models.Entities;

namespace ecommerce.Models.ViewModels;

public class CollectionsIndexViewModel
{
    public List<ProductViewModel> Products { get; set; } = [];
    public List<Category> Categories { get; set; } = [];
    public int? CategoryId { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public string SortBy { get; set; } = "newest";
    public int Page { get; set; } = 1;
    public int TotalPages { get; set; }
    public int TotalItems { get; set; }
}
