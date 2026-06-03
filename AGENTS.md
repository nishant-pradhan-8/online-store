## ASP.NET MVC Project

> This file is the authoritative reference for any AI agent or developer working on this project.
> Read this entire file before writing any code, creating any file, or making any changes.

---

## Project Overview

**Application Name:** ElevenStore
**Type:** Mobile Web Application — Online Clothing Shop  
**Technology Stack:** ASP.NET MVC 5, C#, SQL Server Express, Razor Views, HTML5, CSS3, JavaScript  
**Target:** Mobile browser on any device; must also work on desktop browsers (Chrome, Edge, Firefox, Opera)

---

## Assignment Requirements (Non-Negotiable)

These are hard requirements from the assignment brief. Every requirement MUST be implemented.

### Functional Pages / Routes (10–20 interlinked views required)

#### 1. Member Registration & Authentication
- [ ] `GET/POST /Account/Register` — New member registration with form validation
- [ ] `GET/POST /Account/Login` — Login using ASP.NET Forms Authentication
- [ ] `GET/POST /Account/Profile` — Member-only: view and edit profile (name, email, phone, address, password)
- [ ] `POST /Account/Logout` — Clear session and sign out

#### 2. Admin Area (Admin role only — protected by `[Authorize(Roles = "Admin")]`)
- [ ] `GET /Admin/Dashboard` — Summary stats: total users, products, pending orders
- [ ] `GET/POST /Admin/Users` — Read, Update, Delete users (RUD — no create)
- [ ] `GET/POST /Admin/Products` — Full CRUD for products
- [ ] `GET/POST /Admin/Categories` — Full CRUD for categories
- [ ] `GET /Admin/Orders` — View all orders, filter by status tab: Pending / Processing / Shipped / Delivered / Cancelled
- [ ] `POST /Admin/Orders/UpdateStatus` — Change order status

#### 3. Product Catalog (Public)
- [ ] `GET /Products` — Browse all products, filter by category, search by name
- [ ] `GET /Products/Detail/{id}` — Single product view: images, size/color selector, reviews, Add to Cart

#### 4. Shopping Cart (Member only)
- [ ] `GET /Cart` — View current cart items, quantities, total
- [ ] `POST /Cart/Add` — Add item to cart
- [ ] `POST /Cart/Update` — Update quantity
- [ ] `POST /Cart/Remove` — Remove item
- [ ] `GET /Orders/History` — Past orders and their statuses

#### 5. Checkout & Payment (Member only)
- [ ] `GET/POST /Orders/Checkout` — Shipping address form, payment method, order summary
- [ ] `GET /Orders/Confirmation/{id}` — Confirmation page after order; triggers email notification

#### 6. Order Delivery Tracking (Member only)
- [ ] `GET /Orders/Status/{id}` — Track order: Pending → Processing → Shipped → Delivered

#### 7. Customer Feedback (Member only)
- [ ] `GET/POST /Feedback/Submit/{orderId}/{productId}` — Star rating (1–5) + comment
- [ ] Reviews displayed inline on `Products/Detail/{id}` view

#### 8. Static Pages
- [ ] `GET /Home/Index` — Homepage with featured products and banners
- [ ] `ReadMe.html` — Static HTML file (NOT a controller action) at project root listing admin credentials and setup instructions

---

## Technical Requirements (All Mandatory)

### ASP.NET MVC 5 & C#
- Use **ASP.NET MVC 5** (not Web Forms, not Blazor, not Core/6/7/8)
- Use **ASP.NET Forms Authentication** configured in `web.config`
- Use `[Authorize]` attribute on member-only controllers/actions
- Use `[Authorize(Roles = "Admin")]` on all Admin controller actions
- Use **Razor View Engine** (`.cshtml` files) for all views
- Use **Partial Views** (`_ProductCard.cshtml`, `_StarRating.cshtml`, `_NavigationMenu.cshtml`) as the MVC equivalent of User Controls
- Use **Layout Pages** (`_Layout.cshtml`, `_AdminLayout.cshtml`) as the MVC equivalent of Master Pages
- Use **View Models** — never pass raw model/entity objects directly to views
- Use **Data Annotations** on ViewModels for server-side validation (`[Required]`, `[EmailAddress]`, `[StringLength]`, `[Range]`, `[Compare]`)
- Use **HTML Helpers** or **Tag Helpers** in Razor views for form fields
- Send **email notification** on order confirmation using `System.Net.Mail.SmtpClient`


### Frontend
- Use standard **HTML5** elements — no proprietary plugins or ActiveX
- Use **CSS ** — mobile-first responsive design
- Use standard **JavaScript / ECMAScript** for client-side interactions
- Must be viewable on **Chrome, Edge, Firefox, Opera** on any OS
- Must be viewable on **any mobile device browser** without a native app
- Apply good use of **multimedia elements**: product images, banners, icons
- Provide appropriate and consistent **navigation** on every page via `_Layout.cshtml`

---

## Database Schema

### Tables

```sql
Users       (UserID PK, Username, Email, PasswordHash, FullName, Phone, Address, Role, CreatedAt, IsActive)
Categories  (CategoryID PK, CategoryName, Description, ImageURL, IsActive)
Products    (ProductID PK, CategoryID FK, ProductName, Description, Price, ImageURL, IsActive, CreatedAt)
ProductVariants (VariantID PK, ProductID FK, Size, Color, StockQuantity, SKU)
Cart        (CartID PK, UserID FK, VariantID FK, Quantity, AddedAt)
Orders      (OrderID PK, UserID FK, TotalAmount, Status, ShippingAddress, PaymentMethod, OrderDate, UpdatedAt)
OrderItems  (OrderItemID PK, OrderID FK, VariantID FK, Quantity, UnitPrice)
Feedback    (FeedbackID PK, UserID FK, ProductID FK, OrderID FK, Rating, Comment, CreatedAt)
```

### Order Status Values (use these exact strings)
`Pending` → `Processing` → `Shipped` → `Delivered` → `Cancelled`

### User Role Values
`Admin` | `Member`

---

## MVC Architecture Rules

### Controller Rules
- Every controller action that receives form data must be a `[HttpPost]` method
- Every `[HttpPost]` action must check `ModelState.IsValid` before processing
- Never put database code directly in a controller
- Use `TempData["SuccessMessage"]` and `TempData["ErrorMessage"]` for flash messages
- Always `return RedirectToAction(...)` after a successful POST (PRG pattern — Post/Redirect/Get)
- Use `return View(viewModel)` to re-display form with errors when `ModelState.IsValid` is false

### ViewModel Rules
- Every view must have a corresponding strongly-typed ViewModel
- Never use `ViewBag` or `ViewData` as the primary data carrier — use ViewModels
- `ViewBag` is only acceptable for small supplementary data (e.g. dropdown lists)
- ViewModels live in `Models/ViewModels/` — entities live in `Models/Entities/`
- ViewModels use Data Annotations for validation

---

## CSS Standards

- Mobile-first: base styles target mobile, use `@media (min-width: 768px)` for desktop
- Use CSS variables for brand colors:
```css
:root {
  --primary:       #1a1a2e;
  --accent:        #e94560;
  --light:         #f5f5f5;
  --text:          #333333;
  --border-radius: 8px;
}
```
- No inline styles except for truly dynamic values set by JavaScript
- All images must have `alt` attributes
- All interactive elements must have `:hover` and `:focus` states

---

## Session Management

After login, store these in Session (via `SessionHelper.cs`):
```csharp
Session["UserID"]       = user.UserID;       // int
Session["Username"]     = user.Username;     // string
Session["UserRole"]     = user.Role;         // "Admin" or "Member"
Session["FullName"]     = user.FullName;     // string
```

On logout:
```csharp
Session.Clear();
Session.Abandon();
FormsAuthentication.SignOut();
return RedirectToAction("Login", "Account");
```
