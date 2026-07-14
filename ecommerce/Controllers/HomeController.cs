using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ecommerce.Data;
using ecommerce.Models;
using ecommerce.Models.ViewModels;
using ecommerce.Services;
using Microsoft.EntityFrameworkCore;

namespace ecommerce.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly ApplicationDbContext _db;
    private readonly IFaqService _faq;

    public HomeController(ILogger<HomeController> logger, ApplicationDbContext db, IFaqService faq)
    {
        _logger = logger;
        _db = db;
        _faq = faq;
    }

    public async Task<IActionResult> Index()
    {
        var categories = await _db.Categories.ToListAsync();

        var featuredProducts = await _db.Products
            .Where(p => p.IsActive && p.IsFeatured && p.Images.Count > 0)
            .OrderBy(p => p.Id)
            .Take(6)
            .Select(p => new ProductViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                ImageUrl = p.Images.First().Url,
                InStock = p.Stock > 0
            })
            .ToListAsync();

        var settings = await _db.SiteSettings.ToListAsync();

        var model = new HomeViewModel
        {
            Categories = categories,
            FeaturedProducts = featuredProducts,
            HeroImageUrl = settings.FirstOrDefault(s => s.Key == "HeroImageUrl")?.Value,
            BannerImageUrl = settings.FirstOrDefault(s => s.Key == "BannerImageUrl")?.Value
        };

        return View(model);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    public IActionResult Contact()
    {
        return View();
    }

    public IActionResult About()
    {
        return View();
    }

    public async Task<IActionResult> Faq()
    {
        var categories = await _faq.GetAllAsync();
        return View(categories);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
