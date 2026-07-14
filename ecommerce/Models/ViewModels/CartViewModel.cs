namespace ecommerce.Models.ViewModels;

public class CartViewModel
{
    public List<CartItemViewModel> Items { get; set; } = [];
    public List<CartItemViewModel> UnavailableItems { get; set; } = [];
    public decimal Subtotal { get; set; }
}

public class CartItemViewModel
{
    public int ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public string? ImageUrl { get; set; }
    public decimal LineTotal { get; set; }
}
