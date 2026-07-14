namespace ecommerce.Models.ViewModels;

public class LayoutSettingsViewModel
{
    public string BrandName { get; set; } = "Osaka Taiko";
    public string BrandDescription { get; set; } = "一つひとつ丁寧に作られた、長く愛せる家具をすべての部屋に。";
    public string? FacebookUrl { get; set; }
    public string? InstagramUrl { get; set; }
    public string? PinterestUrl { get; set; }
    public string? TwitterUrl { get; set; }
    public string? ContactEmail { get; set; }
    public string? ContactPhone { get; set; }
    public string CopyrightText { get; set; } = "全著作権所有。";
}
