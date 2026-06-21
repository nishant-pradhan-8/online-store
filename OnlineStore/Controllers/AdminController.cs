using Microsoft.AspNetCore.Mvc;
using OnlineStore.Filters;
using OnlineStore.ViewModels;

namespace OnlineStore.Controllers;

[SessionAuthorize(Roles = "Admin")]
public class AdminController : Controller
{
    private static readonly string[] OrderStatuses = ["Pending", "Processing", "Shipped", "Delivered", "Cancelled"];

    [HttpGet]
    public IActionResult Dashboard()
    {
        var orders = GetDemoOrders();
        return View(new AdminDashboardViewModel
        {
            TotalUsers = 24,
            TotalProducts = 8,
            PendingOrders = orders.Count(o => o.Status == "Pending"),
            TotalOrders = orders.Count,
            RecentOrders = orders
                .OrderByDescending(o => o.OrderId)
                .Take(5)
                .Select(o => new AdminRecentOrderViewModel
                {
                    OrderId = o.OrderId,
                    OrderNumber = o.OrderNumber,
                    CustomerName = o.CustomerName,
                    TotalDisplay = o.TotalDisplay,
                    Status = o.Status,
                    OrderDateDisplay = o.OrderDateDisplay
                })
                .ToList()
        });
    }

    [HttpGet]
    public IActionResult Users()
    {
        return View(new AdminUserListViewModel { Users = GetDemoUsers() });
    }

    [HttpGet]
    public IActionResult UserEdit(int id)
    {
        var user = GetDemoUsers().FirstOrDefault(u => u.UserId == id);
        if (user is null)
        {
            TempData["ErrorMessage"] = "User not found.";
            return RedirectToAction(nameof(Users));
        }

        return View(new AdminUserEditViewModel
        {
            UserId = user.UserId,
            FullName = user.FullName,
            Email = user.Email,
            Phone = id == 1 ? "+57 444 11 00 35" : "+1 555 010 2048",
            Address = id == 1 ? "Admin Office, XIV QR HQ" : "742 Evergreen Terrace, Springfield",
            Role = user.Role,
            IsActive = user.IsActive
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult UserEdit(AdminUserEditViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        TempData["SuccessMessage"] = $"User \"{model.FullName}\" updated successfully.";
        return RedirectToAction(nameof(Users));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult UserDelete(int id)
    {
        TempData["SuccessMessage"] = "User deleted successfully.";
        return RedirectToAction(nameof(Users));
    }

    [HttpGet]
    public IActionResult Products()
    {
        return View(new AdminProductListViewModel { Products = GetDemoProducts() });
    }

    [HttpGet]
    public IActionResult ProductCreate()
    {
        return View("ProductForm", new AdminProductFormViewModel { Categories = GetCategoryOptions() });
    }

    [HttpGet]
    public IActionResult ProductEdit(int id)
    {
        var product = GetDemoProducts().FirstOrDefault(p => p.ProductId == id);
        if (product is null)
        {
            TempData["ErrorMessage"] = "Product not found.";
            return RedirectToAction(nameof(Products));
        }

        return View("ProductForm", new AdminProductFormViewModel
        {
            ProductId = product.ProductId,
            ProductName = product.ProductName,
            CategoryId = product.ProductId <= 3 ? 4 : product.ProductId <= 6 ? 5 : 7,
            Description = "Premium quality clothing crafted for everyday comfort and style.",
            Price = decimal.Parse(product.PriceDisplay.Replace("$ ", "")),
            ImageUrl = product.ImageUrl,
            IsActive = product.IsActive,
            Categories = GetCategoryOptions()
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ProductCreate(AdminProductFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.Categories = GetCategoryOptions();
            return View("ProductForm", model);
        }

        TempData["SuccessMessage"] = $"Product \"{model.ProductName}\" created successfully.";
        return RedirectToAction(nameof(Products));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ProductEdit(AdminProductFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.Categories = GetCategoryOptions();
            return View("ProductForm", model);
        }

        TempData["SuccessMessage"] = $"Product \"{model.ProductName}\" updated successfully.";
        return RedirectToAction(nameof(Products));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ProductDelete(int id)
    {
        TempData["SuccessMessage"] = "Product deleted successfully.";
        return RedirectToAction(nameof(Products));
    }

    [HttpGet]
    public IActionResult Categories()
    {
        return View(new AdminCategoryListViewModel { Categories = GetDemoCategories() });
    }

    [HttpGet]
    public IActionResult CategoryCreate()
    {
        return View("CategoryForm", new AdminCategoryFormViewModel { ParentCategories = GetParentCategoryOptions() });
    }

    [HttpGet]
    public IActionResult CategoryEdit(int id)
    {
        var category = GetDemoCategories().FirstOrDefault(c => c.CategoryId == id);
        if (category is null)
        {
            TempData["ErrorMessage"] = "Category not found.";
            return RedirectToAction(nameof(Categories));
        }

        return View("CategoryForm", new AdminCategoryFormViewModel
        {
            CategoryId = category.CategoryId,
            CategoryName = category.CategoryName,
            Description = category.ParentCategoryName is null
                ? $"Shop our {category.CategoryName.ToLower()} collection."
                : $"Browse {category.CategoryName.ToLower()} styles.",
            ImageUrl = "https://images.unsplash.com/photo-1445205170230-053b83016050?w=400&h=300&fit=crop",
            ParentCategoryId = category.ParentCategoryName switch
            {
                "Men" => 1,
                "Women" => 2,
                "Kids" => 3,
                _ => null
            },
            IsActive = category.IsActive,
            ParentCategories = GetParentCategoryOptions()
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CategoryCreate(AdminCategoryFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.ParentCategories = GetParentCategoryOptions();
            return View("CategoryForm", model);
        }

        TempData["SuccessMessage"] = $"Category \"{model.CategoryName}\" created successfully.";
        return RedirectToAction(nameof(Categories));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CategoryEdit(AdminCategoryFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.ParentCategories = GetParentCategoryOptions();
            return View("CategoryForm", model);
        }

        TempData["SuccessMessage"] = $"Category \"{model.CategoryName}\" updated successfully.";
        return RedirectToAction(nameof(Categories));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CategoryDelete(int id)
    {
        TempData["SuccessMessage"] = "Category deleted successfully.";
        return RedirectToAction(nameof(Categories));
    }

    [HttpGet]
    public IActionResult Orders(string? status)
    {
        var activeStatus = string.IsNullOrWhiteSpace(status) ? "Pending" : status;
        if (!OrderStatuses.Contains(activeStatus))
            activeStatus = "Pending";

        var orders = GetDemoOrders().Where(o => o.Status == activeStatus).ToList();

        return View(new AdminOrderListViewModel
        {
            ActiveStatus = activeStatus,
            StatusTabs = OrderStatuses,
            Orders = orders,
            StatusOptions = OrderStatuses.Select(s => new AdminSelectOptionViewModel { Value = Array.IndexOf(OrderStatuses, s), Label = s }).ToList()
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult UpdateStatus(int orderId, string status)
    {
        if (!OrderStatuses.Contains(status))
        {
            TempData["ErrorMessage"] = "Invalid order status.";
            return RedirectToAction(nameof(Orders));
        }

        TempData["SuccessMessage"] = $"Order #{orderId} status updated to {status}.";
        return RedirectToAction(nameof(Orders), new { status });
    }

    private static IReadOnlyList<AdminUserRowViewModel> GetDemoUsers() =>
    [
        new() { UserId = 1, FullName = "XIV Admin", Email = "admin@xivqr.com", Role = "Admin", IsActive = true, CreatedAtDisplay = "Jan 1, 2024" },
        new() { UserId = 2, FullName = "Sarah Chen", Email = "sarah.chen@email.com", Role = "Member", IsActive = true, CreatedAtDisplay = "Feb 12, 2024" },
        new() { UserId = 3, FullName = "Marcus Johnson", Email = "marcus.j@email.com", Role = "Member", IsActive = true, CreatedAtDisplay = "Feb 18, 2024" },
        new() { UserId = 4, FullName = "Emily Rodriguez", Email = "emily.r@email.com", Role = "Member", IsActive = false, CreatedAtDisplay = "Mar 3, 2024" },
        new() { UserId = 5, FullName = "James Wilson", Email = "james.w@email.com", Role = "Member", IsActive = true, CreatedAtDisplay = "Mar 22, 2024" },
        new() { UserId = 6, FullName = "Priya Patel", Email = "priya.p@email.com", Role = "Member", IsActive = true, CreatedAtDisplay = "Apr 5, 2024" }
    ];

    private static IReadOnlyList<AdminProductRowViewModel> GetDemoProducts() =>
    [
        new() { ProductId = 1, ProductName = "Full Sleeve Zipper", CategoryName = "T-Shirts", PriceDisplay = "$ 99", ImageUrl = "https://images.unsplash.com/photo-1583743814966-8936f5b7be1a?w=120&h=150&fit=crop", IsActive = true, VariantCount = 6 },
        new() { ProductId = 2, ProductName = "Basic Heavy Weight T-Shirt", CategoryName = "T-Shirts", PriceDisplay = "$ 99", ImageUrl = "https://images.unsplash.com/photo-1618354691373-d851c5c3a990?w=120&h=150&fit=crop", IsActive = true, VariantCount = 4 },
        new() { ProductId = 3, ProductName = "Basic Slim Fit T-Shirt", CategoryName = "T-Shirts", PriceDisplay = "$ 99", ImageUrl = "https://images.unsplash.com/photo-1521572163474-6864f9cf17ab?w=120&h=150&fit=crop", IsActive = true, VariantCount = 4 },
        new() { ProductId = 4, ProductName = "Abstract Print Shirt", CategoryName = "Shirts", PriceDisplay = "$ 99", ImageUrl = "https://images.unsplash.com/photo-1576566588028-4147f3842f27?w=120&h=150&fit=crop", IsActive = true, VariantCount = 3 },
        new() { ProductId = 5, ProductName = "Classic Oxford Shirt", CategoryName = "Shirts", PriceDisplay = "$ 119", ImageUrl = "https://images.unsplash.com/photo-1596755094514-f87e34085b2c?w=120&h=150&fit=crop", IsActive = true, VariantCount = 5 },
        new() { ProductId = 6, ProductName = "Slim Fit Chinos", CategoryName = "Pants", PriceDisplay = "$ 129", ImageUrl = "https://images.unsplash.com/photo-1473966968600-fa801b869a1a?w=120&h=150&fit=crop", IsActive = true, VariantCount = 4 },
        new() { ProductId = 7, ProductName = "Floral Summer Dress", CategoryName = "Dresses", PriceDisplay = "$ 149", ImageUrl = "https://images.unsplash.com/photo-1595777457583-95e059d581b8?w=120&h=150&fit=crop", IsActive = true, VariantCount = 3 },
        new() { ProductId = 8, ProductName = "Kids Graphic Tee", CategoryName = "T-Shirts", PriceDisplay = "$ 49", ImageUrl = "https://images.unsplash.com/photo-1503342217505-b00a15ec3261?w=120&h=150&fit=crop", IsActive = false, VariantCount = 2 }
    ];

    private static IReadOnlyList<AdminCategoryRowViewModel> GetDemoCategories() =>
    [
        new() { CategoryId = 1, CategoryName = "Men", ParentCategoryName = null, ProductCount = 0, SubcategoryCount = 3, IsActive = true },
        new() { CategoryId = 2, CategoryName = "Women", ParentCategoryName = null, ProductCount = 0, SubcategoryCount = 3, IsActive = true },
        new() { CategoryId = 3, CategoryName = "Kids", ParentCategoryName = null, ProductCount = 0, SubcategoryCount = 2, IsActive = true },
        new() { CategoryId = 4, CategoryName = "T-Shirts", ParentCategoryName = "Men", ProductCount = 3, SubcategoryCount = 0, IsActive = true },
        new() { CategoryId = 5, CategoryName = "Shirts", ParentCategoryName = "Men", ProductCount = 2, SubcategoryCount = 0, IsActive = true },
        new() { CategoryId = 6, CategoryName = "Pants", ParentCategoryName = "Men", ProductCount = 1, SubcategoryCount = 0, IsActive = true },
        new() { CategoryId = 7, CategoryName = "Dresses", ParentCategoryName = "Women", ProductCount = 1, SubcategoryCount = 0, IsActive = true },
        new() { CategoryId = 8, CategoryName = "T-Shirts", ParentCategoryName = "Women", ProductCount = 0, SubcategoryCount = 0, IsActive = true },
        new() { CategoryId = 9, CategoryName = "T-Shirts", ParentCategoryName = "Kids", ProductCount = 1, SubcategoryCount = 0, IsActive = true }
    ];

    private static IReadOnlyList<AdminOrderRowViewModel> GetDemoOrders() =>
    [
        new() { OrderId = 1045, OrderNumber = "#1045", CustomerName = "Sarah Chen", CustomerEmail = "sarah.chen@email.com", TotalDisplay = "$ 198", Status = "Pending", PaymentMethod = "Credit Card", OrderDateDisplay = "Jun 2, 2024", ItemCount = 2 },
        new() { OrderId = 1044, OrderNumber = "#1044", CustomerName = "Marcus Johnson", CustomerEmail = "marcus.j@email.com", TotalDisplay = "$ 99", Status = "Pending", PaymentMethod = "PayPal", OrderDateDisplay = "Jun 1, 2024", ItemCount = 1 },
        new() { OrderId = 1043, OrderNumber = "#1043", CustomerName = "James Wilson", CustomerEmail = "james.w@email.com", TotalDisplay = "$ 248", Status = "Processing", PaymentMethod = "Credit Card", OrderDateDisplay = "May 30, 2024", ItemCount = 2 },
        new() { OrderId = 1042, OrderNumber = "#1042", CustomerName = "Priya Patel", CustomerEmail = "priya.p@email.com", TotalDisplay = "$ 297", Status = "Delivered", PaymentMethod = "Credit Card", OrderDateDisplay = "Mar 15, 2024", ItemCount = 3 },
        new() { OrderId = 1041, OrderNumber = "#1041", CustomerName = "Emily Rodriguez", CustomerEmail = "emily.r@email.com", TotalDisplay = "$ 149", Status = "Shipped", PaymentMethod = "PayPal", OrderDateDisplay = "May 28, 2024", ItemCount = 1 },
        new() { OrderId = 1040, OrderNumber = "#1040", CustomerName = "Sarah Chen", CustomerEmail = "sarah.chen@email.com", TotalDisplay = "$ 129", Status = "Cancelled", PaymentMethod = "Credit Card", OrderDateDisplay = "May 20, 2024", ItemCount = 1 },
        new() { OrderId = 1039, OrderNumber = "#1039", CustomerName = "Marcus Johnson", CustomerEmail = "marcus.j@email.com", TotalDisplay = "$ 396", Status = "Delivered", PaymentMethod = "Credit Card", OrderDateDisplay = "Apr 10, 2024", ItemCount = 4 },
        new() { OrderId = 1038, OrderNumber = "#1038", CustomerName = "James Wilson", CustomerEmail = "james.w@email.com", TotalDisplay = "$ 199", Status = "Shipped", PaymentMethod = "PayPal", OrderDateDisplay = "Feb 28, 2024", ItemCount = 1 }
    ];

    private static IReadOnlyList<AdminSelectOptionViewModel> GetCategoryOptions() =>
    [
        new() { Value = 4, Label = "Men → T-Shirts" },
        new() { Value = 5, Label = "Men → Shirts" },
        new() { Value = 6, Label = "Men → Pants" },
        new() { Value = 7, Label = "Women → Dresses" },
        new() { Value = 8, Label = "Women → T-Shirts" },
        new() { Value = 9, Label = "Kids → T-Shirts" }
    ];

    private static IReadOnlyList<AdminSelectOptionViewModel> GetParentCategoryOptions() =>
    [
        new() { Value = 1, Label = "Men" },
        new() { Value = 2, Label = "Women" },
        new() { Value = 3, Label = "Kids" }
    ];
}
