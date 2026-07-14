using ecommerce.Models.Entities;

namespace ecommerce.Models.ViewModels;

public class HomeViewModel
{
    public List<Category> Categories { get; set; } = [];
    public List<ProductViewModel> FeaturedProducts { get; set; } = [];
    public string? HeroImageUrl { get; set; }
    public string? BannerImageUrl { get; set; }
}
