# Database Schema

## Connection
- **Server:** (localdb)\mssqllocaldb
- **Database:** FurnitureShop
- **Provider:** Microsoft.EntityFrameworkCore.SqlServer

---

## Tables

### AspNetUsers (Identity)
| Column | Type | Constraints |
|--------|------|-------------|
| Id | nvarchar(450) | PK |
| FullName | nvarchar(200) | nullable |
| UserName | nvarchar(256) | nullable |
| NormalizedUserName | nvarchar(256) | nullable |
| Email | nvarchar(256) | nullable |
| NormalizedEmail | nvarchar(256) | nullable |
| EmailConfirmed | bit | not null |
| PasswordHash | nvarchar(max) | nullable |
| SecurityStamp | nvarchar(max) | nullable |
| ConcurrencyStamp | nvarchar(max) | nullable |
| PhoneNumber | nvarchar(max) | nullable |
| PhoneNumberConfirmed | bit | not null |
| TwoFactorEnabled | bit | not null |
| LockoutEnd | datetimeoffset | nullable |
| LockoutEnabled | bit | not null |
| AccessFailedCount | int | not null |

### AspNetRoles
| Column | Type | Constraints |
|--------|------|-------------|
| Id | nvarchar(450) | PK |
| Name | nvarchar(256) | nullable |
| NormalizedName | nvarchar(256) | nullable |
| ConcurrencyStamp | nvarchar(max) | nullable |

### AspNetUserRoles (join table)
| Column | Type | Constraints |
|--------|------|-------------|
| UserId | nvarchar(450) | PK, FK -> AspNetUsers.Id |
| RoleId | nvarchar(450) | PK, FK -> AspNetRoles.Id |

Plus standard Identity tables: AspNetRoleClaims, AspNetUserClaims, AspNetUserLogins, AspNetUserTokens

### Categories
| Column | Type | Constraints |
|--------|------|-------------|
| Id | int | PK, IDENTITY |
| Name | nvarchar(100) | NOT NULL |
| Slug | nvarchar(100) | NOT NULL |
| Description | nvarchar(500) | nullable |
| ImageUrl | nvarchar(500) | nullable |

### Products
| Column | Type | Constraints |
|--------|------|-------------|
| Id | int | PK, IDENTITY |
| Name | nvarchar(200) | NOT NULL |
| Description | nvarchar(max) | nullable (max 2000 in entity) |
| Price | decimal(18,2) | NOT NULL |
| Stock | int | NOT NULL, default 0 |
| Weight | float | nullable |
| Dimensions | nvarchar(100) | nullable |
| Material | nvarchar(100) | nullable |
| Color | nvarchar(100) | nullable |
| IsActive | bit | NOT NULL, default 1 |
| IsFeatured | bit | NOT NULL, default 0 |
| CategoryId | int | NOT NULL, FK -> Categories.Id (ON DELETE RESTRICT) |
| CreatedAt | datetime2 | NOT NULL, default GETUTCDATE() |

**Indexes:**
- PK_Products (clustered, Id)
- IX_Products_IsFeatured (non-unique, non-clustered, IsFeatured)
- IX_Products_CategoryId (non-unique, non-clustered, CategoryId, FK)

### ProductImages
| Column | Type | Constraints |
|--------|------|-------------|
| Id | int | PK, IDENTITY |
| ProductId | int | NOT NULL, FK -> Products.Id (ON DELETE CASCADE) |
| Url | nvarchar(500) | NOT NULL |

### Orders
| Column | Type | Constraints |
|--------|------|-------------|
| Id | int | PK, IDENTITY |
| CustomerName | nvarchar(100) | NOT NULL |
| Email | nvarchar(100) | NOT NULL |
| Phone | nvarchar(20) | NOT NULL |
| DeliveryAddress | nvarchar(500) | NOT NULL |
| RequestedDeliveryDate | datetime2 | NOT NULL |
| DeliveryTimeSlotId | int | nullable, FK -> DeliveryTimeSlots.Id (ON DELETE SET NULL) |
| Status | int | NOT NULL (enum OrderStatus) |
| DeclineReason | nvarchar(500) | nullable |
| ApplicationUserId | nvarchar(450) | nullable, FK -> AspNetUsers.Id (ON DELETE SET NULL) |
| Total | decimal(18,2) | NOT NULL |
| CreatedAt | datetime2 | NOT NULL, default GETUTCDATE() |

**Indexes:**
- PK_Orders (clustered, Id)
- IX_Orders_Status (non-unique, non-clustered, Status)

### OrderItems
| Column | Type | Constraints |
|--------|------|-------------|
| Id | int | PK, IDENTITY |
| OrderId | int | NOT NULL, FK -> Orders.Id (ON DELETE CASCADE) |
| ProductId | int | NOT NULL, FK -> Products.Id (ON DELETE RESTRICT) |
| Quantity | int | NOT NULL |
| PriceAtOrder | decimal(18,2) | NOT NULL |

### DeliveryTimeSlots
| Column | Type | Constraints |
|--------|------|-------------|
| Id | int | PK, IDENTITY |
| Name | nvarchar(100) | NOT NULL |
| StartTime | time | NOT NULL |
| EndTime | time | NOT NULL |
| SortOrder | int | NOT NULL |

### BlockedDeliverySlots
| Column | Type | Constraints |
|--------|------|-------------|
| Id | int | PK, IDENTITY |
| Date | datetime2 | NOT NULL |
| DeliveryTimeSlotId | int | NOT NULL, FK -> DeliveryTimeSlots.Id (ON DELETE CASCADE) |
| Reason | nvarchar(200) | nullable |

**Indexes:**
- PK_BlockedDeliverySlots (clustered, Id)
- IX_BlockedDeliverySlots_Date_SlotId (UNIQUE, non-clustered, Date + DeliveryTimeSlotId)

### SiteSettings
| Column | Type | Constraints |
|--------|------|-------------|
| Id | int | PK, IDENTITY |
| Key | nvarchar(100) | NOT NULL |
| Value | nvarchar(2000) | nullable |

**Indexes:**
- PK_SiteSettings (clustered, Id)
- IX_SiteSettings_Key (UNIQUE, non-clustered, Key)

### FaqCategories
| Column | Type | Constraints |
|--------|------|-------------|
| Id | int | PK, IDENTITY |
| Name | nvarchar(200) | NOT NULL |

### FaqItems
| Column | Type | Constraints |
|--------|------|-------------|
| Id | int | PK, IDENTITY |
| CategoryId | int | NOT NULL, FK -> FaqCategories.Id |
| Question | nvarchar(500) | NOT NULL |
| Answer | nvarchar(2000) | NOT NULL |

---

## Seed Data Summary (from DbSeeder.cs)

### Categories (7)
Living Room (リビング), Bedroom (ベッドルーム), Dining (ダイニング), Office (オフィス), Bathroom (バスルーム), Lighting (照明), Decor (デコレーション) — each with Japanese description and image URL.

### Products (42 total, 6 per category)
Each with Japanese names, realistic descriptions, materials (wood types), colors, dimensions, weights, stock values. 6 products marked IsFeatured.

### Product Images (126 total, 3 per product)
URL pattern: `/images/products/{slug}.jpg`

### Delivery Time Slots (3)
- 午前: 9:00-12:00 (SortOrder: 1)
- 午後: 13:00-15:00 (SortOrder: 2)
- 夕方: 15:00-17:00 (SortOrder: 3)

### Orders (8)
Sample orders across all statuses with Japanese customer data.

### Site Settings (11 keys)
HeroImageUrl, BannerImageUrl, LogoImageUrl, BrandName ("Osaka Taiko"), BrandDescription (Japanese), FacebookUrl, InstagramUrl, TwitterUrl, PinterestUrl, YoutubeUrl, PhoneNumber, Email, Address, CopyrightText

### FAQ Categories (5)
ご注文について (Orders), お支払いについて (Payment), 配送について (Delivery), 返品について (Returns), アカウントについて (Accounts) — 2-4 items each
