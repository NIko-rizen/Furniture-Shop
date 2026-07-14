namespace ecommerce.Models;

public class Cart
{
    public List<CartItem> Items { get; set; } = [];
    public decimal Subtotal => Items.Sum(i => i.LineTotal);
}

public class CartItem
{
    public int ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public string? ImageUrl { get; set; }
    public decimal LineTotal => Price * Quantity;
}
