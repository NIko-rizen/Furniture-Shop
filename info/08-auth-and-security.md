# Authentication and Security

## Framework
ASP.NET Core Identity with Identity UI (scaffolded Razor Pages in `Areas/Identity/Pages/`).

## Identity Configuration (Program.cs)
```csharp
builder.Services.AddDefaultIdentity<ApplicationUser>(options => {
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<ApplicationDbContext>();
```

- Email confirmation: NOT required
- Password: min 6 chars, requires at least 1 digit
- No uppercase/non-alphanumeric requirements

## User Model
- **ApplicationUser** extends IdentityUser
- Additional property: `FullName` (string?, max 200)
- Navigation property: `Orders` (ICollection<Order>)

## Roles
- Single role: `Admin`
- Created on first startup in `Program.cs`:
  ```csharp
  if (!await roleManager.RoleExistsAsync("Admin")) {
      await roleManager.CreateAsync(new IdentityRole("Admin"));
  }
  ```

## Admin Seed Account
- Email: `admin@demo.local`
- Password: `Admin123!`
- FullName: "Admin"
- Assigned to `Admin` role
- Guarded by check-if-exists (safe to re-run)

## Authorization Rules

| Resource | Requirement | Mechanism |
|----------|-------------|-----------|
| Cart (storefront) | Block admins from using cart | `OnActionExecuting` override in CartController checks `User.IsInRole("Admin")` → returns `Forbid()` |
| Account page | Authenticated user | `[Authorize]` attribute on AccountController |
| All Admin controllers | Admin role only | `[Authorize(Roles = "Admin")]` on each controller |
| Customer pages (Home, Product, Collections, Checkout, Order) | No restriction | No auth attributes |
| Cart add/update/remove (for non-admin) | No restriction | No auth attributes (guest users can use cart) |

## Navigation / UI Logic (based on auth state)
- **Guest:** Sees Login/Register links. No Account link.
- **User (authenticated, non-admin):** Sees "My Account" link, Logout button. Sees Cart link.
- **Admin:** Sees "Admin" link, Logout button. Cart link hidden. Order Tracking link hidden.

## Checkout User Association
- Checkout passes `userId` (`_userManager.GetUserId(User)`) if user is authenticated; passes null for guests
- Orders can have null ApplicationUserId (guest orders)

## Security Measures
1. **Anti-enumeration:** Order tracking returns same error message for wrong OrderId OR wrong Email
2. **Concurrent stock protection:** Order creation uses `IsolationLevel.Serializable` transaction
3. **Anti-forgery tokens:** All POST actions use `[ValidateAntiForgeryToken]` (with AJAX handling via header in admin-schedule.js)
4. **Admin cart restriction:** Admin users are actively forbidden from using the cart (returns 403)
5. **Identity UI:** Standard ASP.NET Core Identity anti-forgery, CSRF, rate limiting (framework-provided)
