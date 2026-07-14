using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using ecommerce.Services;
using ecommerce.Models.ViewModels;

namespace ecommerce.Controllers;

public class CartController : Controller
{
    private readonly ICartService _cart;

    public CartController(ICartService cart)
    {
        _cart = cart;
    }

    public override void OnActionExecuting(ActionExecutingContext context)
    {
        if (User.IsInRole("Admin"))
        {
            context.Result = Forbid();
            return;
        }
        base.OnActionExecuting(context);
    }

    public IActionResult Index()
    {
        var result = _cart.GetCartWithStockCheck();

        var model = new CartViewModel
        {
            Items = result.Available.Items.Select(i => new CartItemViewModel
            {
                ProductId = i.ProductId,
                Name = i.Name,
                Price = i.Price,
                Quantity = i.Quantity,
                ImageUrl = i.ImageUrl,
                LineTotal = i.LineTotal
            }).ToList(),
            UnavailableItems = result.Unavailable.Items.Select(i => new CartItemViewModel
            {
                ProductId = i.ProductId,
                Name = i.Name,
                Price = i.Price,
                Quantity = i.Quantity,
                ImageUrl = i.ImageUrl,
                LineTotal = i.LineTotal
            }).ToList(),
            Subtotal = result.Available.Subtotal
        };

        return View(model);
    }

    [HttpPost]
    public IActionResult Add(int productId, string name, decimal price, string? imageUrl, int quantity = 1)
    {
        _cart.AddItem(productId, name, price, imageUrl, quantity);
        TempData["CartMessage"] = $"{name} をカートに追加しました。";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Update(int productId, int quantity)
    {
        _cart.UpdateQuantity(productId, quantity);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Remove(int productId)
    {
        _cart.RemoveItem(productId);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Clear()
    {
        _cart.Clear();
        return RedirectToAction(nameof(Index));
    }
}
