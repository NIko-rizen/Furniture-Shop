using System.Security.Claims;
using ecommerce.Data;
using ecommerce.Models;
using ecommerce.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace ecommerce.Services;

public class CartService : ICartService
{
    private readonly ApplicationDbContext _db;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CartService(ApplicationDbContext db, IHttpContextAccessor httpContextAccessor)
    {
        _db = db;
        _httpContextAccessor = httpContextAccessor;
    }

    public Cart GetCart()
    {
        var entity = LoadCartEntity();
        if (entity is null) return new Cart();

        return MapToCart(entity.CartItems);
    }

    public CartResult GetCartWithStockCheck()
    {
        var entity = LoadCartEntity();
        if (entity is null) return new CartResult();

        var available = new List<CartItem>();
        var unavailable = new List<CartItem>();

        foreach (var ci in entity.CartItems)
        {
            var product = _db.Products.AsNoTracking().FirstOrDefault(p => p.Id == ci.ProductId);
            var inStock = product is not null && product.Stock >= ci.Quantity;

            var item = new CartItem
            {
                ProductId = ci.ProductId,
                Name = ci.Name,
                Price = ci.Price,
                Quantity = ci.Quantity,
                ImageUrl = ci.ImageUrl
            };

            if (inStock)
                available.Add(item);
            else
                unavailable.Add(item);
        }

        return new CartResult
        {
            Available = new Cart { Items = available },
            Unavailable = new Cart { Items = unavailable }
        };
    }

    public void AddItem(int productId, string name, decimal price, string? imageUrl, int quantity = 1)
    {
        var entity = GetOrCreateCartEntity();
        var existing = entity.CartItems.FirstOrDefault(ci => ci.ProductId == productId);

        if (existing is not null)
        {
            existing.Quantity += quantity;
        }
        else
        {
            entity.CartItems.Add(new CartItemEntity
            {
                CartId = entity.Id,
                ProductId = productId,
                Name = name,
                Price = price,
                Quantity = quantity,
                ImageUrl = imageUrl
            });
        }

        entity.UpdatedAt = DateTime.UtcNow;
        _db.SaveChanges();
    }

    public void UpdateQuantity(int productId, int quantity)
    {
        var entity = LoadCartEntity();
        if (entity is null) return;

        var item = entity.CartItems.FirstOrDefault(ci => ci.ProductId == productId);
        if (item is null) return;

        if (quantity <= 0)
            entity.CartItems.Remove(item);
        else
            item.Quantity = quantity;

        entity.UpdatedAt = DateTime.UtcNow;
        _db.SaveChanges();
    }

    public void RemoveItem(int productId)
    {
        var entity = LoadCartEntity();
        if (entity is null) return;

        var item = entity.CartItems.FirstOrDefault(ci => ci.ProductId == productId);
        if (item is null) return;

        entity.CartItems.Remove(item);
        entity.UpdatedAt = DateTime.UtcNow;
        _db.SaveChanges();
    }

    public void Clear()
    {
        var entity = LoadCartEntity();
        if (entity is null) return;

        _db.Carts.Remove(entity);
        _db.SaveChanges();
    }

    public int GetItemCount()
    {
        var entity = LoadCartEntity();
        return entity?.CartItems.Sum(ci => ci.Quantity) ?? 0;
    }

    public void MergeGuestCartToUser(string userId)
    {
        var guestId = _httpContextAccessor.HttpContext?.Request.Cookies["Cart_GuestId"];
        if (string.IsNullOrEmpty(guestId)) return;

        var guestCart = _db.Carts
            .Include(c => c.CartItems)
            .FirstOrDefault(c => c.GuestId == guestId);

        if (guestCart is null) return;

        var userCart = _db.Carts
            .Include(c => c.CartItems)
            .FirstOrDefault(c => c.ApplicationUserId == userId);

        if (userCart is null)
        {
            guestCart.ApplicationUserId = userId;
            guestCart.GuestId = null;
            guestCart.UpdatedAt = DateTime.UtcNow;
        }
        else
        {
            foreach (var item in guestCart.CartItems)
            {
                var existing = userCart.CartItems.FirstOrDefault(ci => ci.ProductId == item.ProductId);
                if (existing is not null)
                    existing.Quantity += item.Quantity;
                else
                {
                    item.CartId = userCart.Id;
                    userCart.CartItems.Add(item);
                }
            }
            userCart.UpdatedAt = DateTime.UtcNow;
            _db.Carts.Remove(guestCart);
        }

        _db.SaveChanges();
    }

    private CartEntity? LoadCartEntity()
    {
        var userId = GetUserId();
        if (userId is not null)
            return _db.Carts.Include(c => c.CartItems).FirstOrDefault(c => c.ApplicationUserId == userId);

        var guestId = _httpContextAccessor.HttpContext?.Request.Cookies["Cart_GuestId"];
        if (string.IsNullOrEmpty(guestId)) return null;

        return _db.Carts.Include(c => c.CartItems).FirstOrDefault(c => c.GuestId == guestId);
    }

    private CartEntity GetOrCreateCartEntity()
    {
        var entity = LoadCartEntity();
        if (entity is not null) return entity;

        var userId = GetUserId();
        var guestId = GetOrCreateGuestId();

        var newCart = new CartEntity
        {
            Id = Guid.NewGuid(),
            ApplicationUserId = userId,
            GuestId = userId is null ? guestId : null,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _db.Carts.Add(newCart);
        _db.SaveChanges();

        return newCart;
    }

    private string? GetUserId()
    {
        return _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
    }

    private string GetOrCreateGuestId()
    {
        var ctx = _httpContextAccessor.HttpContext;
        if (ctx is null) return string.Empty;

        var cookie = ctx.Request.Cookies["Cart_GuestId"];
        if (!string.IsNullOrEmpty(cookie)) return cookie;

        var guestId = Guid.NewGuid().ToString();
        ctx.Response.Cookies.Append("Cart_GuestId", guestId, new CookieOptions
        {
            HttpOnly = true,
            SameSite = SameSiteMode.Lax,
            MaxAge = TimeSpan.FromDays(365)
        });
        return guestId;
    }

    private static Cart MapToCart(IEnumerable<CartItemEntity> items)
    {
        return new Cart
        {
            Items = items.Select(ci => new CartItem
            {
                ProductId = ci.ProductId,
                Name = ci.Name,
                Price = ci.Price,
                Quantity = ci.Quantity,
                ImageUrl = ci.ImageUrl
            }).ToList()
        };
    }
}
