namespace ecommerce.Services;

public interface ISettingsService
{
    Task<string?> GetAsync(string key);
    Task<Dictionary<string, string?>> GetAllAsync();
    Task SetAsync(string key, string? value);
    Task UpsertAsync(string key, string? value);
}
