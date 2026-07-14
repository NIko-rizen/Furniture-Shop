# Views and UI Elements

All Razor views use the `LayoutSettingsViewModel` from `ViewData["LayoutSettings"]` (populated by `PopulateLayoutSettingsFilter`). The CSS uses CSS custom properties with a warm, natural palette.

---

## Shared Layouts

### _Layout.cshtml (Storefront)
- **File:** Views/Shared/_Layout.cshtml
- **CSS classes applied:** `storefront-layout`
- **Header:**
  - Brand name link (home), nav links: Home, Collections, Order Tracking
  - Conditional links: Cart (hidden for admin), Login/Register (guest), My Account (user), Admin (admin)
  - Logout button (authenticated)
- **Footer:**
  - Brand info + description
  - Social media links (conditional on settings)
  - 3-column nav: Shop (Collections, FAQ), Support (Contact, Order Tracking), Company (About, Privacy)
  - Copyright text
- **Sections:** RenderBody(), Scripts section

### _AdminLayout.cshtml
- **File:** Views/Shared/_AdminLayout.cshtml
- **CSS classes applied:** `admin-layout`
- **Left sidebar:**
  - Navigation links: Dashboard, Orders, Products, Collections, Schedule, Settings, FAQ
  - "Back to store" link
  - Logout button
- **Main content area** (right of sidebar)

### _LoginPartial.cshtml
- **File:** Views/Shared/_LoginPartial.cshtml
- **Used by:** _Layout.cshtml
- Renders login/register for guests, account/admin/logout for authenticated users

---

## Customer-Facing Pages

### Home/Index.cshtml
- **Model:** HomeViewModel
- **Sections:**
  1. **Hero** — Full-width background image (from settings) with headline "Timeless Japanese Craftsmanship", subtitle "Discover our curated collection of authentic furniture", CTA button "Explore Collections"
  2. **Featured Collections** — Up to 7 category cards in a grid (image, name, description, "View Collection" link)
  3. **Featured Products** — Up to 6 product cards (image, name, price, "View Details" link), section title "Featured Products"
  4. **Promotional Banner** — Full-width banner image (from settings) with overlay CTA
  5. **Testimonials** — 3 hardcoded testimonials with author names
  6. **Newsletter** — Email signup form (visual only, no backend)

### Collections/Index.cshtml
- **Model:** CollectionsIndexViewModel
- **Layout:** 2-column (left sidebar + right grid)
- **Left sidebar (filters):**
  - "Category" radio group (All + each category)
  - "Price Range" min/max inputs
  - "Material" radio group (All + distinct materials)
  - "Color" radio group (All + distinct colors)
- **Right main area:**
  - Results count + Sort dropdown (Newest, Price: Low to High)
  - Product grid (12 per page, 3-column desktop, 2-column tablet)
  - Product card: image, name, price, material color badge
  - Pagination at bottom (prev/next + page numbers, max 5 visible)
  - Empty state: "No products match your criteria" with "Clear Filters" button

### Product/Detail.cshtml
- **Model:** ProductDetailViewModel
- **Layout:** 2-column
- **Left column:**
  - Main product image (large, primary)
  - Thumbnail strip (small images, clickable to switch main)
- **Right column:**
  - Breadcrumb: Home > [Category] > [Product Name]
  - Product name (h1)
  - Price (formatted with yen symbol)
  - Features list: Material, Color, Dimensions, Weight
  - Add-to-cart form:
    - Quantity stepper (1-99, +/- buttons + number input)
    - "Add to Cart" button (POST to /Cart/Add)
    - Stock indicator ("In Stock" / "Low Stock" / "Out of Stock")
  - Description section below (full-width, below the 2-column layout)

### Cart/Index.cshtml
- **Model:** CartViewModel
- **Layout:** 2-column
- **Left column (cart items):**
  - For each item: image thumbnail, product name, quantity stepper (+/- with number), unit price, line total, remove button
  - Update/Remove via POST forms
  - Empty state: "Your cart is empty" with "Continue Shopping" button
- **Right column (order summary):**
  - Subtotal
  - Note: "Shipping calculated at checkout"
  - "Proceed to Checkout" button (link to /Checkout)
  - "Continue Shopping" link

### Checkout/Index.cshtml
- **Model:** CheckoutViewModel
- **Layout:** Single-column form
- **Form sections:**
  1. **Customer Information:** Name (text), Email (email), Phone (tel)
  2. **Delivery Details:** Address (textarea), Delivery Date (date picker, min = tomorrow), Delivery Time Slot (select, populated via AJAX when date changes)
  3. **Order Summary:** Items list (name × qty, line total), subtotal, total
  4. **Submit:** "Place Order" button, POST to /Checkout
- **Validation:** Client-side via jQuery Validation, server-side via DataAnnotations
- **JS behavior:** On delivery date change, AJAX GET to /Checkout/GetAvailableSlots?date= to populate time slot dropdown

### Order/Confirmation.cshtml
- **Model:** OrderConfirmationViewModel
- **Content:**
  - Hero: "Thank you for your order!" with order number
  - Customer info display (name, email, phone)
  - Delivery info display (address, date, time slot)
  - Items table (product name, quantity, price, total)
  - Total amount
  - "Track Your Order" button (link to /Order/Tracking)

### Order/Tracking.cshtml
- **Model:** OrderTrackingViewModel
- **GET (form):**
  - Order ID (text input)
  - Email (email input)
  - "Track Order" button (POST)
- **POST (result, if found):**
  - Status pill (colored by status)
  - Order detail: customer info, delivery info, items table, total
  - Link to re-track (to clear and search again)
- **POST (not found):**
  - Generic message: "Order not found. Please check your Order ID and Email."
  - No info leakage (same message for wrong ID or wrong email)

### Account/Index.cshtml
- **Model:** AccountIndexViewModel
- **Header:** "Welcome, [FullName]!"
- **Summary cards (3 across):**
  - "Total Orders" (count)
  - "Pending Orders" (count)
  - "Total Spent" (formatted total)
- **Order History:**
  - Table: Order ID, Date, Status (colored pill), Items, Total
  - "View Details" link goes to /Order/Tracking
- **Empty state:** "You haven't placed any orders yet."

### Home/Faq.cshtml
- **Model:** FaqIndexViewModel
- **Layout:** Accordion-style
- For each category: category name as accordion section header
- For each item in category: question (clickable header), answer (expandable content)
- Only one item open at a time (Bootstrap accordion behavior)

### Home/About.cshtml, Home/Contact.cshtml, Home/Privacy.cshtml
- Static content pages with hardcoded text
- Minimal layout, markdown-style content

---

## Admin Pages

### Dashboard/Index.cshtml
- **Model:** AdminDashboardViewModel
- **Stats cards (4 across):**
  - "Monthly Revenue" (yen formatted)
  - "Total Orders" (count)
  - "Pending Orders" (count)
  - "Low Stock Items" (count)
- **Revenue chart:** 30-day bar chart (implemented as CSS bar chart, not JS chart library)
- **Recent Orders:** Table (last 5): ID, Customer, Status, Total, Date + link to detail
- **Low Stock Products:** Table: Name, Current Stock

### Orders/Index.cshtml
- **Model:** AdminOrderListViewModel
- **Filter buttons:** All / Pending / Confirmed / OutForDelivery / Delivered / Declined
- **Table:** Customer Name, Email, Status (pill), Total, Date, Actions (Detail link)

### Orders/Detail.cshtml
- **Model:** AdminOrderDetailViewModel
- **Customer info grid:** Name, Email, Phone
- **Delivery info:** Address, Date, Time Slot
- **Items table:** Product, Quantity, Unit Price, Total
- **Total**
- **Action buttons** (conditional on current status):
  - Pending: "Approve" (POST) + "Decline" (POST with reason modal)
  - Confirmed: "Mark as Out for Delivery" (POST)
  - OutForDelivery: "Mark as Delivered" (POST)
  - Delivered/Declined: no actions

### Products/Index.cshtml
- **Model:** List<ProductViewModel>
- **Table columns:** Image (thumbnail), Name, Price, Stock, Category, Active (toggle pill), Featured (star icon)
- "Add Product" button
- Row actions: "Edit" link

### Products/Add.cshtml
- **Model:** ProductAddViewModel
- **Form fields:**
  - Name (text, required)
  - Description (textarea)
  - Price (number, required)
  - Stock (number, required)
  - Weight (number, optional)
  - Dimensions (text, optional)
  - Material (text, optional)
  - Color (text, optional)
  - Category (dropdown, required)
  - Is Active (checkbox)
  - Is Featured (checkbox)
  - Image Upload (file input, multiple)

### Products/Edit.cshtml
- **Model:** ProductEditViewModel
- Same form as Add plus:
  - Existing images displayed with delete button (AJAX POST to DeleteImage)

### Collections/Index.cshtml
- **Model:** List<CategoryViewModel>
- **Table:** Name, Slug, Product Count, Image (thumbnail), Actions (Edit link)
- "Add Collection" button

### Collections/Add.cshtml & Collections/Edit.cshtml
- **Model:** CollectionAddViewModel
- **Form fields:**
  - Name (text, required)
  - Slug (text, required, unique validation)
  - Description (textarea)
  - Image Upload (file input)

### Schedule/Index.cshtml
- **Model:** ScheduleIndexViewModel
- **Time slots list:** Name, Time Range, Sort Order, Actions (Edit/Delete)
- "Add Time Slot" form (inline or modal)
- Link to "Calendar View"

### Schedule/Calendar.cshtml
- **Model:** ScheduleCalendarViewModel
- **Navigation:** Previous month / Next month arrows, current month/year display
- **Calendar grid:** 7-column (Mon-Sun or Sun-Sat), each day cell shows:
  - Day number
  - Background color by DayStatus: green (FullyAvailable), yellow (PartiallyAvailable), red (FullyBlocked), gray (PastDate)
  - Click to open date detail panel
- **Date detail panel** (right side or below): Shows per-slot toggle switches, "Block Day" / "Open Day" buttons
- **Bulk edit modal:** Date range picker, slot selection checkboxes, "Block" / "Open" action buttons

### Schedule/_DateDetail.cshtml (Partial)
- **Model:** ScheduleDateDetailViewModel
- Shows: date, per-slot toggle buttons with block/unblock status, Block Day / Open Day buttons

### Settings/Index.cshtml
- **Model:** SettingsViewModel
- **Form sections:**
  1. **Branding:** Brand Name (text), Brand Description (textarea), Logo Upload
  2. **Images:** Hero Image Upload, Banner Image Upload (with preview of current images)
  3. **Social Media:** Facebook, Instagram, Twitter, Pinterest, Youtube URLs
  4. **Contact:** Phone, Email, Address
  5. **Footer:** Copyright Text
- Submit button at bottom

### Faq/Index.cshtml
- **Model:** List of FaqCategory with items
- **For each category:**
  - Category name header
  - "Edit Category" / "Delete Category" buttons
  - Items list (question + answer)
  - "Add Item" button
- **Per item:** "Edit" / "Delete" buttons
- **Add Category** button at top

### Faq/AddCategory.cshtml & Faq/EditCategory.cshtml
- **Model:** FaqCategoryAddViewModel
- **Form:** Name (text, required)

### Faq/AddItem.cshtml & Faq/EditItem.cshtml
- **Model:** FaqItemAddViewModel
- **Form:** Question (text, required), Answer (textarea, required)
- **AddItem only:** CategoryId (hidden, from query string)

---

## UI Design Tokens (CSS Custom Properties)
```css
--page-bg: #FAFAF7
--sage-light: #EEF2EA
--sage: #8BA087
--sage-dark: #6B7D66
--text-primary: #2C2C2A
--text-secondary: #7C8C77
--border: #E3E3DD
--status-pending: amber/warning
--status-confirmed: sage/success
--status-outfordelivery: blue/info
--status-delivered: green/success
--status-declined: red/danger
--font-body: 'Segoe UI', sans-serif
--font-heading: Georgia, serif
--border-radius: 999px (buttons/pills)
```
