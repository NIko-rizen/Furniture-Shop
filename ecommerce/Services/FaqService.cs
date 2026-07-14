using Microsoft.EntityFrameworkCore;
using ecommerce.Data;
using ecommerce.Models.Entities;

namespace ecommerce.Services;

public class FaqService : IFaqService
{
    private readonly ApplicationDbContext _db;

    public FaqService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<List<FaqCategory>> GetAllAsync()
    {
        return await _db.FaqCategories
            .Include(c => c.Items)
            .OrderBy(c => c.Name)
            .ToListAsync();
    }

    public async Task<FaqCategory?> GetCategoryByIdAsync(int id)
    {
        return await _db.FaqCategories
            .Include(c => c.Items)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<FaqItem?> GetItemByIdAsync(int id)
    {
        return await _db.FaqItems
            .Include(i => i.Category)
            .FirstOrDefaultAsync(i => i.Id == id);
    }

    public async Task CreateCategoryAsync(FaqCategory category)
    {
        _db.FaqCategories.Add(category);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateCategoryAsync(FaqCategory category)
    {
        _db.FaqCategories.Update(category);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteCategoryAsync(int id)
    {
        var category = await _db.FaqCategories
            .Include(c => c.Items)
            .FirstOrDefaultAsync(c => c.Id == id);
        if (category is null) return;

        _db.FaqItems.RemoveRange(category.Items);
        _db.FaqCategories.Remove(category);
        await _db.SaveChangesAsync();
    }

    public async Task CreateItemAsync(FaqItem item)
    {
        _db.FaqItems.Add(item);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateItemAsync(FaqItem item)
    {
        _db.FaqItems.Update(item);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteItemAsync(int id)
    {
        var item = await _db.FaqItems.FindAsync(id);
        if (item is null) return;

        _db.FaqItems.Remove(item);
        await _db.SaveChangesAsync();
    }
}
