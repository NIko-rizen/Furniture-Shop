# Module prompts

Ready-to-paste prompts for building each module one at a time. Paste one module's prompt into your AI coding assistant (Claude Code, etc.), let it finish and verify, update `CURRENT_STATUS.md`, then move to the next.

Each prompt assumes the assistant has read access to all the `.md` files in this repo (`AGENTS.md`, `PROJECT_OVERVIEW.md`, `PRD.md`, `ARCHITECTURE.md`, `UI_UX.md`, `MODULE_BREAKDOWN.md`, `CURRENT_STATUS.md`).

---

## Module 1 — Foundation

```
Read AGENTS.md and MODULE_BREAKDOWN.md, then build only Module 1 (Foundation).

Scope: solution/project setup following the folder structure in ARCHITECTURE.md,
ApplicationDbContext, and the entities Product, ProductImage, Category, Order,
OrderItem, and ApplicationUser (extending IdentityUser) exactly as specified in
ARCHITECTURE.md's Data model section. Create the initial EF Core migration.

Do not add Identity/roles, seed data, views, or any UI — those are later modules.
Do not add any business logic (stock reservation, order transitions, etc.) —
just the entities and DbContext as specified.

When done: confirm `dotnet ef database update` applies cleanly and creates all
tables with correct FKs. Update CURRENT_STATUS.md: move Module 1 to Done.
```

## Module 2 — Identity & Areas

```
Read AGENTS.md, MODULE_BREAKDOWN.md, and ARCHITECTURE.md's "Why Areas" and
"Admin account bootstrapping" sections. Build only Module 2.

Scope: scaffold ASP.NET Core Identity, create the Admin role, set up
Areas/Admin and Areas/Identity per ARCHITECTURE.md, and add
[Authorize(Roles = "Admin")] protection on a placeholder Admin area page.
Seed the demo admin account on startup per the bootstrapping approach in
ARCHITECTURE.md (check-if-exists pattern, don't duplicate on restart).

Do not build the actual dashboard, orders, or products pages — just the
placeholder page proving the Area + role protection works.

When done: confirm a normal registered account is blocked from /Admin, and
the seeded admin account can log in and reach it. Update CURRENT_STATUS.md.
```

## Module 3 — Seed data

```
Read AGENTS.md, MODULE_BREAKDOWN.md, and ARCHITECTURE.md's "Seed data plan"
section. Build only Module 3.

Scope: seed exactly what's specified — 4 categories (Living room, Bedroom,
Dining, Office), ~6 products per category, stock mostly 8–20 with 2-3 products
below the low-stock threshold (Stock < 5) and one at Stock = 0, placeholder
images referenced from wwwroot/images/products/, and 3-5 sample orders
spanning every status (Pending, Confirmed, Out for delivery, Delivered & paid,
Declined with a reason).

Do not build any UI to view this data yet — verify via direct query or a
scratch/throwaway endpoint only.

When done: confirm the expected rows exist for every table. Update
CURRENT_STATUS.md.
```

## Module 4 — Shared layout & design tokens

```
Read AGENTS.md, MODULE_BREAKDOWN.md, and UI_UX.md in full (palette, typography,
layout patterns sections). Build only Module 4.

Scope: _Layout.cshtml (storefront nav/footer) and _AdminLayout.cshtml (admin
sidebar nav), plus a CSS file defining the palette and typography as CSS
variables per UI_UX.md — including marking the deep-green tokens as unused/
reference-only, not applied anywhere. Base button, card, and status-pill
styles reusable by later modules.

Do not build real page content — use placeholder text/blocks just to prove
the layout and styles render correctly.

When done: confirm both layouts render with correct fonts, colors, and nav
structure. Update CURRENT_STATUS.md.
```

## Module 5 — Home page

```
Read AGENTS.md, MODULE_BREAKDOWN.md, and UI_UX.md's Home page-by-page notes.
Build only Module 5.

Scope: HomeController + Home/Index view using the _Layout from Module 4 —
hero banner (soft sage treatment only, per UI_UX.md), featured collections
row pulling from seeded categories (Module 3), no more than 2-3 sections
before the fold.

Do not build the Collections listing page itself — link to it, but its
implementation is Module 6.

When done: confirm Home renders with real seeded category data and matches
UI_UX.md's description. Update CURRENT_STATUS.md.
```

## Module 6 — Collections & Collection detail

```
Read AGENTS.md, MODULE_BREAKDOWN.md, and UI_UX.md's Collections/Collection
detail notes plus the Pagination/sorting and Empty states sections. Build
only Module 6.

Scope: CollectionsController, sidebar filters (category, price range,
material, color), sort dropdown (Newest/Price low-high/Price high-low,
default Newest), 12-per-page numbered pagination with filter/sort state
persisted in the query string, and the "no results" empty state.

Do not build the product detail page (Module 7) or cart functionality
(Module 8) — link to product pages but they can 404 until Module 7 exists.

When done: confirm filtering, sorting, pagination, and the empty state all
work against seeded data. Update CURRENT_STATUS.md.
```

## Module 7 — Product detail

```
Read AGENTS.md, MODULE_BREAKDOWN.md, and UI_UX.md's Product detail notes plus
the invalid-slug 404 edge case. Build only Module 7.

Scope: ProductController, product detail view — large image + thumbnail
strip, price, bullet features, description below the fold, add-to-cart
button (button can be non-functional/stubbed — Cart is Module 8), and the
out-of-stock state using the seeded Stock = 0 product. Styled 404 page for
invalid product slugs.

Do not implement actual cart logic yet.

When done: confirm both an in-stock and the out-of-stock seeded product
render correctly, and an invalid slug shows the styled 404. Update
CURRENT_STATUS.md.
```

## Module 8 — Cart

```
Read AGENTS.md, MODULE_BREAKDOWN.md, ARCHITECTURE.md's Cart/session decision,
and UI_UX.md's Cart notes plus the empty-cart edge case. Build only Module 8.

Scope: ICartService/CartService (session-based, JSON-serialized, per
ARCHITECTURE.md), CartController, cart view — line items with image/name/
quantity stepper/subtotal, order summary panel with totals, empty-cart state.
Wire the add-to-cart button from Module 7 to actually add to the session cart.

Do not implement checkout or order creation — that's Module 9.

When done: confirm add/update-quantity/remove all correctly update the
session cart and totals, and an emptied cart shows the empty state. Update
CURRENT_STATUS.md.
```

## Module 9 — Checkout & order creation

```
Read AGENTS.md, MODULE_BREAKDOWN.md, ARCHITECTURE.md's Service layer and
"Stock changes wrapped in a transaction" sections, PRD.md's Checkout
acceptance criteria, and UI_UX.md's Checkout notes. Build only Module 9.

Scope: IInventoryService (reserve stock, check availability) and
IOrderService (create order from cart), CheckoutController, checkout form
(name, address, phone, requested delivery date — all required), single-
column layout per UI_UX.md. The full "check stock → reduce stock → create
order" sequence must run inside a transaction so concurrent orders against
the last unit of stock can't both succeed. Order is created as Pending;
price is snapshotted onto OrderItem per ARCHITECTURE.md.

Do not implement the confirmation or tracking pages — that's Module 10.

When done: confirm submitting checkout creates a Pending order, correctly
reduces stock, clears the cart, and that the transaction actually prevents
an oversell under concurrent load (test with two rapid submissions against
low stock). Update CURRENT_STATUS.md.
```

## Module 10 — Order confirmation & tracking

```
Read AGENTS.md, MODULE_BREAKDOWN.md, PRD.md's Order tracking acceptance
criteria (including the anti-enumeration requirement), and UI_UX.md's Order
tracking notes and no-match edge case. Build only Module 10.

Scope: order confirmation page shown right after checkout, and the tracking
page (order ID + email form → status display with status pill, decline
reason shown if Declined). Wrong email on a valid order ID and a nonexistent
order ID must show the exact same generic "not found" message — never
differentiate which part was wrong.

Do not build customer accounts/order history — that's Module 11.

When done: confirm a real seeded order can be tracked successfully, and that
both a wrong-email and a wrong-ID lookup produce an identical message. Update
CURRENT_STATUS.md.
```

## Module 11 — Customer account (optional)

```
Read AGENTS.md, MODULE_BREAKDOWN.md, and PRD.md's Customer role section.
Build only Module 11.

Scope: wire up the scaffolded Identity login/register pages (from Module 2)
into the storefront layout, and add an account page showing order history
for logged-in users (orders linked via ApplicationUserId).

Do not require an account for checkout — guest checkout (Module 9) must
continue to work unauthenticated.

When done: confirm a logged-in customer sees their own past orders, and
guest checkout still works without logging in. Update CURRENT_STATUS.md.
```

## Module 12 — Admin dashboard

```
Read AGENTS.md, MODULE_BREAKDOWN.md, PRD.md's low-stock threshold rule, and
UI_UX.md's Admin dashboard notes. Build only Module 12.

Scope: DashboardController (Admin area), stat cards for total orders,
pending orders, and low-stock count (Stock < 5 per PRD.md), sidebar nav
per UI_UX.md, sage/neutral reskin of the dashboard layout.

Do not build the actual orders/products/collections management pages —
those are Modules 13-14; link to them as placeholders.

When done: confirm stat card numbers match the actual seeded data. Update
CURRENT_STATUS.md.
```

## Module 13 — Admin orders

```
Read AGENTS.md, MODULE_BREAKDOWN.md, PRD.md's Admin order review acceptance
criteria and Order status states table, and UI_UX.md's status pill colors.
Build only Module 13.

Scope: OrdersController (Admin area) — orders list filterable by status,
order detail view with approve/decline(reason required)/status-update
actions enforcing legal transitions only (Pending→Confirmed/Declined,
Confirmed→Out for delivery, Out for delivery→Delivered & paid; Declined and
Delivered & paid are terminal). Decline restores stock via IInventoryService;
approve does not touch stock further.

Do not build products/collections management — that's Module 14.

When done: confirm you can approve one seeded order, decline another (reason
required, stock restores, reason appears on the tracking page from Module
10), and walk a third through the full Confirmed→Delivered path. Update
CURRENT_STATUS.md.
```

## Module 14 — Admin products & collections management

```
Read AGENTS.md, MODULE_BREAKDOWN.md, and PRD.md's Inventory acceptance
criteria. Build only Module 14.

Scope: ProductsController and CollectionsController (Admin area) — add/edit
products including stock, and manage categories/collections. Follow the
plural admin-controller naming convention from ARCHITECTURE.md.

When done: confirm a newly added product immediately appears on the
storefront Collections page (Module 6) without a restart. Update
CURRENT_STATUS.md.
```

## Module 15 — Polish pass

```
Read AGENTS.md, MODULE_BREAKDOWN.md, and re-read UI_UX.md in full. Build
only Module 15.

Scope: verify every empty/edge state from UI_UX.md is wired up everywhere it
applies (not just where first implemented) — empty cart, no filter results,
404s, tracking no-match. Check responsive behavior at common breakpoints.
Confirm status pill colors and the hero treatment match the final palette
throughout, with no leftover deep-green styling anywhere.

When done: walk the full path — browse → cart → checkout → admin approve →
track → deliver — end to end with no rough edges. Update CURRENT_STATUS.md
and mark the project's core workflow complete.
```

## Related docs

- `MODULE_BREAKDOWN.md` — the build order and per-module scope these prompts implement
- `AGENTS.md` — operating rules every prompt above assumes
- `CURRENT_STATUS.md` — update after each module
