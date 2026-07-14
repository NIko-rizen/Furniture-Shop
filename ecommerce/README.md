# Furniture Shop - E-Commerce

An ASP.NET Core 9.0 e-commerce web application for a furniture store built with MVC, Entity Framework Core, and ASP.NET Core Identity.

## Tech Stack

- **Framework:** ASP.NET Core 9.0 (MVC)
- **Database:** SQL Server (LocalDB)
- **ORM:** Entity Framework Core 9.0
- **Auth:** ASP.NET Core Identity with Identity UI
- **Cart:** Session-based shopping cart

## Prerequisites

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [Visual Studio 2022 17.12+](https://visualstudio.microsoft.com/) with the **ASP.NET and web development** workload, or JetBrains Rider
- **SQL Server LocalDB** (comes with Visual Studio)

## Setup

```powershell
# Trust the HTTPS development certificate (one-time)
dotnet dev-certs https --trust

# Update the database
dotnet ef database update
```

The database is seeded with sample data (categories, products, delivery time slots, site settings).

## Running the Project

### Option 1 - HTTP (no certificate required)
Select the **http** launch profile in your IDE (dropdown next to the Run button).

### Option 2 - HTTPS
Select the **https** launch profile. If you see a certificate warning, run `dotnet dev-certs https --trust`.

## Project Structure

```
ecommerce/
├── Areas/
│   ├── Admin/         # Admin panel (products, orders, categories, delivery schedule, settings)
│   └── Identity/      # ASP.NET Core Identity Razor Pages
├── Controllers/       # Customer-facing controllers
├── Data/              # DbContext, migrations, DbSeeder
├── Models/
│   ├── Entities/      # Domain models (Product, Order, Category, etc.)
│   ├── ViewModels/    # View models
│   └── Enums/         # Enumerations (OrderStatus, etc.)
├── Services/          # Business logic (Cart, Order, Inventory, Delivery Schedule)
├── Views/             # Customer-facing Razor views
├── wwwroot/           # Static assets (CSS, JS, images)
└── Program.cs         # Application entry point
```
