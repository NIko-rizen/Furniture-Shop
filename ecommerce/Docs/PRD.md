# Product requirements document (PRD)

## User roles

### Guest
- Can browse all products and collections
- Can add items to cart (session-based, no account needed)
- Can complete checkout and place an order without creating an account
- Can track an order later using **order ID + email**

### Customer (optional account)
- Everything a guest can do
- Can register / log in
- Can view their own order history when logged in
- Account is optional — never required to browse or purchase

### Admin
- Single admin role for this project (no multi-tier permissions)
- Logs in separately via the Admin area
- Manages orders, inventory, and collections

## Core workflow

1. Customer browses Home / Collections
2. Customer views a product and adds it to the cart
3. Customer reviews cart, adjusts quantities, proceeds to checkout
4. Customer enters delivery info: name, address, phone, requested delivery date
5. Customer submits the order (no payment collected — cash on delivery)
6. Order appears in the admin dashboard as **Pending**, and stock for each item is immediately reserved (reduced)
7. Admin reviews the order:
   - **Approves** → order moves to **Confirmed**
   - **Declines** → admin must provide a decline reason; order moves to **Declined**, and reserved stock is **restored**
8. Once Confirmed, admin updates status as fulfillment progresses:
   - **Confirmed** → **Out for delivery** → **Delivered & paid** (cash collected on delivery)
9. Customer can check current order status at any time via the tracking page (order ID + email lookup) — no notifications are sent proactively

## Order status states

| Status | Meaning | Triggered by |
|---|---|---|
| Pending | Order submitted, awaiting admin review | Customer submits checkout |
| Confirmed | Admin approved the order | Admin action |
| Out for delivery | Order is being fulfilled/shipped | Admin action |
| Delivered & paid | Order delivered, cash collected | Admin action |
| Declined | Admin rejected the order | Admin action, requires a reason |

Declined and Delivered & paid are terminal states — no further transitions from either.

## Business rules

- **Stock changes**: reduced immediately when an order is placed (Pending). If the order is later declined, stock is restored. If confirmed, the reduction is permanent.
- **Decline requires a reason**: admin cannot decline an order without entering a reason (e.g. "out of stock"). This reason is visible to the customer on the tracking page.
- **Guest checkout is always available**: an account is never required to complete a purchase.
- **Guest order tracking**: a guest looks up their order using order ID + email. No login required for this lookup.
- **No online payment**: the app never collects payment details. Total is informational until cash is collected on delivery.
- **No customer notifications**: the system does not send email/SMS on status changes. The tracking page is the only source of order status for the customer.
- **Price snapshot**: each order item stores the product's price at the time of order (not a live reference to current product price), so later price changes don't affect historical orders.
- **Low stock threshold**: a product is flagged as "low stock" on the admin dashboard when `Stock < 5`. This is a simple constant for now, not a per-product configurable setting.

## Site map

### Customer-facing
- Home
- Collections (category listing)
- Collection detail (products within a category)
- Product detail
- Cart
- Checkout (delivery info form)
- Order confirmation page
- Order tracking page (order ID + email lookup)
- Login / register (optional)
- Account page (order history, if logged in)

### Admin-facing
- Admin login
- Dashboard (overview: pending order count, low stock alerts, recent orders)
- Orders list (filterable by status)
- Order detail (approve / decline with reason / update status)
- Products list (add / edit / manage stock)
- Collections management

## Acceptance criteria (by feature)

**Checkout**
- A guest can complete checkout without registering
- An order cannot be submitted without name, address, phone, and requested delivery date
- Submitting an order creates the order as Pending and reserves stock for every line item

**Admin order review**
- Admin can view all Pending orders
- Declining an order without a reason is blocked
- Declining restores stock for every line item on that order
- Approving moves the order to Confirmed and does not touch stock further

**Order tracking**
- A guest can retrieve their order status using order ID + email
- An incorrect email for a valid order ID does not reveal the order (basic guard against enumeration)

**Inventory**
- Product stock is visible and editable from the admin Products page
- Stock displayed to customers reflects reserved (not just physical) quantity, so oversells are prevented

## Related docs

- `PROJECT_OVERVIEW.md` — scope, stack, constraints
- `ARCHITECTURE.md` — technical structure and data model
- `UI_UX.md` — visual and layout design
- `CURRENT_STATUS.md` — build progress log
