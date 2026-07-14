# Business Rules

## 1. Order Lifecycle

### Status Flow
```
Pending ──► Confirmed ──► OutForDelivery ──► Delivered
   │
   └──► Declined
```
- Declined and Delivered are terminal states
- No status can go back to a previous state
- Status transitions are validated by `OrderService.IsValidTransition()`

### Order Creation (CreateOrderAsync)
1. Called from CheckoutController POST
2. Runs within `IsolationLevel.Serializable` database transaction
3. Validates cart is not empty
4. For each cart item:
   - Checks product exists in DB
   - Checks product is active (IsActive = true)
   - Checks Stock >= requested Quantity
   - Reduces Stock by Quantity via `InventoryService.ReserveStockAsync()`
5. Creates Order entity with:
   - Status = OrderStatus.Pending
   - Total = sum of (cart item price × quantity)
6. Creates OrderItem for each cart item:
   - PriceAtOrder = current Product.Price (snapshot)
7. Returns (Success, OrderId, Error) tuple
8. On error: transaction rolled back, stock restored

### Order Approval (ApproveOrderAsync)
- Only applicable for Pending orders
- Changes status to Confirmed
- No other side effects

### Order Declination (DeclineOrderAsync)
- Only applicable for Pending orders
- Requires non-empty decline reason
- Restores stock for each order item via `InventoryService.RestoreStockAsync()`
- Sets DeclineReason field
- Status becomes Declined

### Order UpdateStatus (UpdateOrderStatusAsync)
- Validates transition rules
- Returns error for invalid transitions
- Used for: Confirmed → OutForDelivery, OutForDelivery → Delivered

## 2. Inventory Management

### Stock Validation (CheckAvailableStockAsync)
- Product must exist
- Product must be active (IsActive = true)
- Stock >= requested quantity

### Stock Reservation (ReserveStockAsync)
- Decrements Product.Stock by quantity
- Called within order creation transaction

### Stock Restoration (RestoreStockAsync)
- Increments Product.Stock by quantity
- Called when order is declined
- No upper limit check on restoration

### Low Stock Threshold
- Low stock alert when stock <= 5

## 3. Shopping Cart

### Storage
- Server-side session storage (JSON serialization)
- Session key: "Cart"
- Cart is NOT persisted to database
- Cart is lost when session expires or is cleared

### Guest Checkout Support
- Cart works for unauthenticated users
- No anonymous user cart tables needed
- During checkout, user provides name/email/phone/address as form fields (no login required)

### Cart Operations
- **Add:** If product already in cart, increments quantity; otherwise adds new item
- **Update:** Sets quantity to specified value; if quantity <= 0, removes item
- **Remove:** Removes item entirely
- **Clear:** Removes all items

### Admin Restriction
- Admin users are FORBIDDEN from using the cart (returns 403)
- Checked in CartController.OnActionExecuting

## 4. Delivery Schedule

### Time Slot Management
- Admin defines available time slots (name, start/end time, sort order)
- Default slots: Morning (9-12), Afternoon (13-15), Evening (15-17)

### Date Blocking Logic
- Individual slot blocking: Block a specific slot on a specific date
- Day-level blocking: Block ALL slots for a specific date
- Bulk operations: Block/unblock multiple slots across a date range
- No duplicate blocks (UNIQUE index on Date + SlotId)

### Day Status Computation
- **PastDate:** Any date before today
- **FullyBlocked:** All defined slots are blocked for that date
- **PartiallyAvailable:** Some slots are blocked, some are not
- **FullyAvailable:** No slots are blocked for that date

### Available Slot Lookup
- `GetAvailableSlotsForDateAsync(date)`: Returns slots that are NOT blocked for the given date
- Used by Checkout page via AJAX when user selects a delivery date
- `GetNextAvailableDateAsync()`: Finds next date with at least one available slot (searches up to 60 days ahead)

## 5. Settings (Key-Value Store)

### Settings Management
- All site settings stored in SiteSettings table as key-value pairs
- Keys are unique (unique index)
- Admin can update settings via Settings page
- Settings are loaded globally via PopulateLayoutSettingsFilter for use in layouts

### Default Settings
- BrandName: "Osaka Taiko"
- BrandDescription: Japanese text describing the shop
- CopyrightText: "© 2024 Osaka Taiko. All rights reserved."
- Various social media URLs (can be empty/not set)

## 6. Order Tracking

### Lookup Method
- Uses OrderId (string representation of int Id) + Email
- Same generic "not found" message for:
  - Wrong OrderId
  - Wrong Email
  - OrderId + Email combination not found
- This prevents order enumeration attacks

### Pricing Snapshot
- OrderItem.PriceAtOrder stores the Product.Price at the time the order was placed
- Future price changes do NOT affect existing orders

## 7. FAQ

### Management
- Categories: Simple name-based grouping
- Items: Question + Answer pairs within a category
- Deleting a category cascades to delete all items in that category
- Categories ordered alphabetically by name

## 8. Data Seeding

### Startup Behavior
- Admin role created if not exists
- Admin user created if not exists
- All seed data (categories, products, images, time slots, sample orders, settings, FAQ) created only if database is empty (no data)
- Safe to run multiple times

## 9. Payment
- No payment gateway integration
- Cash on delivery only (school project scope)
- No email/SMS notifications (tracking page is sole status source)
