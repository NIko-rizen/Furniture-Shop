# Architecture

## Solution structure

Single ASP.NET Core MVC project, using Areas to separate the admin experience and identity pages from the customer-facing storefront.

```
FurnitureShop/
├── Areas/
│   ├── Admin/
│   │   ├── Controllers/       → DashboardController, OrdersController, ProductsController, CollectionsController
│   │   ├── Views/
│   │   └── AdminAreaRegistration (via [Area("Admin")] attributes)
│   └── Identity/               → scaffolded ASP.NET Core Identity pages (login/register)
├── Controllers/                 → HomeController, CollectionsController, ProductController, CartController, CheckoutController, OrderController
├── Models/
│   ├── Entities/                → Product, Category, Order, OrderItem, ApplicationUser
│   └── ViewModels/              → CartViewModel, CheckoutViewModel, OrderStatusViewModel, ProductListViewModel, etc.
├── Views/
│   ├── Home/
│   ├── Collections/
│   ├── Product/
│   ├── Cart/
│   ├── Checkout/
│   ├── Order/
│   └── Shared/                  → _Layout.cshtml, _AdminLayout.cshtml
├── Data/
│   ├── ApplicationDbContext.cs
│   └── Migrations/
├── Services/
│   ├── IOrderService.cs / OrderService.cs
│   ├── IInventoryService.cs / InventoryService.cs
│   └── ICartService.cs / CartService.cs
└── wwwroot/
    ├── css/
    ├── js/
    └── images/
```

### Why Areas
`/Admin/Orders`, `/Admin/Products`, etc. live under `[Area("Admin")]` with their own layout (`_AdminLayout.cshtml`) and an `[Authorize(Roles = "Admin")]` filter. This keeps the admin dashboard visually and structurally separate from the storefront without needing a second project or solution.

## Data model

### Product
| Field | Type | Notes |
|---|---|---|
| Id | int | PK |
| Name | string | |
| Description | string | |
| Price | decimal | Current price |
| Stock | int | Reserved quantity already subtracted |
| Weight | decimal? | For potential future shipping calc |
| Dimensions | string | e.g. "W x D x H" |
| CategoryId | int | FK → Category |
| IsActive | bool | Soft hide instead of delete |

### ProductImage
| Field | Type | Notes |
|---|---|---|
| Id | int | PK |
| ProductId | int | FK → Product |
| Url | string | Path under wwwroot/images |

### Category
> **Naming note:** `Category` is the data-model / entity name. In the PRD, UI, and routes, this same concept is called **"Collection"** (e.g. Collections page, `CollectionsController`, Collection detail page). There is no separate `Collection` entity — `Category` is what the customer-facing UI labels "Collection."

| Field | Type | Notes |
|---|---|---|
| Id | int | PK |
| Name | string | e.g. "Living room" |
| Slug | string | URL-friendly identifier |
| Description | string | |

### Order
| Field | Type | Notes |
|---|---|---|
| Id | int | PK |
| CustomerName | string | |
| Email | string | Used for guest tracking lookup |
| Phone | string | |
| DeliveryAddress | string | |
| RequestedDeliveryDate | DateTime | |
| Status | enum | Pending, Confirmed, OutForDelivery, Delivered, Declined |
| DeclineReason | string? | Required when Status = Declined |
| ApplicationUserId | string? | Nullable — null for guest orders |
| Total | decimal | Sum of order items at time of order |
| CreatedAt | DateTime | |

### OrderItem
| Field | Type | Notes |
|---|---|---|
| Id | int | PK |
| OrderId | int | FK → Order |
| ProductId | int | FK → Product |
| Quantity | int | |
| PriceAtOrder | decimal | Snapshot, not live product price |

### ApplicationUser (extends IdentityUser)
| Field | Type | Notes |
|---|---|---|
| FullName | string | Additional profile field beyond IdentityUser defaults |

## Service layer

Business logic lives in services, not controllers, so controllers stay thin and logic is testable/reusable.

- **`ICartService`** — reads/writes the session-stored cart, calculates totals, converts cart to order items at checkout
- **`IOrderService`** — creates orders, transitions order status (with validation of legal transitions), handles decline (requires reason, restores stock), handles approve/confirm/deliver transitions
- **`IInventoryService`** — reserves stock on order placement, restores stock on decline, exposes available-stock checks for product pages

## Key technical decisions

- **Cart is session-based, not database-backed.** Since guest checkout is core to the requirements, storing cart state in ASP.NET Core session (serialized as JSON) avoids needing a persisted cart table tied to anonymous users. Cart becomes real `Order`/`OrderItem` rows only once checkout is submitted.
- **Stock changes wrapped in a transaction.** The "check stock → reduce stock → create order" sequence runs inside `ExecuteInTransactionAsync` (or equivalent row-locking read) to prevent two simultaneous orders from both succeeding against the last unit of stock.
- **Order status is an enum, not a string.** Prevents invalid/typo'd status values and makes transition-validation logic straightforward in `IOrderService`.
- **Guest order tracking uses order ID + email**, not a generated tracking token — simpler to implement for a school project scope, acceptable since there's no sensitive payment data attached.
- **Price is snapshotted on `OrderItem`** rather than joined live from `Product`, so historical orders remain accurate even if product prices change later.

## Naming conventions

- **Customer-facing controllers**: singular `{Entity}Controller` (e.g. `ProductController`, `OrderController`) — each handles a single-item-focused flow (view one product, track one order).
- **Admin controllers**: plural `{Entity}sController` (e.g. `ProductsController`, `OrdersController`, `CollectionsController`) — each is list-first (manage many products, review many orders), matching the convention of ASP.NET scaffolded CRUD controllers.
- Services: `I{Name}Service` interface + `{Name}Service` implementation, registered via DI in `Program.cs`
- ViewModels: `{Purpose}ViewModel` (e.g. `CheckoutViewModel`), never pass EF entities directly to views
- Razor views: match controller action names exactly

## Seed data plan

Seeded via EF Core `HasData` in migrations or a startup seeding method in `Program.cs` (either is fine — pick one and stay consistent).

- **Categories ("Collections")**: 4 — Living room, Bedroom, Dining, Office
- **Products**: ~6 per category (24 total), enough to make the grid, pagination (12/page), and filters look real without hand-authoring a huge catalog
- **Stock**: mostly in the 8–20 range, with 2-3 products deliberately seeded below the low-stock threshold (`Stock < 5`) so the dashboard's low-stock alert has something to show in the demo, and 1 product at `Stock = 0` to demonstrate the "out of stock" state on a product page
- **Images**: local placeholder images under `wwwroot/images/products/` (royalty-free furniture photos, e.g. sourced from Unsplash/Pexels for demo purposes only — not for redistribution beyond the school project) — one primary image per product is enough; multiple `ProductImage` rows only needed if the thumbnail-strip UI is actually being demoed
- **Orders**: a handful of seeded orders (3-5) spanning different statuses (Pending, Confirmed, Out for delivery, Delivered & paid, Declined with a reason) so the admin dashboard and tracking page both have something to show without manually placing test orders every time

## Admin account bootstrapping

Since there's a single Admin role and no admin registration flow, the first Admin user is created via a seeding step in `Program.cs` on startup (check-if-exists-then-create, using `UserManager`/`RoleManager`), not through the UI. Suggested approach:

- Seed one `ApplicationUser` with a fixed demo email/password (e.g. `admin@demo.local`) and assign the `Admin` role, guarded by an `if (!await roleManager.RoleExistsAsync(...))` / `if (await userManager.FindByEmailAsync(...) == null)` check so re-running doesn't duplicate it
- Credentials can be plain/hardcoded here since this is a local-only school project with no real users — do not carry this pattern into any real deployment

## Related docs

- `PROJECT_OVERVIEW.md` — scope, stack, constraints
- `PRD.md` — business rules and order lifecycle this architecture implements
- `UI_UX.md` — visual and layout design
- `CURRENT_STATUS.md` — build progress log
