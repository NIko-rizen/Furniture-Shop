# Configuration

## appsettings.json (shared)
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

## appsettings.Development.json
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=FurnitureShop;Trusted_Connection=True;MultipleActiveResultSets=true"
  }
}
```
Database: SQL Server LocalDB, database name `FurnitureShop`.

## launchSettings.json
- **HTTP profile:**
  - Application URL: http://localhost:5069
  - Environment: Development
- **HTTPS profile:**
  - Application URL: https://localhost:7286;http://localhost:5069
  - Environment: Development
- Both use IIS Express or Kestrel (VS default)

## global.json
```json
{
  "sdk": {
    "version": "9.0.0",
    "rollForward": "latestMinor",
    "allowPrerelease": false
  }
}
```

## ecommerce.csproj
- **TargetFramework:** net9.0
- **Nullable:** enabled
- **ImplicitUsings:** enabled
- **Packages (v9.0.0):**
  - Microsoft.AspNetCore.Identity.EntityFrameworkCore
  - Microsoft.AspNetCore.Identity.UI
  - Microsoft.EntityFrameworkCore.SqlServer
  - Microsoft.EntityFrameworkCore.Tools
  - Microsoft.VisualStudio.Web.CodeGeneration.Design

## Program.cs Summary (Startup Configuration)

### Services Registration (in order):
1. **DbContext:** `builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString))`
2. **Identity:** `AddDefaultIdentity<ApplicationUser>().AddRoles<IdentityRole>().AddEntityFrameworkStores<ApplicationDbContext>()`
3. **Session:** `builder.Services.AddDistributedMemoryCache(); builder.Services.AddSession(options => { options.IdleTimeout = TimeSpan.FromMinutes(30); options.Cookie.HttpOnly = true; options.Cookie.IsEssential = true; })`
4. **HttpContextAccessor:** `builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>()`
5. **Scoped Services:** All 6 services (Cart, Order, Inventory, DeliverySchedule, Settings, FAQ)
6. **MVC:** `builder.Services.AddControllersWithViews()`
7. **Razor Pages:** `builder.Services.AddRazorPages()`

### Middleware Pipeline (in order):
```csharp
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseSession();
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}"
);
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);
app.MapRazorPages();
```

### Global Filters:
```csharp
builder.Services.AddControllersWithViews(options => {
    options.Filters.Add<PopulateLayoutSettingsFilter>();
});
```
`PopulateLayoutSettingsFilter` runs after view execution, loads all SiteSettings, and puts a `LayoutSettingsViewModel` into `ViewData["LayoutSettings"]` for use in layouts.

### Seed Data Execution:
```csharp
using (var scope = app.Services.CreateScope()) {
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    var seeder = new DbSeeder(dbContext, ...);
    await seeder.SeedAsync();
}
```

## File Upload Configuration
- Uploaded images stored in `wwwroot/images/` (categories, products, settings)
- No specific file size limits configured (default ASP.NET Core limits apply ~28.6MB)
- Image files handled via `IFormFile` in ViewModels

## Session Configuration
- Storage: In-memory (IDistributedMemoryCache)
- Idle timeout: 30 minutes
- Cookie: HttpOnly, Essential
- Used exclusively for cart data
