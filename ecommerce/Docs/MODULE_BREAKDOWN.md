# Module breakdown

A build order for developing this project one module at a time, verifying each one works before moving to the next. Each module lists what it depends on, what's included, and how to know it's done — so you (or an AI assistant helping with just that module) never need the whole system built to make progress.

**How to use this with an AI assistant:** when starting a module, share this file plus `CURRENT_STATUS.md` plus whichever of `PRD.md` / `ARCHITECTURE.md` / `UI_UX.md` sections are relevant to that module — not the whole doc set every time. Update `CURRENT_STATUS.md` when a module is done before starting the next.

---

## Module 1 — Foundation

**Depends on:** nothing
**Includes:**
- Solution + project setup, folder structure per `ARCHITECTURE.md`
- `ApplicationDbContext`, entities: `Product`, `ProductImage`, `Category`, `Order`, `OrderItem`, `ApplicationUser`
- Initial migration, LocalDB connection string
**Done when:** `dotnet ef database update` runs clean and creates all tables with correct relationships (check via SSMS/Server Explorer, no code needed yet).

## Module 2 — Identity & Areas

**Depends on:** Module 1
**Includes:**
- ASP.NET Core Identity scaffolding, `Admin` role
- `Areas/Admin` and `Areas/Identity` structure, `[Authorize(Roles = "Admin")]` wiring
- Admin account bootstrapping (seeded on startup, per `ARCHITECTURE.md`)
**Done when:** you can register a normal account, and the seeded admin account can log in and hit a placeholder `/Admin` page that a normal account is blocked from.

## Module 3 — Seed data

**Depends on:** Module 1
**Includes:**
- Category/product/image seed data per the seed data plan in `ARCHITECTURE.md`
- A handful of seeded sample orders across different statuses
**Done when:** querying the DB directly (or a scratch controller) shows the expected categories, products, and orders — no UI needed yet.

## Module 4 — Shared layout & design tokens

**Depends on:** Module 1
**Includes:**
- `_Layout.cshtml` (storefront) and `_AdminLayout.cshtml` (admin), nav, footer
- CSS variables/tokens for the palette and typography from `UI_UX.md`
- Base button, card, and pill styles reused across later modules
**Done when:** two blank pages (one storefront, one admin) render with correct fonts, colors, and nav — no real content yet, just the shell.

## Module 5 — Home page

**Depends on:** Modules 3, 4
**Includes:** hero banner (soft sage — final version), featured collections row
**Done when:** Home renders using seeded categories, matches `UI_UX.md` Home notes.

## Module 6 — Collections & Collection detail

**Depends on:** Modules 3, 4
**Includes:**
- Sidebar filters (category, price, material, color), sort dropdown, pagination (12/page)
- Empty-results state, per `UI_UX.md` edge states
**Done when:** you can browse, filter, sort, and page through seeded products, and an over-filtered query shows the empty state instead of a blank grid.

## Module 7 — Product detail

**Depends on:** Modules 3, 4
**Includes:** image + thumbnail strip, price, bullet features, description, add-to-cart button, out-of-stock state (using the seeded `Stock = 0` product)
**Done when:** a product page renders correctly for both an in-stock and the out-of-stock seeded product; invalid slug shows the styled 404.

## Module 8 — Cart

**Depends on:** Module 7
**Includes:** `ICartService` (session-based), cart page (line items, quantity stepper, subtotal, order summary), empty-cart state
**Done when:** adding items from product pages, changing quantities, and removing items all correctly update the session cart and totals; emptying the cart shows the empty state.

## Module 9 — Checkout & order creation

**Depends on:** Module 8
**Includes:**
- `IInventoryService` (stock check/reserve), `IOrderService` (create order from cart)
- Checkout form (name, address, phone, delivery date) with validation
- Transactional stock-reduction + order creation
**Done when:** submitting checkout creates a Pending order, reduces stock for each line item, and clears the cart; two rapid submissions against the last unit of stock don't both succeed.

## Module 10 — Order confirmation & tracking

**Depends on:** Module 9
**Includes:** order confirmation page (post-checkout), tracking page (order ID + email lookup), generic no-match message for both wrong ID and wrong email
**Done when:** a real order can be tracked by ID + email; a wrong email on a valid ID and a nonexistent ID both show the identical generic message.

## Module 11 — Customer account (optional)

**Depends on:** Modules 2, 9
**Includes:** login/register pages (from Identity scaffolding), account page showing order history for logged-in users
**Done when:** a logged-in customer's past orders show on their account page; guest checkout still works without an account.

## Module 12 — Admin dashboard

**Depends on:** Modules 2, 3
**Includes:** stat cards (total orders, pending orders, low-stock count using `Stock < 5`), sidebar nav
**Done when:** dashboard numbers match what's actually in the seeded data.

## Module 13 — Admin orders

**Depends on:** Modules 9, 12
**Includes:** orders list (filterable by status), order detail with approve / decline (reason required) / status update actions, stock restore on decline
**Done when:** you can approve a Pending order into Confirmed, decline another with a reason (stock restores and reason shows on the tracking page), and walk one order through Confirmed → Out for delivery → Delivered & paid.

## Module 14 — Admin products & collections management

**Depends on:** Module 12
**Includes:** products list (add/edit/manage stock), collections (category) management
**Done when:** you can add a new product through the UI and immediately see it appear on the storefront Collections page.

## Module 15 — Polish pass

**Depends on:** everything above
**Includes:** responsive check, verifying all empty/edge states from `UI_UX.md` are wired up everywhere (not just where first implemented), final pass on status-pill colors and hero treatment matching the final palette
**Done when:** a full walkthrough — browse → cart → checkout → admin approve → track → deliver — works end to end with no rough edges.

---

## Related docs

- `PROJECT_OVERVIEW.md` — scope, stack, constraints
- `PRD.md` — business rules this build implements
- `ARCHITECTURE.md` — data model, services, seed data, admin bootstrapping
- `UI_UX.md` — visual design, edge/empty states
- `CURRENT_STATUS.md` — mark modules done here as you complete them
