using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ecommerce.Data;
using ecommerce.Models.Entities;
using ecommerce.Models.ViewModels;

namespace ecommerce.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class ProductsController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly IWebHostEnvironment _env;

    public ProductsController(ApplicationDbContext db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
    }

    public async Task<IActionResult> Index()
    {
        var products = await _db.Products
            .Include(p => p.Category)
            .Include(p => p.Images)
            .OrderByDescending(p => p.Id)
            .Select(p => new AdminProductListItemViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Stock = p.Stock,
                CategoryName = p.Category.Name,
                IsActive = p.IsActive,
                IsFeatured = p.IsFeatured,
                ImageUrl = p.Images.Select(i => i.Url).FirstOrDefault()
            })
            .ToListAsync();

        var model = new AdminProductListViewModel { Products = products };
        return View(model);
    }

    public async Task<IActionResult> Add()
    {
        var model = new AdminProductEditViewModel
        {
            Categories = await GetCategoryOptions()
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(AdminProductEditViewModel model, List<IFormFile> images)
    {
        if (!ModelState.IsValid)
        {
            model.Categories = await GetCategoryOptions();
            return View(model);
        }

        var categoryExists = await _db.Categories.AnyAsync(c => c.Id == model.CategoryId);
        if (!categoryExists)
        {
            ModelState.AddModelError("CategoryId", "選択されたカテゴリは存在しません。");
            model.Categories = await GetCategoryOptions();
            return View(model);
        }

        var product = new Product
        {
            Name = model.Name,
            Description = model.Description,
            Price = model.Price,
            Stock = model.Stock,
            Weight = model.Weight,
            Dimensions = model.Dimensions,
            Material = model.Material,
            Color = model.Color,
            CategoryId = model.CategoryId,
            IsActive = model.IsActive,
            IsFeatured = model.IsFeatured
        };

        _db.Products.Add(product);
        await _db.SaveChangesAsync();

        await SaveImagesAsync(product.Id, images);

        TempData["Success"] = $"商品「{product.Name}」を作成しました。";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var product = await _db.Products.Include(p => p.Images).FirstOrDefaultAsync(p => p.Id == id);
        if (product is null)
            return NotFound();

        var model = new AdminProductEditViewModel
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            Stock = product.Stock,
            Weight = product.Weight,
            Dimensions = product.Dimensions,
            Material = product.Material,
            Color = product.Color,
            CategoryId = product.CategoryId,
            IsActive = product.IsActive,
            IsFeatured = product.IsFeatured,
            ExistingImages = product.Images.Select(i => new AdminProductImageViewModel
            {
                Id = i.Id,
                Url = i.Url
            }).ToList(),
            Categories = await GetCategoryOptions()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(AdminProductEditViewModel model, List<IFormFile> newImages)
    {
        if (!ModelState.IsValid)
        {
            model.ExistingImages = await LoadExistingImagesAsync(model.Id);
            model.Categories = await GetCategoryOptions();
            return View(model);
        }

        var product = await _db.Products.Include(p => p.Images).FirstOrDefaultAsync(p => p.Id == model.Id);
        if (product is null)
            return NotFound();

        var categoryExists = await _db.Categories.AnyAsync(c => c.Id == model.CategoryId);
        if (!categoryExists)
        {
            ModelState.AddModelError("CategoryId", "選択されたカテゴリは存在しません。");
            model.ExistingImages = await LoadExistingImagesAsync(model.Id);
            model.Categories = await GetCategoryOptions();
            return View(model);
        }

        product.Name = model.Name;
        product.Description = model.Description;
        product.Price = model.Price;
        product.Stock = model.Stock;
        product.Weight = model.Weight;
        product.Dimensions = model.Dimensions;
        product.Material = model.Material;
        product.Color = model.Color;
        product.CategoryId = model.CategoryId;
        product.IsActive = model.IsActive;
        product.IsFeatured = model.IsFeatured;

        await _db.SaveChangesAsync();

        await SaveImagesAsync(product.Id, newImages);

        TempData["Success"] = $"商品「{product.Name}」を更新しました。";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteImage(int imageId, int productId)
    {
        var image = await _db.ProductImages.FindAsync(imageId);
        if (image is not null)
        {
            var filePath = _env.WebRootPath + image.Url;
            if (System.IO.File.Exists(filePath))
                System.IO.File.Delete(filePath);

            _db.ProductImages.Remove(image);
            await _db.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Edit), new { id = productId });
    }

    private async Task<List<AdminProductImageViewModel>> LoadExistingImagesAsync(int productId)
    {
        return await _db.ProductImages
            .Where(pi => pi.ProductId == productId)
            .Select(pi => new AdminProductImageViewModel { Id = pi.Id, Url = pi.Url })
            .ToListAsync();
    }

    private async Task SaveImagesAsync(int productId, List<IFormFile> images)
    {
        if (images is null || images.Count == 0)
            return;

        var uploadDir = Path.Combine(_env.WebRootPath, "images", "products");
        Directory.CreateDirectory(uploadDir);

        foreach (var file in images)
        {
            if (file.Length == 0)
                continue;

            var ext = Path.GetExtension(file.FileName);
            var fileName = $"{Guid.NewGuid()}{ext}";
            var filePath = Path.Combine(uploadDir, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            _db.ProductImages.Add(new ProductImage
            {
                ProductId = productId,
                Url = $"/images/products/{fileName}"
            });
        }

        await _db.SaveChangesAsync();
    }

    private async Task<List<CategoryOption>> GetCategoryOptions()
    {
        return await _db.Categories
            .OrderBy(c => c.Name)
            .Select(c => new CategoryOption { Id = c.Id, Name = c.Name })
            .ToListAsync();
    }
}