using Microsoft.EntityFrameworkCore;
using ecommerce.Data;

namespace ecommerce.Services;

public class InventoryService : IInventoryService
{
    private readonly ApplicationDbContext _db;

    public InventoryService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<bool> CheckAvailableStockAsync(int productId, int quantity)
    {
        var product = await _db.Products
            .Where(p => p.IsActive)
            .FirstOrDefaultAsync(p => p.Id == productId);

        return product is not null && product.Stock >= quantity;
    }

    public async Task ReserveStockAsync(int productId, int quantity)
    {
        var product = await _db.Products.FirstOrDefaultAsync(p => p.Id == productId);
        if (product is null) return;

        product.Stock -= quantity;
    }

    public async Task RestoreStockAsync(int productId, int quantity)
    {
        var product = await _db.Products.FirstOrDefaultAsync(p => p.Id == productId);
        if (product is null) return;

        product.Stock += quantity;
    }
}
