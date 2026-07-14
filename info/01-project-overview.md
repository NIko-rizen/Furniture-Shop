# Project Overview

## Basic Information
- **Project Name:** Osaka Taiko Furniture Shop (E-Commerce)
- **Project Type:** ASP.NET Core 9.0 MVC Web Application
- **Language:** C# 13
- **Target Framework:** net9.0
- **Nullability:** Enabled
- **ImplicitUsings:** Enabled
- **Solution File:** ecommerce.sln
- **Project File:** ecommerce/ecommerce.csproj

## Technology Stack

| Component | Technology |
|-----------|-----------|
| Framework | ASP.NET Core 9.0 (MVC) |
| Language | C# 13 |
| ORM | Entity Framework Core 9.0 |
| Database | SQL Server LocalDB ((localdb)\mssqllocaldb) |
| Authentication | ASP.NET Core Identity with Identity UI (Razor Pages) |
| Frontend | Razor Views + Bootstrap 5 (from lib folder) |
| CSS | Custom site.css (~3945 lines) with CSS custom properties |
| JavaScript | Vanilla JS (jQuery only for Bootstrap dependency) |
| Cart Storage | Server-side session (JSON-serialized via IDistributedCache) |
| SDK | .NET 9.0 |

## NuGet Packages
- Microsoft.AspNetCore.Identity.EntityFrameworkCore 9.0.0
- Microsoft.AspNetCore.Identity.UI 9.0.0
- Microsoft.EntityFrameworkCore.SqlServer 9.0.0
- Microsoft.EntityFrameworkCore.Tools 9.0.0
- Microsoft.VisualStudio.Web.CodeGeneration.Design 9.0.0

## Directory Structure
```
ecommerce/
├── Areas/
│   ├── Admin/
│   │   ├── Controllers/         # 7 admin controllers
│   │   └── Views/               # Admin Razor views (8 subdirs)
│   └── Identity/                # Scaffolded ASP.NET Core Identity
│       └── Pages/               # Login/Register/Logout pages
├── Controllers/                  # 7 customer-facing controllers
├── Data/
│   ├── ApplicationDbContext.cs
│   └── DbSeeder.cs
├── Filters/
│   └── PopulateLayoutSettingsFilter.cs
├── Migrations/                   # 8 EF Core migrations
├── Models/
│   ├── Cart.cs                   # Session cart POCOs
│   ├── ErrorViewModel.cs
│   ├── Entities/                 # 12 entity files
│   ├── Enums/
│   │   └── DayStatus.cs
│   └── ViewModels/               # 24 ViewModel files
├── Properties/
│   └── launchSettings.json
├── Services/                     # 6 service interfaces + 6 implementations
├── Views/                        # Customer-facing Razor views
│   └── Shared/                   # Layouts + partials
├── wwwroot/
│   ├── css/site.css
│   ├── js/
│   ├── images/
│   └── lib/                      # Bootstrap, jQuery
├── appsettings.json
├── appsettings.Development.json
└── Program.cs                    # Entry point
```

## Project Scope
Furniture e-commerce website for a Japanese-themed furniture shop called "Osaka Taiko". Supports guest checkout, session-based cart, admin management panel for orders/products/scheduling/settings/FAQ.

## How to Run
1. Open `ecommerce.sln` in Visual Studio or Rider
2. Database: SQL Server LocalDB (auto-created on first run via EF Core migrations)
3. Run the project (F5 or `dotnet run`)
4. Default URLs:
   - HTTP: http://localhost:5069
   - HTTPS: https://localhost:7286
5. Admin credentials: admin@demo.local / Admin123!

## Module Status (from CURRENT_STATUS.md)
- Modules 1-14: Done
- Module 15: Polish pass (remaining)
