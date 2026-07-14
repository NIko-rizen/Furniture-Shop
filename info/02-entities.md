# Entities (Database Models)

All entities are in `ecommerce/Models/Entities/`. Each uses `[Key]` on `Id`, `[Required]`, `[StringLength]`, `[Column(TypeName = "decimal(18,2)")]` for decimals, and `[ForeignKey]` where appropriate.

---

## 1. ApplicationUser
- **File:** ApplicationUser.cs
- **Base Class:** IdentityUser (from Microsoft.AspNetCore.Identity)
- **Table:** AspNetUsers (EF Core Identity convention)
- **Properties:**
  - `FullName` (string?, max 200)
- **Navigation Properties:**
  - `Orders` (ICollection<Order>) — 1:N relationship

## 2. Category
- **File:** Category.cs
- **Table:** Categories
- **Properties:**
  - `Id` (int, PK, auto-increment)
  - `Name` (string, required, max 100)
  - `Slug` (string, required, max 100)
  - `Description` (string?, max 500)
  - `ImageUrl` (string?, max 500)
- **Navigation Properties:**
  - `Products` (ICollection<Product>) — 1:N relationship

## 3. Product
- **File:** Product.cs
- **Table:** Products
- **Properties:**
  - `Id` (int, PK, auto-increment)
  - `Name` (string, required, max 200)
  - `Description` (string?, max 2000)
  - `Price` (decimal, required, decimal(18,2))
  - `Stock` (int, required, default 0)
  - `Weight` (double?, nullable)
  - `Dimensions` (string?, max 100)
  - `Material` (string?, max 100)
  - `Color` (string?, max 100)
  - `IsActive` (bool, default true)
  - `IsFeatured` (bool, default false)
  - `CategoryId` (int, FK to Categories, REQUIRED)
  - `CreatedAt` (DateTime, default DateTime.UtcNow)
- **Navigation Properties:**
  - `Category` (Category, N:1, Restrict delete)
  - `Images` (ICollection<ProductImage>, 1:N, Cascade delete)
- **Indexes:**
  - IX_Products_IsFeatured (non-unique)
  - IX_Products_CategoryId (FK index)

## 4. ProductImage
- **File:** ProductImage.cs
- **Table:** ProductImages
- **Properties:**
  - `Id` (int, PK, auto-increment)
  - `ProductId` (int, FK to Products, Cascade delete)
  - `Url` (string, required, max 500)
- **Navigation Properties:**
  - `Product` (Product, N:1)

## 5. Order
- **File:** Order.cs
- **Table:** Orders
- **Properties:**
  - `Id` (int, PK, auto-increment)
  - `CustomerName` (string, required, max 100)
  - `Email` (string, required, max 100)
  - `Phone` (string, required, max 20)
  - `DeliveryAddress` (string, required, max 500)
  - `RequestedDeliveryDate` (DateTime)
  - `DeliveryTimeSlotId` (int?, FK to DeliveryTimeSlots, SET NULL)
  - `Status` (enum OrderStatus)
  - `DeclineReason` (string?, max 500)
  - `ApplicationUserId` (string?, FK to AspNetUsers.Id, SET NULL)
  - `Total` (decimal, decimal(18,2))
  - `CreatedAt` (DateTime, default DateTime.UtcNow)
- **Navigation Properties:**
  - `OrderItems` (ICollection<OrderItem>, 1:N, Cascade delete)
  - `DeliveryTimeSlot` (DeliveryTimeSlot?, N:1)
  - `ApplicationUser` (ApplicationUser?, N:1)
- **Indexes:**
  - IX_Orders_Status (non-unique)

## 6. OrderItem
- **File:** OrderItem.cs
- **Table:** OrderItems
- **Properties:**
  - `Id` (int, PK, auto-increment)
  - `OrderId` (int, FK to Orders, Cascade delete)
  - `ProductId` (int, FK to Products, Restrict delete)
  - `Quantity` (int)
  - `PriceAtOrder` (decimal, decimal(18,2)) — snapshot of product price at time of order
- **Navigation Properties:**
  - `Order` (Order, N:1)
  - `Product` (Product, N:1)

## 7. OrderStatus (Enum)
- **File:** OrderStatus.cs (inside Entities folder)
- **Values:**
  - `Pending` = 0 (保留中)
  - `Confirmed` = 1 (確認済み)
  - `OutForDelivery` = 2 (配送中)
  - `Delivered` = 3 (配達完了)
  - `Declined` = 4 (辞退)

## 8. DeliveryTimeSlot
- **File:** DeliveryTimeSlot.cs
- **Table:** DeliveryTimeSlots
- **Properties:**
  - `Id` (int, PK, auto-increment)
  - `Name` (string, required, max 100) — e.g. "午前", "午後", "夕方"
  - `StartTime` (TimeSpan)
  - `EndTime` (TimeSpan)
  - `SortOrder` (int)

## 9. BlockedDeliverySlot
- **File:** BlockedDeliverySlot.cs
- **Table:** BlockedDeliverySlots
- **Properties:**
  - `Id` (int, PK, auto-increment)
  - `Date` (DateTime, date-only portion used)
  - `DeliveryTimeSlotId` (int, FK to DeliveryTimeSlots, Cascade delete)
  - `Reason` (string?, max 200)
- **Navigation Properties:**
  - `DeliveryTimeSlot` (DeliveryTimeSlot, N:1)
- **Indexes:**
  - IX_BlockedDeliverySlots_Date_SlotId (UNIQUE on Date + DeliveryTimeSlotId)

## 10. SiteSetting
- **File:** SiteSetting.cs
- **Table:** SiteSettings
- **Properties:**
  - `Id` (int, PK, auto-increment)
  - `Key` (string, required, max 100)
  - `Value` (string?, max 2000)
- **Indexes:**
  - IX_SiteSettings_Key (UNIQUE)

## 11. FaqCategory
- **File:** FaqCategory.cs
- **Table:** FaqCategories
- **Properties:**
  - `Id` (int, PK, auto-increment)
  - `Name` (string, required, max 200)
- **Navigation Properties:**
  - `Items` (ICollection<FaqItem>, 1:N)

## 12. FaqItem
- **File:** FaqItem.cs
- **Table:** FaqItems
- **Properties:**
  - `Id` (int, PK, auto-increment)
  - `CategoryId` (int, FK to FaqCategories)
  - `Question` (string, required, max 500)
  - `Answer` (string, required, max 2000)
- **Navigation Properties:**
  - `Category` (FaqCategory, N:1)

---

## Entity Relationship Summary

```
ApplicationUser (1) -----< (N) Order (1) -----< (N) OrderItem (N) >----- (1) Product
                                 (N)                    (N)
                                  |                      |
                                  | (N:1, Restrict)      | (N:1, SetNull)
                                  |                      |
                                  v                      v
                          DeliveryTimeSlot         Category (1) -----< (N) Product (1) -----< (N) ProductImage

Category (1) -----< (N) Product (1) -----< (N) ProductImage
DeliveryTimeSlot (1) -----< (N) BlockedDeliverySlot
DeliveryTimeSlot (1) -----< (N) Order (SetNull on delete)
FaqCategory (1) -----< (N) FaqItem
```
