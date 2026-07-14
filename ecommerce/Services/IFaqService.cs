using ecommerce.Models.Entities;

namespace ecommerce.Services;

public interface IFaqService
{
    Task<List<FaqCategory>> GetAllAsync();
    Task<FaqCategory?> GetCategoryByIdAsync(int id);
    Task<FaqItem?> GetItemByIdAsync(int id);
    Task CreateCategoryAsync(FaqCategory category);
    Task UpdateCategoryAsync(FaqCategory category);
    Task DeleteCategoryAsync(int id);
    Task CreateItemAsync(FaqItem item);
    Task UpdateItemAsync(FaqItem item);
    Task DeleteItemAsync(int id);
}
