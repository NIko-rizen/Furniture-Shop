using Microsoft.EntityFrameworkCore;
using ecommerce.Data;
using ecommerce.Models.Entities;

namespace ecommerce.Services;

public class SettingsService : ISettingsService
{
    private readonly ApplicationDbContext _db;

    public SettingsService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<string?> GetAsync(string key)
    {
        return (await _db.SiteSettings.FirstOrDefaultAsync(s => s.Key == key))?.Value;
    }

    public async Task<Dictionary<string, string?>> GetAllAsync()
    {
        return await _db.SiteSettings.ToDictionaryAsync(s => s.Key, s => s.Value);
    }

    public async Task SetAsync(string key, string? value)
    {
        var setting = await _db.SiteSettings.FirstOrDefaultAsync(s => s.Key == key);
        if (setting is not null)
        {
            setting.Value = value;
            await _db.SaveChangesAsync();
        }
    }

    public async Task UpsertAsync(string key, string? value)
    {
        var existing = await _db.SiteSettings.FirstOrDefaultAsync(s => s.Key == key);
        if (existing is null)
        {
            _db.SiteSettings.Add(new SiteSetting { Key = key, Value = value });
        }
        else
        {
            existing.Value = value;
        }
        await _db.SaveChangesAsync();
    }
}
