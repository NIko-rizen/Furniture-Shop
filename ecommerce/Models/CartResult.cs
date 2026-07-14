namespace ecommerce.Models;

public class CartResult
{
    public Cart Available { get; set; } = new();
    public Cart Unavailable { get; set; } = new();
}
