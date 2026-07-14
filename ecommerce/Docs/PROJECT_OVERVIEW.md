# Project overview

## What this is

A furniture e-commerce web application built as a school project. Customers browse a furniture catalog, add items to a cart, and place orders using cash on delivery (COD) — no online payment processing. Orders are reviewed and managed by an admin through a separate dashboard.

This is not a production system. It is built to demonstrate solid full-stack engineering practices (clean architecture, correct business logic, a working end-to-end demo) for academic evaluation, not to be deployed or used by real customers.

## Tech stack

- **Framework**: ASP.NET Core MVC
- **ORM**: Entity Framework Core
- **Database**: SQL Server LocalDB (local development only)
- **Auth**: ASP.NET Core Identity (for optional customer accounts and admin login)
- **Cart storage**: Server-side session state (not database-backed)
- **Frontend**: Razor views, MVC pattern (no separate SPA framework)

## Scope

### In scope
- Customer-facing storefront: home, collections/categories, product detail, cart, checkout, guest order tracking
- Optional customer accounts (guest checkout is always available)
- Admin dashboard: order management (approve/decline/update status), inventory/product management, collections management
- Full order lifecycle: Pending → Confirmed → Out for delivery → Delivered & paid, with a Declined branch
- Stock management tied to order status changes (reserve on order, restore on decline)

### Explicitly out of scope
- **Online payment processing** — cash on delivery only, no payment gateway integration
- **Deployment / hosting** — the app runs locally for demo purposes only; no cloud hosting, no production environment
- **Customer notifications** — no email or SMS; customers check order status manually via the tracking page
- **Multi-admin roles / permissions** — a single admin role is sufficient
- **Formal documentation deliverables** — no UML diagrams or written reports are required by the assignment; these `.md` files exist to support AI-assisted development, not as a grading artifact

## Running locally

- Requires SQL Server LocalDB (ships with Visual Studio) and the .NET SDK matching the project's target framework
- Connection string lives in `appsettings.Development.json`, pointing at `(localdb)\\mssqllocaldb`
- On first run: apply migrations (`dotnet ef database update` or via Package Manager Console), which also runs the seed data described in `ARCHITECTURE.md`
- Admin login uses the seeded demo credentials described in `ARCHITECTURE.md` under "Admin account bootstrapping"
- No environment variables, external services, or payment gateway setup needed — everything runs against LocalDB with no external dependencies, per the out-of-scope list below

## Grading context

- The project is demoed locally, not deployed — only the developer needs to run it
- Code quality and correct implementation of the workflow are what's evaluated, not infrastructure or ops work
- No separate documentation/report is required as a submission artifact

## Related docs

- `PRD.md` — business rules, user roles, order lifecycle, site map, acceptance criteria
- `ARCHITECTURE.md` — folder structure, data model, service layer, technical decisions
- `UI_UX.md` — visual style (palette, typography, layout patterns), page-by-page design notes
- `CURRENT_STATUS.md` — living log of what's built, in progress, and decided as work continues
