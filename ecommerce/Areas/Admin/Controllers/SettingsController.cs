using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ecommerce.Data;
using ecommerce.Models.ViewModels;
using ecommerce.Services;

namespace ecommerce.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class SettingsController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly IWebHostEnvironment _env;
    private readonly ISettingsService _settings;

    public SettingsController(ApplicationDbContext db, IWebHostEnvironment env, ISettingsService settings)
    {
        _db = db;
        _env = env;
        _settings = settings;
    }

    public async Task<IActionResult> Index()
    {
        var all = await _db.SiteSettings.ToListAsync();

        string? Get(string key) => all.FirstOrDefault(s => s.Key == key)?.Value;

        var model = new AdminSettingsViewModel
        {
            HeroImageUrl = Get("HeroImageUrl"),
            BannerImageUrl = Get("BannerImageUrl"),
            BrandName = Get("BrandName"),
            BrandDescription = Get("BrandDescription"),
            FacebookUrl = Get("FacebookUrl"),
            InstagramUrl = Get("InstagramUrl"),
            PinterestUrl = Get("PinterestUrl"),
            TwitterUrl = Get("TwitterUrl"),
            ContactEmail = Get("ContactEmail"),
            ContactPhone = Get("ContactPhone"),
            CopyrightText = Get("CopyrightText")
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(AdminSettingsViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var existingSettings = await _db.SiteSettings.ToListAsync();
        var oldHero = existingSettings.FirstOrDefault(s => s.Key == "HeroImageUrl")?.Value;
        var oldBanner = existingSettings.FirstOrDefault(s => s.Key == "BannerImageUrl")?.Value;

        var heroUrl = oldHero;
        var bannerUrl = oldBanner;

        if (model.HeroImageFile is not null && model.HeroImageFile.Length > 0)
        {
            var fileName = await SaveImageAsync(model.HeroImageFile);
            heroUrl = $"/images/{fileName}";
            DeleteOldImage(oldHero);
        }

        if (model.BannerImageFile is not null && model.BannerImageFile.Length > 0)
        {
            var fileName = await SaveImageAsync(model.BannerImageFile);
            bannerUrl = $"/images/{fileName}";
            DeleteOldImage(oldBanner);
        }

        await UpsertSetting("HeroImageUrl", heroUrl);
        await UpsertSetting("BannerImageUrl", bannerUrl);

        await _settings.UpsertAsync("BrandName", model.BrandName);
        await _settings.UpsertAsync("BrandDescription", model.BrandDescription);
        await _settings.UpsertAsync("FacebookUrl", model.FacebookUrl);
        await _settings.UpsertAsync("InstagramUrl", model.InstagramUrl);
        await _settings.UpsertAsync("PinterestUrl", model.PinterestUrl);
        await _settings.UpsertAsync("TwitterUrl", model.TwitterUrl);
        await _settings.UpsertAsync("ContactEmail", model.ContactEmail);
        await _settings.UpsertAsync("ContactPhone", model.ContactPhone);
        await _settings.UpsertAsync("CopyrightText", model.CopyrightText);

        TempData["Success"] = "設定を保存しました。";
        return RedirectToAction(nameof(Index));
    }

    private async Task<string> SaveImageAsync(IFormFile file)
    {
        var uploadsDir = Path.Combine(_env.WebRootPath, "images");
        Directory.CreateDirectory(uploadsDir);

        var ext = Path.GetExtension(file.FileName);
        var fileName = $"{Guid.NewGuid()}{ext}";
        var filePath = Path.Combine(uploadsDir, fileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        return fileName;
    }

    private void DeleteOldImage(string? path)
    {
        if (string.IsNullOrEmpty(path))
            return;

        var fullPath = _env.WebRootPath + path;
        if (System.IO.File.Exists(fullPath))
            System.IO.File.Delete(fullPath);
    }

    private async Task UpsertSetting(string key, string? value)
    {
        var existing = await _db.SiteSettings.FirstOrDefaultAsync(s => s.Key == key);
        if (existing is null)
        {
            _db.SiteSettings.Add(new Models.Entities.SiteSetting { Key = key, Value = value });
        }
        else
        {
            existing.Value = value;
        }
        await _db.SaveChangesAsync();
    }
}
