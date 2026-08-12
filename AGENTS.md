## ASP.NET MVC Project

> This file is the authoritative reference for any AI agent or developer working on this project.
> Read this entire file before writing any code, creating any file, or making any changes.

---

## Project Overview

**Application Name:** ElevenStore (UI brand: Urban Attire)
**Type:** Mobile Web Application — Online Clothing Shop
**Technology Stack:** ASP.NET Core MVC 10, C#, SQL Server, Entity Framework Core, Razor Views, HTML5, CSS3, JavaScript
**Target:** Mobile browser on any device; must also work on desktop browsers (Chrome, Edge, Firefox, Opera)
**Runtime:** .NET 10 (`net10.0`), minimal hosting model via `Program.cs`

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
- [ ] `GET /Admin/Orders` — View all orders, filter by status tab: Pending / Processing / Shipped / Delivered / Cancelled (must be a visible, distinct tab — not just a status value)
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
- [ ] `GET /Orders/Status/{id}` — Track order status for members:
  - Pending → Processing → Shipped → Delivered
  - "Shipped" must be displayed as "Sent out for delivery" on all 
    member-facing pages (tracking page, order history, confirmation)
  - Internal status value in database remains `Shipped`

#### 7. Customer Feedback
- [ ] `GET/POST /Feedback/Submit/{orderId}/{productId}` — Member only:
  star rating (1–5) + comment for purchased products
- [ ] `GET/POST /Feedback/General` — Public (no login required):
  general visitor feedback and suggestions form (name, email, 
  message fields); fulfills assignment requirement for a public 
  visitor feedback form
- [ ] Reviews displayed inline on `Products/Detail/{id}` view

#### 8. Static Pages
- [ ] `GET /Home/Index` — Homepage with featured products and banners
- [ ] `ReadMe.html` — Static HTML file (NOT a controller action) at project root listing admin credentials and setup instructions

---

## Technical Requirements (All Mandatory)

### ASP.NET MVC 10 & C#
- Use **ASP.NET Core MVC 10** on **.NET 10**
- Use **SQL Server** as the database, accessed via **Entity Framework Core**
- Configure the app in `Program.cs` (not `web.config`)
- Fulfill the assignment's Forms Authentication requirement using 
  ASP.NET Core Session. Configure session in Program.cs via 
  `AddSession()` and `UseSession()`. Store user identity in session 
  after login via SessionHelper.
- Guard member-only actions using the custom [SessionAuthorize] 
  action filter or explicit session null checks:
  if (HttpContext.Session.GetInt32("UserID") == null)
      return RedirectToAction("Login", "Account");
- Guard all Admin controller actions with a session role check:
  if (SessionHelper.GetRole(HttpContext) != "Admin")
      return RedirectToAction("Login", "Account");
  Or apply the custom [SessionAuthorize(Role = "Admin")] action 
  filter globally to the Admin controller.
- Use **Razor View Engine** (`.cshtml` files) for all views
- Use **Layout Pages** (`_Layout.cshtml`, `_AdminLayout.cshtml`)
- Use **View Models** — never pass raw model/entity objects directly to views
- Use **Data Annotations** on ViewModels for server-side validation (`[Required]`, `[EmailAddress]`, `[StringLength]`, `[Range]`, `[Compare]`)
- Use **HTML Helpers** or **Tag Helpers** in Razor views for form fields
- Send **email notification** on order confirmation using `System.Net.Mail.SmtpClient`

### Database & Configuration
- Connection string key: `DefaultConnection` in `appsettings.json`
- Store secrets (passwords, SMTP credentials) in **User Secrets** (development) or **environment variables** (production) — never commit real credentials
- Apply schema changes via EF Core migrations (`dotnet ef migrations add`, `dotnet ef database update`)
- `OnlineStoreDbContext` lives in `Data/`; seed admin user via `DbInitializer`

### Frontend
- Use standard **HTML5** elements — no proprietary plugins or ActiveX
- Use **CSS** — mobile-first responsive design
- Use standard **JavaScript / ECMAScript** for client-side interactions
- Must be viewable on **Chrome, Edge, Firefox, Opera** on any OS
- Must be viewable on **any mobile device browser** without a native app
- Apply good use of **multimedia elements**: product images, banners, icons
- Provide appropriate and consistent **navigation** on every page via `_Layout.cshtml`

---

## Database Schema

### Tables

```sql
Users           (UserID PK, Username, Email, PasswordHash, FullName, Phone, Address, Role, CreatedAt, IsActive)
Categories      (CategoryID PK, CategoryName, Description, ImageURL, ParentCategoryID FK NULL → Categories.CategoryID, IsActive)
Products        (ProductID PK, CategoryID FK, ProductName, Description, Price, ImageURL, IsActive, CreatedAt)
ProductVariants (VariantID PK, ProductID FK, Size, Color, StockQuantity, SKU)
Cart            (CartID PK, UserID FK, VariantID FK, Quantity, AddedAt)
Orders          (OrderID PK, UserID FK, TotalAmount, Status, ShippingAddress, OrderDate, UpdatedAt)
OrderItems      (OrderItemID PK, OrderID FK, VariantID FK, Quantity, UnitPrice)
Payments        (PaymentID PK, OrderID FK, PaymentMethod(type = enum)(options: Cash on delivery, Esewa, Khalti, Connect IPS), PaymentStatus,  Amount, TransactionRef NULL, PaidAt NULL, CreatedAt)
Feedback        (FeedbackID PK, UserID FK, ProductID FK, OrderID FK, Rating, Comment, CreatedAt)
GeneralFeedback (FeedbackID PK, Name, Email, Message, CreatedAt)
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
- `ViewBag` is only acceptable for small supplementary data (e.g. dropdown lists, `returnUrl`)
- ViewModels live in `ViewModels/` — entities live in `Models/`
- ViewModels use Data Annotations for validation

---

## CSS Standards

- Mobile-first: base styles target mobile, use `@media (min-width: 768px)` for desktop
- Use CSS variables for brand colors:
```css
:root {
  --primary: #000000;
  --accent: #4a6cf7;
  --light: #f2f2f2;
  --text: #000000;
  --border-radius: 4px;
}
```
- No inline styles except for truly dynamic values set by JavaScript
- All images must have `alt` attributes
- All interactive elements must have `:hover` and `:focus` states

---

## Authentication Management

In this project, user identity is stored in **ASP.NET Core Session** — not in authentication cookies or claims.

After login, store user data in `AccountController.SignInUserAsync`:

```csharp
HttpContext.Session.SetInt32("UserID", user.UserID);
HttpContext.Session.SetString("Username", user.Username);
HttpContext.Session.SetString("Role", user.Role);
HttpContext.Session.SetString("FullName", user.FullName);
```

Read the current user anywhere via `SessionHelper` (in `Helpers/SessionHelper.cs`):

```csharp
SessionHelper.GetUserId(HttpContext)      // int?
SessionHelper.GetUsername(HttpContext)    // string?
SessionHelper.GetFullName(HttpContext)    // string?
SessionHelper.GetRole(HttpContext)        // string?
SessionHelper.IsAdmin(HttpContext)        // bool
```

Or directly:

```csharp
HttpContext.Session.GetInt32("UserID")
HttpContext.Session.GetString("Role")
```

On logout (fulfills assignment "sign out" requirement):

```csharp
HttpContext.Session.Clear();
return RedirectToAction("Login", "Account");
```

To guard routes, use a session check instead of `[Authorize]`:

```csharp
if (HttpContext.Session.GetInt32("UserID") == null)
    return RedirectToAction("Login", "Account");
```

Or apply a custom `[SessionAuthorize]` action filter that does the same check globally.

## Project Structure Standards

The project must follow this structure:

```
Controllers/
Services/
Repositories/
Data/
Helpers/
Models/
ViewModels/
Views/
wwwroot/
Migrations/
```

### Layer Responsibilities

#### Controllers

Controllers handle HTTP requests and responses only.

Controllers must:

* Validate ModelState
* Call Services
* Return Views or Redirects
* Set TempData messages

Controllers must NOT:

* Contain business logic
* Access Entity Framework DbContext directly
* Execute SQL queries

#### Services

Services contain business logic and application workflows.

Each service is a pair of files: `IServiceName.cs` + `ServiceName.cs`.

Keep services simple — avoid extra abstraction layers. Co-locate small result types (e.g. `AuthResult`) in the same file as the interface **only when** a method must return multiple related values (success, message, data). Do not create separate result/response files unless the type is shared across multiple services.

Examples:

* AuthService
* ProductService
* OrderService
* CartService
* FeedbackService

Services may:

* Validate business rules
* Coordinate multiple repositories
* Handle checkout logic
* Handle order status transitions

Services must NOT:

* Render views
* Contain UI-specific logic

#### Repositories

Repositories contain data-access logic only.

Each repository is a pair of files: `IRepositoryName.cs` + `RepositoryName.cs`.

Examples:

* UserRepository
* ProductRepository
* OrderRepository

Repositories may:

* Query Entity Framework
* Perform CRUD operations
* Return entities

Repositories must NOT:

* Contain business rules
* Perform authorization checks
* Manage UI concerns

#### Data

Contains:

* `OnlineStoreDbContext`
* Entity Framework configurations
* Database initialization and seed logic (`DbInitializer`)

### Entity and ViewModel Separation

Entities live in `Models/`:

```
User
Product
Category
Order
OrderItem
Feedback
ProductVariant
Cart
```

ViewModels live in `ViewModels/`:

```
LoginViewModel
RegisterViewModel
ProfileViewModel
CheckoutViewModel
ProductDetailViewModel
OrderHistoryViewModel
FeedbackViewModel
```

Rules:

* Never pass Entity objects directly to Views.
* Always map Entities to ViewModels.
* Every View must be strongly typed to a ViewModel.

### Image Storage
- All uploaded/static images live under `wwwroot/images/{category}/`
  (products, categories, banners, avatars)
- ImageURL column stores the relative path only, e.g. 
  `/images/products/{filename}`
- Use a placeholder image (`/images/placeholder.jpg`) as fallback 
  when ImageURL is null or the file is missing
- Admin Products CRUD supports image upload via IFormFile, saved 
  with a GUID-based filename to avoid collisions

### Dependency Flow

Dependencies must flow in this direction only:

```
Controller
    ↓
Service
    ↓
Repository
    ↓
DbContext
```

Repositories must not call Services.

Controllers must not call Repositories directly unless explicitly approved.

Register all services and repositories in `Program.cs` with `AddScoped`.

### Naming Conventions

Interfaces:

```
IUserRepository
IAuthService
IOrderRepository
IOrderService
```

Implementations:

```
UserRepository
AuthService
OrderRepository
OrderService
```

### Future Refactoring Rule

Do not introduce new BLL or DAL folders.

Use:

* Services = business logic
* Repositories = data access

for all new development.

### JavaScript Standards

All newly written JavaScript should follow modern ECMAScript practices (ES modules, `const`/`let`, arrow functions) unless compatibility requirements explicitly prevent it.

### ReadMe.html (Mandatory)
- A static HTML file placed at the project root (not served 
  by a controller)
- Must contain:
  - Admin credentials (username + password) for graders
  - Member test account credentials
  - Step-by-step setup instructions:
    1. Prerequisites (Visual Studio / VS Code, .NET SDK, 
       Docker + SQL Server)
    2. How to restore NuGet packages
    3. How to set the connection string in appsettings.json
    4. How to run EF Core migrations (dotnet ef database update)
    5. How to run the application