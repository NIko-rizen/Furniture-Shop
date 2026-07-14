using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace ecommerce.Models.Entities;

public class ApplicationUser : IdentityUser
{
    [MaxLength(200)]
    public string? FullName { get; set; }

    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
