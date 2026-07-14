# UI / UX design

## Style direction

Soft, calm, natural aesthetic appropriate for a furniture brand — warm neutral base with a muted sage green accent, generous whitespace, large product photography, and minimal chrome. Inspired by clean home-goods storefronts (soft editorial layouts, card-based product grids) rather than high-density marketplace UIs.

## Color palette

| Role | Color | Hex | Usage |
|---|---|---|---|
| Background (page) | Warm off-white / cream | `#FAFAF7` | Page background |
| Background (hero, soft) | Light sage tint | `#EEF2EA` | Hero banners, soft accent sections |
| Background (hero, deep) | Deep forest green | `#33473B` | **Not used in current build.** Considered during iteration and rejected in favor of the soft treatment below — kept here for reference only, not to be implemented. |
| Accent (button, soft) | Muted sage | `#8BA087` | Primary buttons, links, active states |
| Accent (button, deep) | Deeper sage | `#5C7A5F` | **Not used in current build.** Paired with the rejected deep-green hero — reference only. |
| Text primary | Charcoal | `#2C2C2A` | Body text, headings |
| Text secondary | Muted gray-green | `#7C8C77` | Supporting text, captions |
| Borders | Light hairline gray | `#E3E3DD` | Card borders, dividers |
| Success (status) | Sage-tinted green | Use `--text-success` / `--bg-success` tokens | Confirmed, Delivered statuses |
| Danger (status) | Standard red tokens | Use `--text-danger` / `--bg-danger` tokens | Declined status |
| Warning (status) | Standard amber tokens | Use `--text-warning` / `--bg-warning` tokens | Pending status |

Final palette settled on the **softer, lower-contrast** version after iteration — light sage tints rather than deep saturated greens, to keep the storefront feeling calm rather than bold. The deep forest green / deeper sage rows above are **not part of the final build** — they're kept in this table only as a record of what was considered and rejected.

## Typography

- Clean sans-serif for all UI text (body, nav, buttons, labels)
- Sentence case throughout — no ALL CAPS, no Title Case except proper nouns
- Optional light serif accent for large hero headlines only (e.g. homepage tagline), to add an editorial touch without affecting UI legibility elsewhere

## Layout patterns

- **Buttons**: pill-shaped or rounded-rect with soft corners, sage fill with white text, one primary action per view
- **Product cards**: image on top, name + price below, subtle border (no heavy shadows), consistent card sizing in a responsive grid
- **Collections page**: left sidebar filters (category, price range, material, color) inspired by clean filterable grid layouts, paired with a right-hand product grid
- **Product detail page**: large image with thumbnail strip, price and short bullet-point features beside it, description below the fold
- **Cart**: simple line-item list (image, name, quantity stepper, subtotal) with an order summary panel to the side showing totals
- **Checkout**: single-column form for delivery info (name, address, phone, delivery date), clear call-to-action to submit
- **Admin dashboard**: sidebar navigation + stat cards (total orders, pending orders, low stock alerts) + a data table with status pills, adapted from a dashboard reference but reskinned into the sage/neutral palette instead of purple

## Status pill colors (admin order table + customer tracking page)

| Status | Pill treatment |
|---|---|
| Pending | Amber/warning tone |
| Confirmed | Sage/success tone |
| Out for delivery | Sage/success tone (slightly lighter) |
| Delivered & paid | Sage/success tone (solid) |
| Declined | Red/danger tone |

## Page-by-page notes

- **Home**: hero banner (soft sage tint — final; the deep forest treatment was considered and rejected, see Color palette above), featured collections row, no more than 2-3 sections before the fold
- **Collections / Collection detail**: sidebar filters + grid, matching the Durotan-style reference
- **Product detail**: matches the Tu Mundo-style reference — big photo, concise info, clear add-to-cart
- **Cart / Checkout**: clear line-item table + order summary sidebar, matching cart reference layouts but recolored to sage/neutral
- **Order tracking**: simple form (order ID + email) → status display with a status pill and, if declined, the decline reason shown clearly
- **Admin dashboard**: sidebar nav, stat cards, orders table with status pills — matches the purple dashboard reference in layout, sage/neutral in color

## Empty and edge states

- **Collections page, no results after filtering**: show a centered message ("No products match these filters") with a "Clear filters" link — not a blank grid
- **Cart, empty**: replace the line-item table with a centered message ("Your cart is empty") and a "Browse collections" button, no order summary panel shown
- **Product detail / Collection detail, invalid slug**: standard 404 page, styled with the same warm/neutral palette (not the framework default), with a link back to Home
- **Order tracking, no match**: if the order ID exists but the email doesn't match (or the order ID doesn't exist at all), show the **same generic message** either way — e.g. "We couldn't find an order with that ID and email" — never reveal which part was wrong, per the anti-enumeration rule in the PRD

## Pagination and sorting (Collections / Collection detail)

- **Page size**: 12 products per page
- **Pagination style**: numbered page links at the bottom of the grid (not infinite scroll / load-more), simplest to implement and demo
- **Sort options**: Newest, Price (low to high), Price (high to low) — a simple dropdown above the grid, default sort is Newest
- Sort and filter selections should persist across pagination (i.e. encoded in the query string, not lost on page change)

## Related docs

- `PROJECT_OVERVIEW.md` — scope, stack, constraints
- `PRD.md` — business rules these screens must support
- `ARCHITECTURE.md` — technical structure
- `CURRENT_STATUS.md` — build progress log
