# Current status

Living log of what's built, in progress, and decided as work continues. Update this as you go — this is the doc an AI assistant should read first to know what already exists before generating anything new.

## How to use this doc

- Move items between sections as work progresses. Don't leave stale entries in "In progress."
- Add a dated note under **Decisions log** any time a choice is made that isn't already captured in `PRD.md` / `ARCHITECTURE.md` / `UI_UX.md` — especially if it deviates from what those docs say.
- Before asking an AI to build a new feature, paste the relevant section of this file into context so it knows what already exists.

## Done

- [x] Module 1 — Foundation (solution, DbContext, entities, migration)
- [x] Module 2 — Identity & Areas (roles, admin bootstrapping)
- [x] Module 3 — Seed data
- [x] Module 4 — Shared layout & design tokens
- [x] Module 5 — Home page
- [x] Module 6 — Collections & Collection detail
- [x] Module 7 — Product detail
- [x] Module 8 — Cart
- [x] Module 9 — Checkout & order creation
- [x] Module 10 — Order confirmation & tracking
- [x] Module 11 — Customer account (optional)
- [x] Module 12 — Admin dashboard
- [x] Module 13 — Admin orders
- [x] Module 14 — Admin products & collections management

## In progress

_(nothing yet)_

## Not started

Modules from `MODULE_BREAKDOWN.md` — move each to "Done" (or "In progress" while mid-build) as you complete it.

- [ ] Module 15 — Polish pass

## Known issues / TODO

_(nothing yet)_

## Decisions log

Format: `YYYY-MM-DD — decision — why`

- _(none yet — this is where deviations from the other .md files get recorded, e.g. "2026-07-08 — used plural admin controller names — see ARCHITECTURE.md naming conventions")_
- `2026-07-09` — Retained Bootstrap grid/utility classes for layout but overrode all colors via CSS custom properties in `site.css`; no Bootstrap theme variable mapping — kept CSS lean and explicit. Deep-green tokens (`#33473B`, `#5C7A5F`) declared as commented-out `:root` entries in `site.css` as reference-only per `UI_UX.md`. Storefront nav links to `Collections`, `Cart`, `Home` actions that don't exist yet (will 404 until wired in later modules) — intentional per module scope (shell only).
- `2026-07-09` — Module 5: Home page built with soft-sage hero, featured collections grid using seeded `Category` data, and an "about" section as the third section. Collections card `href` points to `Collections.Index` (not yet implemented — will 404 until Module 6). Product count shown via `Category.Products.Count` (uses EF navigation property loaded eagerly).
- `2026-07-09` — Module 6: Added `Material` (string) and `Color` (string) fields to `Product` entity to support sidebar filters; created migration `AddProductMaterialAndColor`. Used radio buttons for category, material, and color filters (single-select per group) with auto-submit on change. Price range uses manual min/max number inputs with an Apply button. Pagination links preserve all filter/sort state in query string. Product card links point to `Product.Detail` (will 404 until Module 7). Available materials and colors are derived dynamically from seeded products.
- `2026-07-09` — Module 7: Created `ProductController` (singular, customer-facing) with ID-based `Detail` action. Product detail view uses two-column grid layout: left gallery with main image + clickable thumbnail strip (3 images per product seeded), right info panel with breadcrumb, name, price, bullet feature list (Material, Color, Dimensions, Weight), description below the fold. Add-to-cart button is disabled/stub (no cart logic yet). Out-of-stock badge shown via `status-pill--declined` when `Stock = 0`. Invalid product IDs render the styled `NotFound` view. Updated DbSeeder to generate 3 images per product for thumbnail strip demo.
- `2026-07-09` — Module 8: Implemented session-based `ICartService`/`CartService` (JSON-serialized via `IHttpContextAccessor`), registered with `AddDistributedMemoryCache` + `AddSession` + `UseSession` in `Program.cs`. `CartController` with `Index`, `Add` (POST), `Update` (POST), `Remove` (POST), `Clear` (POST). Product detail add-to-cart button now posts to `Cart.Add` with quantity selector. Cart view uses two-column layout (line items table with image/name/quantity stepper/line total/remove button on left, order summary sidebar on right). Checkout button is disabled/stub for Module 9. Empty cart shows centered message with "Browse collections" link and no summary panel. Nav link updated from `Home.Cart` to `Cart.Index`. `Cart` and `CartItem` POCOs in `Models/` for session serialization; `CartViewModel`/`CartItemViewModel` in `ViewModels/` for view consumption.
- `2026-07-09` — Module 9: Created `IInventoryService`/`InventoryService` (check/reserve/restore stock) and `IOrderService`/`OrderService`. `OrderService.CreateOrderAsync` runs inside `IsolationLevel.Serializable` transaction: reads each product with implicit range lock, checks stock, reduces stock, creates `Order` (Pending) + `OrderItem` rows with snapshotted price, then commits. On failure (stock insufficient, product gone), returns error tuple without throwing. `CheckoutController` with GET `Index` (redirects to cart if empty) and POST `Index` (validates form, calls service, clears cart on success, redirects to `Order.Confirmation`). Checkout view is single-column form with validation summary, name/email/phone/address/delivery date inputs, order summary with line items and total, and "Place order" button. Cart checkout button re-enabled. `OrderController` with stub `Confirmation` action for Module 10. Services registered in `Program.cs`.
- `2026-07-09` — Module 10: Replaced stub `OrderController.Confirmation` with full confirmation page showing order details (customer info, delivery info, line items with quantities/prices, total). Added `OrderController.Tracking` GET/POST: form with Order ID + email fields; on match shows status pill (amber/sage/red per UI_UX.md), order details, line items, and decline reason if Declined; on mismatch shows identical generic "We couldn't find an order with that ID and email" for both wrong-ID and wrong-email cases (anti-enumeration). Created `OrderConfirmationViewModel`, `OrderTrackingViewModel` (with `StatusDisplay` computed property for human-readable status), and `OrderItemViewModel` (shared). Confirmation view includes hero thank-you section plus link to tracking page.
- `2026-07-09` — Module 11: Created `AccountController` (`[Authorize]`, injects `UserManager<ApplicationUser>` + `ApplicationDbContext`), `AccountViewModel`/`AccountOrderViewModel`, and `Views/Account/Index.cshtml` with order history table (status pills for each order, "View" link to tracking page pre-filled with order ID + email, empty state with "Browse collections" CTA). Updated `_Layout.cshtml` with conditional auth nav (authenticated user sees "My account" + logout POST form; guest sees Login/Register). Updated `CheckoutController` POST to pass `ApplicationUserId` via `UserManager.GetUserId(User)` when logged in (guest checkout continues to work with null). Updated `OrderController.Tracking` GET to accept optional `orderId`/`email` query params to pre-fill form from account page links. Added account page CSS in `site.css`.
- `2026-07-09` — Module 12: Created `Areas/Admin` controllers/views structure. `DashboardController` with `[Area("Admin")]` and `[Authorize(Roles = "Admin")]`, computes six stats (total orders, pending orders, low-stock items (<5), out-of-stock count, total products, revenue from delivered orders). Created `_AdminLayout.cshtml` with sidebar nav (Dashboard, Orders, Products, Collections links + back-to-store link + logout button). Created `Views/Shared/_AdminLayout.cshtml` using flexbox sidebar + main layout. Created `AdminDashboardViewModel`. Added admin layout CSS in `site.css`.
- `2026-07-09` — Module 14: Created `ProductsController` and `CollectionsController` (plural, in `Areas/Admin/Controllers`) with product list/add/edit (including stock management) and collection list/add/edit. Both follow existing admin conventions (`[Area("Admin")]`, `[Authorize(Roles = "Admin")]`, ViewModels, `ApplicationDbContext` injection). Product add/edit includes all `Product` entity fields (name, description, price, stock, weight, dimensions, material, color, category, is-active toggle) but no image upload — the storefront card placeholder is used for image-less products. Collections add/edit includes name, slug (with uniqueness check), description. Customer-facing `CollectionsController` already filters on `p.IsActive`, so new active products appear immediately — no restart needed.

## Related docs

- `PROJECT_OVERVIEW.md` — scope, stack, constraints
- `PRD.md` — business rules, user roles, order lifecycle
- `ARCHITECTURE.md` — technical structure, data model, seed data plan
- `UI_UX.md` — visual and layout design
- `MODULE_BREAKDOWN.md` — the build order these modules follow
