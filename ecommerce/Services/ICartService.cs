using ecommerce.Models;

namespace ecommerce.Services;

public interface ICartService
{
    Cart GetCart();
    CartResult GetCartWithStockCheck();
    void AddItem(int productId, string name, decimal price, string? imageUrl, int quantity = 1);
    void UpdateQuantity(int productId, int quantity);
    void RemoveItem(int productId);
    void Clear();
    int GetItemCount();
}
