using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ecommerce.Data;
using ecommerce.Models.Entities;
using ecommerce.Models.ViewModels;

namespace ecommerce.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class CollectionsController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly IWebHostEnvironment _env;

    public CollectionsController(ApplicationDbContext db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
    }

    public async Task<IActionResult> Index()
    {
        var collections = await _db.Categories
            .Include(c => c.Products)
            .OrderBy(c => c.Name)
            .Select(c => new AdminCollectionListItemViewModel
            {
                Id = c.Id,
                Name = c.Name,
                Slug = c.Slug,
                Description = c.Description,
                ImageUrl = c.ImageUrl,
                ProductCount = c.Products.Count
            })
            .ToListAsync();

        var model = new AdminCollectionListViewModel { Collections = collections };
        return View(model);
    }

    public IActionResult Add()
    {
        return View(new AdminCollectionEditViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(AdminCollectionEditViewModel model, IFormFile? imageFile)
    {
        if (!ModelState.IsValid)
            return View(model);

        if (await _db.Categories.AnyAsync(c => c.Slug == model.Slug))
        {
            ModelState.AddModelError("Slug", "このスラグは既に使用されています。");
            return View(model);
        }

        var category = new Category
        {
            Name = model.Name,
            Slug = model.Slug,
            Description = model.Description
        };

        if (imageFile is not null && imageFile.Length > 0)
        {
            var fileName = await SaveImageAsync(imageFile);
            category.ImageUrl = $"/images/collections/{fileName}";
        }

        _db.Categories.Add(category);
        await _db.SaveChangesAsync();

        TempData["Success"] = $"コレクション「{category.Name}」を作成しました。";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var category = await _db.Categories.FindAsync(id);
        if (category is null)
            return NotFound();

        var model = new AdminCollectionEditViewModel
        {
            Id = category.Id,
            Name = category.Name,
            Slug = category.Slug,
            Description = category.Description,
            ImageUrl = category.ImageUrl
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(AdminCollectionEditViewModel model, IFormFile? imageFile)
    {
        if (!ModelState.IsValid)
            return View(model);

        var category = await _db.Categories.FindAsync(model.Id);
        if (category is null)
            return NotFound();

        if (await _db.Categories.AnyAsync(c => c.Slug == model.Slug && c.Id != model.Id))
        {
            ModelState.AddModelError("Slug", "このスラグは既に使用されています。");
            return View(model);
        }

        category.Name = model.Name;
        category.Slug = model.Slug;
        category.Description = model.Description;

        if (imageFile is not null && imageFile.Length > 0)
        {
            if (!string.IsNullOrEmpty(category.ImageUrl))
            {
                var oldPath = _env.WebRootPath + category.ImageUrl;
                if (System.IO.File.Exists(oldPath))
                    System.IO.File.Delete(oldPath);
            }

            var fileName = await SaveImageAsync(imageFile);
            category.ImageUrl = $"/images/collections/{fileName}";
        }

        await _db.SaveChangesAsync();

        TempData["Success"] = $"コレクション「{category.Name}」を更新しました。";
        return RedirectToAction(nameof(Index));
    }

    private async Task<string> SaveImageAsync(IFormFile file)
    {
        var uploadsDir = Path.Combine(_env.WebRootPath, "images", "collections");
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
}