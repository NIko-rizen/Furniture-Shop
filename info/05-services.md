# Services

All services are registered in DI in `Program.cs`. Each has an interface and an implementation in `ecommerce/Services/`.

---

## 1. ICartService / CartService

**Interface methods:**
- `Cart GetCart()` — retrieves cart from session (deserializes JSON); returns empty cart if none
- `void AddItem(int productId, string name, decimal price, string? imageUrl, int quantity = 1)` — adds item or increments quantity if product exists
- `void UpdateQuantity(int productId, int quantity)` — updates quantity; removes item if quantity <= 0
- `void RemoveItem(int productId)` — removes item from cart
- `void Clear()` — clears entire cart from session
- `int GetItemCount()` — returns total number of items in cart

**Implementation details:**
- Cart stored as JSON string in session under key "Cart"
- Uses `IHttpContextAccessor` to access `ISession`
- Session key: `"Cart"`
- `Cart` POCO has `List<CartItem> Items` and computed `decimal Subtotal`
- `CartItem` POCO has ProductId, Name, Price, Quantity, ImageUrl, computed LineTotal

**Cart POCO (ecommerce/Models/Cart.cs):**
```csharp
public class Cart {
    public List<CartItem> Items { get; set; } = new();
    public decimal Subtotal => Items.Sum(i => i.LineTotal);
}
public class CartItem {
    public int ProductId { get; set; }
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public string? ImageUrl { get; set; }
    public decimal LineTotal => Price * Quantity;
}
```

---

## 2. IOrderService / OrderService

**Interface methods:**
- `Task<(bool Success, int OrderId, string Error)> CreateOrderAsync(CheckoutViewModel model, string? userId)` — creates order within Serializable transaction
- `Task<Order?> GetOrderByIdAsync(int orderId)` — single order with items, product names, images, delivery slot
- `Task<List<Order>> GetOrdersByUserAsync(string userId)` — user's orders, ordered by CreatedAt desc
- `Task<List<Order>> GetAllOrdersAsync(OrderStatus? statusFilter = null)` — all orders, ordered by CreatedAt desc
- `Task<bool> ApproveOrderAsync(int orderId)` — Pending -> Confirmed
- `Task<bool> DeclineOrderAsync(int orderId, string reason)` — Pending -> Declined (restores stock)
- `Task<(bool Success, string Error)> UpdateOrderStatusAsync(int orderId, OrderStatus newStatus)` — validates and applies status transition
- `Task<Order?> GetOrderByOrderIdAndEmailAsync(string orderIdStr, string email)` — for tracking lookup
- `Task<decimal> GetMonthlyRevenueAsync()` — sum of Delivered orders for current month
- `Task<List<(DateTime Date, decimal Revenue)>> GetRevenueDataAsync(int days)` — daily revenue for chart

**Order Creation Transaction (Serializable isolation):**
1. Begin transaction with IsolationLevel.Serializable
2. Validate cart not empty
3. For each item:
   - Check product exists and is active
   - Check stock >= requested quantity
   - Reduce stock via InventoryService.ReserveStockAsync
4. Create Order entity with OrderStatus.Pending
5. Create OrderItem entities (snapshot PriceAtOrder = Product.Price)
6. SaveChanges
7. Commit transaction
8. Return (Success, OrderId, null) or (false, 0, errorMessage)

**Valid Status Transitions (IsValidTransition method):**
```
Pending      -> Confirmed  (approve)
Pending      -> Declined   (with reason, restores stock)
Confirmed    -> OutForDelivery
OutForDelivery -> Delivered
Declined     -> (terminal)
Delivered    -> (terminal)
```
Any other transition returns error.

---

## 3. IInventoryService / InventoryService

**Interface methods:**
- `Task<(bool Available, string Error)> CheckAvailableStockAsync(int productId, int quantity)` — checks product exists, is active, stock >= quantity
- `Task<bool> ReserveStockAsync(int productId, int quantity)` — decrements stock (used in order creation)
- `Task<bool> RestoreStockAsync(int productId, int quantity)` — increments stock (used when order declined)

**Implementation details:**
- Direct EF Core updates on Product.Stock
- Used by OrderService within Serializable transaction
- Low-stock threshold for alerts: stock <= 5

---

## 4. IDeliveryScheduleService / DeliveryScheduleService

**Interface methods:**
- `Task<List<DeliveryTimeSlot>> GetAllSlotsAsync()` — all slots ordered by SortOrder
- `Task<DeliveryTimeSlot?> GetSlotByIdAsync(int slotId)`
- `Task AddSlotAsync(string name, TimeSpan startTime, TimeSpan endTime, int sortOrder)`
- `Task UpdateSlotAsync(int id, string name, TimeSpan startTime, TimeSpan endTime, int sortOrder)`
- `Task DeleteSlotAsync(int slotId)`
- `Task BlockSlotAsync(DateTime date, int slotId, string? reason = null)` — creates BlockedDeliverySlot (ignores duplicate)
- `Task UnblockSlotAsync(int blockedSlotId)` — removes by ID
- `Task UnblockSlotByDateAndSlotAsync(DateTime date, int slotId)` — removes by composite key
- `Task<bool> IsSlotAvailableAsync(DateTime date, int slotId)` — checks if not blocked
- `Task<List<DeliveryTimeSlot>> GetAvailableSlotsForDateAsync(DateTime date)` — returns slots not blocked for date
- `Task<Dictionary<DateTime, DayStatus>> GetMonthStatusAsync(int year, int month)` — calendar data for a month
- `Task<ScheduleDateDetailViewModel> GetDateDetailAsync(DateTime date)` — per-slot toggle states for date detail panel
- `Task<DateTime?> GetNextAvailableDateAsync()` — finds next date with at least one available slot (searches up to 60 days ahead)
- `Task BulkUpdateAsync(DateTime startDate, DateTime endDate, int[] slotIds, string action)` — block or open in bulk across date range

**DayStatus logic (GetMonthStatusAsync):**
- PastDate: date < today
- FullyBlocked: all existing slots are blocked for that date
- PartiallyAvailable: some slots blocked, some available
- FullyAvailable: no blocks on any slot for that date

**Default delivery time slots (seed data):**
- 午前 (Morning): 9:00-12:00
- 午後 (Afternoon): 13:00-15:00
- 夕方 (Evening): 15:00-17:00

---

## 5. ISettingsService / SettingsService

**Interface methods:**
- `Task<string?> GetAsync(string key)` — get single setting by key
- `Task<Dictionary<string, string>> GetAllAsync()` — all settings as dictionary
- `Task SetAsync(string key, string value)` — update existing setting (throws if not found)
- `Task UpsertAsync(string key, string value)` — create or update setting

**Implementation details:**
- Key-value store pattern using SiteSetting entity
- Keys used: HeroImageUrl, BannerImageUrl, LogoImageUrl, BrandName, BrandDescription, FacebookUrl, InstagramUrl, TwitterUrl, PinterestUrl, YoutubeUrl, PhoneNumber, Email, Address, CopyrightText

---

## 6. IFaqService / FaqService

**Interface methods:**
- `Task<List<FaqCategory>> GetAllAsync()` — all categories with items included, ordered by name
- `Task<FaqCategory?> GetCategoryByIdAsync(int id)`
- `Task CreateCategoryAsync(string name)`
- `Task UpdateCategoryAsync(int id, string name)`
- `Task DeleteCategoryAsync(int id)` — cascades to delete all items in category
- `Task<FaqItem?> GetItemByIdAsync(int id)`
- `Task CreateItemAsync(int categoryId, string question, string answer)`
- `Task UpdateItemAsync(int id, string question, string answer)`
- `Task DeleteItemAsync(int id)`

---

## DI Registration (Program.cs)
```csharp
builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IInventoryService, InventoryService>();
builder.Services.AddScoped<IDeliveryScheduleService, DeliveryScheduleService>();
builder.Services.AddScoped<ISettingsService, SettingsService>();
builder.Services.AddScoped<IFaqService, FaqService>();
```
