using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ecommerce.Data;
using ecommerce.Models.Entities;
using ecommerce.Models.ViewModels;

namespace ecommerce.Controllers;

[Authorize]
public class AccountController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public AccountController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
            return Challenge();

        var orders = await _db.Orders
            .Where(o => o.ApplicationUserId == user.Id)
            .Include(o => o.OrderItems)
            .OrderByDescending(o => o.CreatedAt)
            .Select(o => new AccountOrderViewModel
            {
                Id = o.Id,
                Status = o.Status,
                Total = o.Total,
                CreatedAt = o.CreatedAt,
                ItemCount = o.OrderItems.Sum(oi => oi.Quantity)
            })
            .ToListAsync();

        var model = new AccountViewModel
        {
            FullName = user.FullName ?? user.UserName ?? "お客様",
            Email = user.Email ?? "",
            Orders = orders
        };

        return View(model);
    }
}
