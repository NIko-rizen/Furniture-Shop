# Controllers and Routes

## Route Configuration (from Program.cs)
```csharp
// Area route (Admin) — must be registered before default
pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}"

// Default route (customer-facing)
pattern: "{controller=Home}/{action=Index}/{id?}"

// Identity Razor Pages (Areas/Identity/Pages)
app.MapRazorPages();
```

---

## Customer-Facing Controllers

### HomeController (ecommerce/Controllers/HomeController.cs)
- **Route prefix:** `/Home` or `/`
- **Authorization:** None

| Action | HTTP Method | URL | Parameters | Return View | Description |
|--------|-------------|-----|------------|-------------|-------------|
| Index | GET | `/` or `/Home` | none | Home/Index | Home page: featured products (up to 6), all categories (up to 7), hero section |
| Privacy | GET | `/Home/Privacy` | none | Home/Privacy | Static privacy policy page |
| Contact | GET | `/Home/Contact` | none | Home/Contact | Static contact page |
| About | GET | `/Home/About` | none | Home/About | Static about page |
| Faq | GET | `/Home/Faq` | none | Home/Faq | Lists all FAQ categories with their items |
| Error | GET | `/Home/Error` | statusCode (int?) | Home/Error (or NotFound) | Error page; returns NotFound view for 404 |

### ProductController (ecommerce/Controllers/ProductController.cs)
- **Route prefix:** `/Product`
- **Authorization:** None

| Action | HTTP Method | URL | Parameters | Return View | Description |
|--------|-------------|-----|------------|-------------|-------------|
| Detail | GET | `/Product/Detail` | id (int) | Product/Detail | Single product detail with images, breadcrumb |

### CollectionsController (ecommerce/Controllers/CollectionsController.cs)
- **Route prefix:** `/Collections`
- **Authorization:** None

| Action | HTTP Method | URL | Parameters | Return View | Description |
|--------|-------------|-----|------------|-------------|-------------|
| Index | GET | `/Collections` | categoryId (int?), minPrice (decimal?), maxPrice (decimal?), material (string?), color (string?), sortBy (string?), page (int=1) | Collections/Index | Filterable/paginated product grid (12 per page) |

### CartController (ecommerce/Controllers/CartController.cs)
- **Route prefix:** `/Cart`
- **Authorization:** Blocks admin users (OnActionExecuting checks IsInRole("Admin") and returns Forbid())

| Action | HTTP Method | URL | Parameters | Return View | Description |
|--------|-------------|-----|------------|-------------|-------------|
| Index | GET | `/Cart` | none | Cart/Index | Cart contents with items, quantity steppers, total |
| Add | POST | `/Cart/Add` | productId (int), quantity (int=1) | Redirect to Cart/Index | Add item to session cart (accumulates if exists) |
| Update | POST | `/Cart/Update` | productId (int), quantity (int) | Redirect to Cart/Index | Update item quantity; removes if <= 0 |
| Remove | POST | `/Cart/Remove` | productId (int) | Redirect to Cart/Index | Remove item entirely |
| Clear | POST | `/Cart/Clear` | none | Redirect to Cart/Index | Clear entire cart |

### CheckoutController (ecommerce/Controllers/CheckoutController.cs)
- **Route prefix:** `/Checkout`
- **Authorization:** None

| Action | HTTP Method | URL | Parameters | Return View | Description |
|--------|-------------|-----|------------|-------------|-------------|
| Index | GET | `/Checkout` | none | Checkout/Index | Checkout form with order summary |
| Index | POST | `/Checkout` | CheckoutViewModel (model bound) | Redirect to Order/Confirmation (success) or Checkout/Index (failure) | Submit order, validates stock, creates Order entity, clears cart |
| GetAvailableSlots | GET | `/Checkout/GetAvailableSlots` | date (DateTime) | JSON array of available DeliveryTimeSlot | AJAX endpoint for loading slots by date |

### OrderController (ecommerce/Controllers/OrderController.cs)
- **Route prefix:** `/Order`
- **Authorization:** None

| Action | HTTP Method | URL | Parameters | Return View | Description |
|--------|-------------|-----|------------|-------------|-------------|
| Confirmation | GET | `/Order/Confirmation` | id (int) | Order/Confirmation | Post-checkout thank-you page with order details |
| Tracking | GET | `/Order/Tracking` | orderId (string?), email (string?) | Order/Tracking | Tracking form (GET = empty form, POST = lookup) |
| Tracking | POST | `/Order/Tracking` | orderId (string), email (string) | Order/Tracking | Lookup order by OrderId + Email; same error for wrong ID or email (anti-enumeration) |

### AccountController (ecommerce/Controllers/AccountController.cs)
- **Route prefix:** `/Account`
- **Authorization:** `[Authorize]`

| Action | HTTP Method | URL | Parameters | Return View | Description |
|--------|-------------|-----|------------|-------------|-------------|
| Index | GET | `/Account` | none | Account/Index | User's order history with summary cards (total orders, pending, total spent) |

---

## Admin Area Controllers (ecommerce/Areas/Admin/Controllers/)
- **Route prefix:** `/Admin/{controller}/{action}/{id?}`
- **Authorization:** `[Authorize(Roles = "Admin")]` on each controller

### DashboardController
| Action | HTTP Method | Parameters | Return View | Description |
|--------|-------------|------------|-------------|-------------|
| Index | GET | none | Dashboard/Index | Stats: monthly revenue, total/pending/low-stock counts, recent orders (5), low-stock products (5), 30-day revenue bar chart data |

### OrdersController
| Action | HTTP Method | Parameters | Return View | Description |
|--------|-------------|------------|-------------|-------------|
| Index | GET | statusFilter (OrderStatus?) | Orders/Index | Order list filterable by status |
| Detail | GET | id (int) | Orders/Detail | Single order detail with items, action buttons |
| Approve | POST | id (int) | Redirect to Detail | Pending -> Confirmed |
| Decline | POST | id (int), declineReason (string) | Redirect to Detail | Pending -> Declined (with reason, restores stock) |
| UpdateStatus | POST | id (int), newStatus (OrderStatus) | Redirect to Detail | Status transition (e.g. Confirmed -> OutForDelivery) |

### ProductsController
| Action | HTTP Method | Parameters | Return View |
|--------|-------------|------------|-------------|
| Index | GET | none | Products/Index |
| Add | GET | none | Products/Add |
| Add | POST | ProductAddViewModel | Redirect to Index |
| Edit | GET | id (int) | Products/Edit |
| Edit | POST | id (int), ProductEditViewModel | Redirect to Index |
| DeleteImage | POST | imageId (int) | JSON { success: bool } |

### CollectionsController
| Action | HTTP Method | Parameters | Return View |
|--------|-------------|------------|-------------|
| Index | GET | none | Collections/Index |
| Add | GET | none | Collections/Add |
| Add | POST | CollectionAddViewModel | Redirect to Index |
| Edit | GET | id (int) | Collections/Edit |
| Edit | POST | id (int), CollectionAddViewModel | Redirect to Index |

### ScheduleController
| Action | HTTP Method | Parameters | Return View |
|--------|-------------|------------|-------------|
| Index | GET | none | Schedule/Index (time slots list) |
| AddSlot | POST | name, startTime, endTime, sortOrder | Redirect to Index |
| EditSlot | GET | id (int) | Partial view for edit |
| EditSlot | POST | id (int), name, startTime, endTime, sortOrder | Redirect to Index |
| DeleteSlot | POST | id (int) | Redirect to Index |
| Calendar | GET | year (int?), month (int?) | Schedule/Calendar |
| ToggleBlock | POST | date (DateTime), slotId (int) | JSON { success: bool } |
| BlockDay | POST | date (DateTime) | JSON { success: bool } |
| OpenDay | POST | date (DateTime) | JSON { success: bool } |
| BulkEdit | POST | startDate, endDate, slotIds (int[]), action ("block" or "open") | JSON { success: bool } |
| GetDateDetail | GET | date (DateTime) | Partial view (Schedule/_DateDetail) |

### SettingsController
| Action | HTTP Method | Parameters | Return View |
|--------|-------------|------------|-------------|
| Index | GET | none | Settings/Index |
| Index | POST | SettingsViewModel | Settings/Index (re-renders with success message) |

### FaqController
| Action | HTTP Method | Parameters | Return View |
|--------|-------------|------------|-------------|
| Index | GET | none | Faq/Index |
| AddCategory | GET | none | Faq/AddCategory |
| AddCategory | POST | FaqCategoryAddViewModel | Redirect to Index |
| EditCategory | GET | id (int) | Faq/EditCategory |
| EditCategory | POST | id (int), FaqCategoryAddViewModel | Redirect to Index |
| DeleteCategory | POST | id (int) | Redirect to Index |
| AddItem | GET | categoryId (int) | Faq/AddItem |
| AddItem | POST | FaqItemAddViewModel | Redirect to Index |
| EditItem | GET | id (int) | Faq/EditItem |
| EditItem | POST | id (int), FaqItemAddViewModel | Redirect to Index |
| DeleteItem | POST | id (int) | Redirect to Index |

---

## Identity Pages (Areas/Identity/Pages/Account/)
Scaffolded ASP.NET Core Identity UI pages:
- `/Identity/Account/Login`
- `/Identity/Account/Register`
- `/Identity/Account/Logout`
- `/Identity/Account/Manage/*` (profile management)
- Mapped via `app.MapRazorPages()`
