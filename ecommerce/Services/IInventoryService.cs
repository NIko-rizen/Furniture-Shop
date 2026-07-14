namespace ecommerce.Services;

public interface IInventoryService
{
    Task<bool> CheckAvailableStockAsync(int productId, int quantity);
    Task ReserveStockAsync(int productId, int quantity);
    Task RestoreStockAsync(int productId, int quantity);
}
