using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace ecommerce.Models.ViewModels;

public class AdminSettingsViewModel
{
    public string? HeroImageUrl { get; set; }
    public string? BannerImageUrl { get; set; }
    public IFormFile? HeroImageFile { get; set; }
    public IFormFile? BannerImageFile { get; set; }

    [MaxLength(100)]
    public string? BrandName { get; set; }

    [MaxLength(500)]
    public string? BrandDescription { get; set; }

    [MaxLength(500)]
    public string? FacebookUrl { get; set; }

    [MaxLength(500)]
    public string? InstagramUrl { get; set; }

    [MaxLength(500)]
    public string? PinterestUrl { get; set; }

    [MaxLength(500)]
    public string? TwitterUrl { get; set; }

    [MaxLength(200)]
    public string? ContactEmail { get; set; }

    [MaxLength(50)]
    public string? ContactPhone { get; set; }

    [MaxLength(200)]
    public string? CopyrightText { get; set; }
}
