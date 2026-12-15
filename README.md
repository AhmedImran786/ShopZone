# ShopZone — Multi-Vendor E-Commerce Marketplace

**ShopZone** is a full-featured, production-grade multi-vendor e-commerce marketplace built with **ASP.NET MVC 5 (.NET Framework)**, **Entity Framework 6 (Code-First)**, and **SQL Server**. Inspired by the deep product catalog architecture of iShopping.pk and the clean yellow-and-white user experience of Noon.com, ShopZone supports end-to-end B2C and multi-seller operations localized for Pakistan (**PKR** currency, local shipping hubs, COD, JazzCash, EasyPaisa, and Card payments).

---

## Key Features

### Storefront & Catalog Discovery
* **Dynamic Mega Menu & Search:** Multi-level category navigation, instant search, and SEO-friendly slugs.
* **Faceted Filtering & Sorting:** Filter products by category, brand, price range (PKR), seller fulfillment type (`Express`), and availability.
* **Multi-Seller Buy Box & PDP:** Compare offers from multiple verified sellers on a single Product Detail Page (PDP), complete with product variants, specifications, customer reviews, Q&A, and wishlist toggles.

### Cart, Multi-Seller Checkout & Order Lifecycle
* **Persistent Guest-to-User Cart:** Cookie-backed (`SZ_GuestToken`) guest shopping cart that automatically merges with a customer's account upon login.
* **Promo Coupons & Discounts:** Real-time validation for percentage and fixed-amount PKR promo codes (e.g., `WELCOME500`, `ZONE10`) with minimum order thresholds and usage limits.
* **Automated Multi-Seller Order Splitting:** Single customer checkouts automatically split into per-seller `Shipment` packages, calculate platform commissions vs. seller net earnings, reserve warehouse inventory, and credit financial ledgers.
* **Payment & Fulfillment Tracking:** Supports Cash on Delivery (COD), Credit/Debit Card, JazzCash, and EasyPaisa, along with order tracking, cancellations, and customer return requests.

### Seller Center Portal (`/Seller`)
* **Store Onboarding:** Self-service seller registration with business details, NTN, bank payout information, and automatic main warehouse provisioning.
* **Catalog Offers & Inventory Management:** List offers against master catalog products, set regular/sale prices in PKR, configure Express/Free Shipping flags, and adjust stock with full `InventoryTransaction` audit trails.
* **Shipment Fulfillment:** Pack, assign couriers/tracking numbers, and dispatch orders—automatically deducting reserved inventory and updating master order statuses.
* **Finance & Payouts:** Track net earnings, review customer return requests, and submit bank withdrawal requests.

### SuperAdmin & Admin Control Center (`/Admin`)
* **Executive Marketplace KPIs:** Monitor total Gross Merchandise Value (GMV), platform commission revenue, active sellers, and pending approvals.
* **Seller Governance:** Approve, reject, or suspend seller applications, toggle featured stores, and configure seller-specific commission overrides.
* **Master Order & Payout Operations:** Search/manage all marketplace orders, configure global or category-level `CommissionRule` rates, process seller bank payouts, and create/toggle promo coupons.

---

## Tech Stack

* **Backend:** C#, ASP.NET MVC 5, ASP.NET Identity 2.0 (Role-Based Access Control: `SuperAdmin`, `Admin`, `Seller`, `Customer`, `SupportAgent`)
* **ORM & Database:** Entity Framework 6 (Code-First Migrations), Microsoft SQL Server / LocalDB
* **Frontend:** Razor Views (`.cshtml`), Bootstrap 5, Bootstrap Icons, Vanilla JavaScript

---

## Getting Started

### Prerequisites
* **Visual Studio 2019 / 2022** with the **ASP.NET and web development** workload
* **.NET Framework 4.7.2** (or 4.8)
* **SQL Server** or **SQL Server Express LocalDB**

### Installation & Setup
1. **Clone the repository:**
   ```bash
   git clone [https://github.com/AhmedImran786/ShopZone.git](https://github.com/AhmedImran786/ShopZone.git)
   cd ShopZone
