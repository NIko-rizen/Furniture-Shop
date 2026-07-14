# ViewModels

All ViewModels are in `ecommerce/Models/ViewModels/`. They are used for passing data between Controllers and Razor Views — EF entities are never passed directly to views.

---

## Customer-Facing ViewModels

### HomeViewModel
- **File:** HomeViewModel.cs
- **Used by:** HomeController.Index
- **Properties:**
  - `FeaturedProducts` (List<ProductViewModel>)
  - `Categories` (List<CategoryViewModel>)

### ProductViewModel
- **File:** ProductViewModel.cs
- **Properties:**
  - `Id` (int)
  - `Name` (string)
  - `Description` (string?)
  - `Price` (decimal)
  - `Stock` (int)
  - `Weight` (double?)
  - `Dimensions` (string?)
  - `Material` (string?)
  - `Color` (string?)
  - `IsActive` (bool)
  - `IsFeatured` (bool)
  - `CategoryId` (int)
  - `CategoryName` (string?)
  - `Images` (List<ProductImageViewModel>)
  - `PrimaryImageUrl` (string?) — computed from first image or null

### ProductImageViewModel
- **File:** ProductImageViewModel.cs
- **Properties:**
  - `Id` (int)
  - `Url` (string)
  - `ProductId` (int)

### CategoryViewModel
- **File:** CategoryViewModel.cs
- **Properties:**
  - `Id` (int)
  - `Name` (string)
  - `Slug` (string)
  - `Description` (string?)
  - `ImageUrl` (string?)
  - `ProductCount` (int)

### CollectionsIndexViewModel
- **File:** CollectionsIndexViewModel.cs
- **Used by:** CollectionsController.Index
- **Properties:**
  - `Products` (List<ProductViewModel>)
  - `Categories` (List<CategoryViewModel>)
  - `SelectedCategoryId` (int?)
  - `MinPrice` (decimal?)
  - `MaxPrice` (decimal?)
  - `SelectedMaterial` (string?)
  - `SelectedColor` (string?)
  - `SortBy` (string?) — "newest" or "price_asc"
  - `CurrentPage` (int)
  - `TotalPages` (int)
  - `Materials` (List<string>) — distinct materials from active products
  - `Colors` (List<string>) — distinct colors from active products

### ProductDetailViewModel
- **File:** ProductDetailViewModel.cs
- **Used by:** ProductController.Detail
- **Properties:**
  - `Product` (ProductViewModel)
  - `CategorySlug` (string?)
  - `AddToCartModel` (AddToCartViewModel) — embedded form model

### AddToCartViewModel
- **File:** AddToCartViewModel.cs
- **Used by:** Product Detail form
- **Properties:**
  - `ProductId` (int)
  - `Quantity` (int, default 1, range 1-99)

### CartViewModel
- **File:** CartViewModel.cs
- **Used by:** CartController.Index
- **Properties:**
  - `Items` (List<CartItemViewModel>)
  - `Subtotal` (decimal) — computed from items
  - `ItemCount` (int) — computed from items

### CartItemViewModel
- **File:** CartItemViewModel.cs
- **Properties:**
  - `ProductId` (int)
  - `Name` (string)
  - `Price` (decimal)
  - `Quantity` (int)
  - `ImageUrl` (string?)
  - `LineTotal` (decimal) — computed: Price * Quantity

### CartSummaryViewModel
- **File:** CartSummaryViewModel.cs
- **Used by:** Cart/Index partial, Checkout page
- **Properties:**
  - `ItemCount` (int)
  - `Subtotal` (decimal)

### CheckoutViewModel
- **File:** CheckoutViewModel.cs
- **Used by:** CheckoutController (GET renders, POST binds)
- **Properties:**
  - `CustomerName` (string, required)
  - `Email` (string, required, EmailAddress)
  - `Phone` (string, required, Phone)
  - `DeliveryAddress` (string, required)
  - `RequestedDeliveryDate` (DateTime, required)
  - `DeliveryTimeSlotId` (int, required)
  - `CartSummary` (CartSummaryViewModel?) — populated on GET
  - `AvailableSlots` (List<DeliveryTimeSlotViewModel>?) — populated on GET
  - `MinDeliveryDate` (DateTime) — set to today+1

### DeliveryTimeSlotViewModel
- **File:** DeliveryTimeSlotViewModel.cs
- **Properties:**
  - `Id` (int)
  - `Name` (string)
  - `StartTime` (TimeSpan)
  - `EndTime` (TimeSpan)
  - `SortOrder` (int)
  - `DisplayTime` (string?) — formatted "HH:mm～HH:mm"

### OrderConfirmationViewModel
- **File:** OrderConfirmationViewModel.cs
- **Used by:** OrderController.Confirmation
- **Properties:**
  - `Id` (int)
  - `CustomerName` (string)
  - `Email` (string)
  - `Phone` (string)
  - `DeliveryAddress` (string)
  - `RequestedDeliveryDate` (DateTime)
  - `DeliveryTimeSlotName` (string?)
  - `Status` (OrderStatus)
  - `Total` (decimal)
  - `CreatedAt` (DateTime)
  - `Items` (List<OrderItemViewModel>)

### OrderItemViewModel
- **File:** OrderItemViewModel.cs
- **Properties:**
  - `ProductId` (int)
  - `ProductName` (string)
  - `Quantity` (int)
  - `PriceAtOrder` (decimal)
  - `LineTotal` (decimal)
  - `ImageUrl` (string?)

### OrderTrackingViewModel
- **File:** OrderTrackingViewModel.cs
- **Used by:** OrderController.Tracking
- **Properties:**
  - `OrderId` (string) — for form input
  - `Email` (string) — for form input
  - `Order` (OrderConfirmationViewModel?) — populated after POST lookup
  - `NotFound` (bool) — set true when lookup fails

### AccountIndexViewModel
- **File:** AccountIndexViewModel.cs
- **Used by:** AccountController.Index
- **Properties:**
  - `UserFullName` (string?)
  - `TotalOrders` (int)
  - `PendingOrders` (int)
  - `TotalSpent` (decimal)
  - `Orders` (List<OrderSummaryViewModel>)

### OrderSummaryViewModel
- **File:** OrderSummaryViewModel.cs
- **Properties:**
  - `Id` (int)
  - `Status` (OrderStatus)
  - `Total` (decimal)
  - `CreatedAt` (DateTime)
  - `ItemCount` (int)

### FaqIndexViewModel
- **File:** FaqIndexViewModel.cs
- **Used by:** HomeController.Faq
- **Properties:**
  - `Categories` (List<FaqCategoryWithItemsViewModel>)

### FaqCategoryWithItemsViewModel
- **File:** FaqCategoryWithItemsViewModel.cs
- **Properties:**
  - `CategoryId` (int)
  - `CategoryName` (string)
  - `Items` (List<FaqItemViewModel>)

### FaqItemViewModel
- **File:** FaqItemViewModel.cs
- **Properties:**
  - `Id` (int)
  - `Question` (string)
  - `Answer` (string)

---

## Admin ViewModels

### AdminDashboardViewModel
- **File:** AdminDashboardViewModel.cs
- **Used by:** DashboardController.Index
- **Properties:**
  - `MonthlyRevenue` (decimal)
  - `TotalOrders` (int)
  - `PendingOrders` (int)
  - `LowStockCount` (int)
  - `RecentOrders` (List<OrderSummaryViewModel>)
  - `LowStockProducts` (List<LowStockProductViewModel>)
  - `RevenueData` (List<RevenueDataPoint>) — 30 days of revenue data

### RevenueDataPoint
- **File:** RevenueDataPoint.cs
- **Properties:**
  - `Date` (string) — formatted "M/d"
  - `Revenue` (decimal)

### LowStockProductViewModel
- **File:** LowStockProductViewModel.cs
- **Properties:**
  - `ProductId` (int)
  - `ProductName` (string)
  - `Stock` (int)

### AdminOrderListViewModel
- **File:** AdminOrderListViewModel.cs
- **Used by:** OrdersController.Index
- **Properties:**
  - `Orders` (List<AdminOrderSummaryViewModel>)
  - `CurrentStatusFilter` (OrderStatus?)

### AdminOrderSummaryViewModel
- **File:** AdminOrderSummaryViewModel.cs
- **Properties:**
  - `Id` (int)
  - `CustomerName` (string)
  - `Email` (string)
  - `Phone` (string)
  - `Status` (OrderStatus)
  - `Total` (decimal)
  - `CreatedAt` (DateTime)
  - `ItemCount` (int)

### AdminOrderDetailViewModel
- **File:** AdminOrderDetailViewModel.cs
- **Used by:** OrdersController.Detail
- **Properties:**
  - `Id` (int)
  - `CustomerName` (string)
  - `Email` (string)
  - `Phone` (string)
  - `DeliveryAddress` (string)
  - `RequestedDeliveryDate` (DateTime)
  - `DeliveryTimeSlotName` (string?)
  - `Status` (OrderStatus)
  - `DeclineReason` (string?)
  - `Total` (decimal)
  - `CreatedAt` (DateTime)
  - `Items` (List<OrderItemViewModel>)
  - `CanApprove` (bool) — true if Pending
  - `CanDecline` (bool) — true if Pending
  - `CanUpdateStatus` (bool) — true if Confirmed or OutForDelivery

### ProductAddViewModel
- **File:** ProductAddViewModel.cs
- **Used by:** ProductsController.Add (POST)
- **Properties:**
  - `Name` (string, required)
  - `Description` (string?)
  - `Price` (decimal, required, range 0.01-999999)
  - `Stock` (int, required, range 0-999999)
  - `Weight` (double?)
  - `Dimensions` (string?)
  - `Material` (string?)
  - `Color` (string?)
  - `IsActive` (bool)
  - `IsFeatured` (bool)
  - `CategoryId` (int, required)
  - `ImageFiles` (List<IFormFile>?) — uploaded images
  - `Categories` (List<CategoryViewModel>?) — for dropdown

### ProductEditViewModel
- **File:** ProductEditViewModel.cs
- **Used by:** ProductsController.Edit (POST)
- **Properties:** Same as ProductAddViewModel plus:
  - `ExistingImages` (List<ProductImageViewModel>?) — currently saved images

### CollectionAddViewModel
- **File:** CollectionAddViewModel.cs
- **Used by:** CollectionsController.Add/Edit (POST)
- **Properties:**
  - `Name` (string, required)
  - `Slug` (string, required)
  - `Description` (string?)
  - `ImageFile` (IFormFile?)
  - `ImageUrl` (string?) — existing image URL for edit

### ScheduleIndexViewModel
- **File:** ScheduleIndexViewModel.cs
- **Used by:** ScheduleController.Index
- **Properties:**
  - `Slots` (List<DeliveryTimeSlotViewModel>)

### ScheduleCalendarViewModel
- **File:** ScheduleCalendarViewModel.cs
- **Used by:** ScheduleController.Calendar
- **Properties:**
  - `Year` (int)
  - `Month` (int)
  - `MonthName` (string) — Japanese month name
  - `Days` (List<CalendarDayViewModel>)
  - `Slots` (List<DeliveryTimeSlotViewModel>)
  - `Today` (DateTime)

### CalendarDayViewModel
- **File:** CalendarDayViewModel.cs
- **Properties:**
  - `Date` (DateTime)
  - `Day` (int)
  - `DayOfWeek` (string)
  - `Status` (DayStatus enum)
  - `IsToday` (bool)
  - `IsPast` (bool)

### DayStatus (Enum, from Models/Enums/DayStatus.cs)
- `FullyAvailable` = 0 — all slots open
- `PartiallyAvailable` = 1 — some slots blocked
- `FullyBlocked` = 2 — all slots blocked
- `PastDate` = 3 — before today

### ScheduleDateDetailViewModel
- **File:** ScheduleDateDetailViewModel.cs
- **Used by:** ScheduleController.GetDateDetail (partial view)
- **Properties:**
  - `Date` (DateTime)
  - `Slots` (List<SlotStatusViewModel>)
  - `CanToggleFullDay` (bool) — true if not fully blocked

### SlotStatusViewModel
- **File:** SlotStatusViewModel.cs
- **Properties:**
  - `SlotId` (int)
  - `SlotName` (string)
  - `IsBlocked` (bool)
  - `BlockedSlotId` (int?) — DB ID of the block record
  - `Reason` (string?)

### BulkEditViewModel
- **File:** BulkEditViewModel.cs
- **Used by:** ScheduleController.BulkEdit (POST)
- **Properties:**
  - `StartDate` (DateTime)
  - `EndDate` (DateTime)
  - `SlotIds` (int[]) — selected slots to block/unblock
  - `Action` (string) — "block" or "open"

### SettingsViewModel
- **File:** SettingsViewModel.cs
- **Used by:** SettingsController.Index (POST)
- **Properties:**
  - `HeroImageFile` (IFormFile?)
  - `BannerImageFile` (IFormFile?)
  - `LogoImageFile` (IFormFile?)
  - `BrandName` (string)
  - `BrandDescription` (string?)
  - `FacebookUrl` (string?)
  - `InstagramUrl` (string?)
  - `TwitterUrl` (string?)
  - `PinterestUrl` (string?)
  - `YoutubeUrl` (string?)
  - `PhoneNumber` (string?)
  - `Email` (string?)
  - `Address` (string?)
  - `CopyrightText` (string?)
  - `HeroImageUrl` (string?) — existing URL
  - `BannerImageUrl` (string?) — existing URL
  - `LogoImageUrl` (string?) — existing URL

### LayoutSettingsViewModel
- **File:** LayoutSettingsViewModel.cs
- **Used by:** PopulateLayoutSettingsFilter (global action filter) to pass settings to _Layout.cshtml
- **Properties:**
  - `BrandName` (string, default "Osaka Taiko")
  - `BrandDescription` (string?)
  - `FacebookUrl` (string?)
  - `InstagramUrl` (string?)
  - `TwitterUrl` (string?)
  - `PinterestUrl` (string?)
  - `YoutubeUrl` (string?)
  - `PhoneNumber` (string?)
  - `Email` (string?)
  - `Address` (string?)
  - `CopyrightText` (string?)
  - `HeroImageUrl` (string?)
  - `BannerImageUrl` (string?)
  - `LogoImageUrl` (string?)

### FaqCategoryAddViewModel
- **File:** FaqCategoryAddViewModel.cs
- **Used by:** FaqController.AddCategory/EditCategory (POST)
- **Properties:**
  - `Name` (string, required)

### FaqItemAddViewModel
- **File:** FaqItemAddViewModel.cs
- **Used by:** FaqController.AddItem/EditItem (POST)
- **Properties:**
  - `CategoryId` (int, required)
  - `Question` (string, required)
  - `Answer` (string, required)

### ErrorViewModel
- **File:** ErrorViewModel.cs (at ecommerce/Models/ErrorViewModel.cs)
- **Properties:**
  - `RequestId` (string?)
  - `ShowRequestId` (bool) — computed from RequestId != null
