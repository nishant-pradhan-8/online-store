using OnlineStore.Helpers;
using OnlineStore.Models;
using OnlineStore.Repositories;
using OnlineStore.ViewModels;

namespace OnlineStore.Services;

public class AdminService(
    IOrderRepository orderRepository,
    IUserRepository userRepository,
    IProductRepository productRepository,
    ICategoryRepository categoryRepository,
    IOrderService orderService,
    IWebHostEnvironment environment) : IAdminService
{
    private const int LowStockThreshold = 10;
    private const int RecentOrderCount = 5;
    private const int TopProductCount = 5;

    private static readonly string[] Statuses = ["Pending", "Processing", "Shipped", "Delivered", "Cancelled"];

    public IReadOnlyList<string> OrderStatuses => Statuses;

    public async Task<AdminDashboardViewModel> GetDashboardAsync(string period = "7", CancellationToken cancellationToken = default)
    {
        var normalizedPeriod = NormalizePeriod(period);
        var (startDate, endDate, groupByMonth) = ResolveSalesPeriod(normalizedPeriod);

        var totalRevenue = await orderRepository.GetTotalRevenueAsync(cancellationToken);
        var totalOrders = await orderRepository.GetTotalOrderCountAsync(cancellationToken);
        var pendingOrders = await orderRepository.GetPendingOrderCountAsync(cancellationToken);
        var totalUsers = await userRepository.CountAsync(cancellationToken);
        var lowStockAlerts = await productRepository.CountLowStockVariantsAsync(LowStockThreshold, cancellationToken);
        var statusCounts = await orderRepository.GetOrderCountsByStatusAsync(Statuses, cancellationToken);
        var topProducts = await orderRepository.GetTopProductsByQuantityAsync(TopProductCount, cancellationToken);
        var categoryRevenue = await orderRepository.GetRevenueByTopLevelCategoryAsync(cancellationToken);
        var topLevelCategories = await categoryRepository.GetTopLevelCategoryNamesAsync(cancellationToken);
        var recentOrders = await orderRepository.GetRecentOrdersAsync(RecentOrderCount, cancellationToken);

        AdminChartDecimalSeriesViewModel salesOverTimeChart;
        if (groupByMonth)
        {
            var monthlyRevenue = await orderRepository.GetMonthlyRevenueAsync(startDate, endDate, cancellationToken);
            var months = Enumerable.Range(1, endDate.Month)
                .Select(month => new DateTime(endDate.Year, month, 1))
                .ToList();

            salesOverTimeChart = new AdminChartDecimalSeriesViewModel
            {
                Labels = months.Select(m => m.ToString("MMM")).ToList(),
                Values = months.Select(m => monthlyRevenue.GetValueOrDefault(m.Month, 0m)).ToList()
            };
        }
        else
        {
            var dailyRevenue = await orderRepository.GetDailyRevenueAsync(startDate, endDate, cancellationToken);
            var dayCount = (endDate - startDate).Days + 1;
            var dayRange = Enumerable.Range(0, dayCount)
                .Select(offset => startDate.AddDays(offset))
                .ToList();

            salesOverTimeChart = new AdminChartDecimalSeriesViewModel
            {
                Labels = dayRange.Select(d => d.ToString("MMM d")).ToList(),
                Values = dayRange.Select(d => dailyRevenue.GetValueOrDefault(d, 0m)).ToList()
            };
        }

        var categoryRevenueLookup = categoryRevenue.ToDictionary(x => x.CategoryName, x => x.Revenue, StringComparer.OrdinalIgnoreCase);

        return new AdminDashboardViewModel
        {
            TotalRevenue = totalRevenue,
            TotalRevenueDisplay = FormatPrice(totalRevenue),
            TotalOrders = totalOrders,
            PendingOrders = pendingOrders,
            TotalUsers = totalUsers,
            LowStockAlerts = lowStockAlerts,
            Period = normalizedPeriod,
            SalesChartTitle = GetSalesChartTitle(normalizedPeriod),
            DailyRevenueChart = salesOverTimeChart,
            OrderStatusChart = new AdminChartIntSeriesViewModel
            {
                Labels = Statuses.ToList(),
                Values = Statuses.Select(status => statusCounts.GetValueOrDefault(status, 0)).ToList()
            },
            TopProductsChart = new AdminChartIntSeriesViewModel
            {
                Labels = topProducts.Select(p => p.ProductName).ToList(),
                Values = topProducts.Select(p => p.QuantitySold).ToList()
            },
            CategoryRevenueChart = new AdminChartDecimalSeriesViewModel
            {
                Labels = topLevelCategories.ToList(),
                Values = topLevelCategories
                    .Select(name => categoryRevenueLookup.GetValueOrDefault(name, 0m))
                    .ToList()
            },
            RecentOrders = recentOrders.Select(MapRecentOrder).ToList()
        };
    }

    public async Task<AdminUserListViewModel> GetUsersAsync(CancellationToken cancellationToken = default)
    {
        var users = await userRepository.GetAllAsync(cancellationToken);
        return new AdminUserListViewModel
        {
            Users = users.Select(MapUserRow).ToList()
        };
    }

    public async Task<AdminUserEditViewModel?> GetUserEditAsync(int userId, CancellationToken cancellationToken = default)
    {
        var user = await userRepository.GetByIdForAdminAsync(userId, cancellationToken);
        return user is null ? null : MapUserEdit(user);
    }

    public async Task<(bool Success, string? ErrorMessage)> UpdateUserAsync(
        AdminUserEditViewModel model,
        CancellationToken cancellationToken = default)
    {
        var user = await userRepository.GetByIdForAdminAsync(model.UserId, cancellationToken);
        if (user is null)
            return (false, "User not found.");

        if (await userRepository.EmailExistsForOtherUserAsync(model.UserId, model.Email, cancellationToken))
            return (false, "Another account already uses this email address.");

        if (!Enum.TryParse<UserRole>(model.Role, out var role))
            return (false, "Invalid role selected.");

        user.FullName = model.FullName.Trim();
        user.Email = model.Email.Trim();
        user.Phone = string.IsNullOrWhiteSpace(model.Phone) ? null : model.Phone.Trim();
        user.Address = string.IsNullOrWhiteSpace(model.Address) ? null : model.Address.Trim();
        user.Role = role;
        user.IsActive = model.IsActive;

        await userRepository.UpdateAsync(user, cancellationToken);
        return (true, null);
    }

    public async Task<(bool Success, string? ErrorMessage)> DeleteUserAsync(
        int userId,
        int? currentUserId,
        CancellationToken cancellationToken = default)
    {
        if (currentUserId == userId)
            return (false, "You cannot delete your own account.");

        var user = await userRepository.GetByIdForAdminAsync(userId, cancellationToken);
        if (user is null)
            return (false, "User not found.");

        if (user.Role == UserRole.Admin)
            return (false, "Admin accounts cannot be deleted.");

        var deleted = await userRepository.DeleteAsync(userId, cancellationToken);
        return deleted ? (true, null) : (false, "User not found.");
    }

    public async Task<AdminProductListViewModel> GetProductsAsync(CancellationToken cancellationToken = default)
    {
        var products = await productRepository.GetAllForAdminAsync(cancellationToken);
        return new AdminProductListViewModel
        {
            Products = products.Select(MapProductRow).ToList()
        };
    }

    public async Task<AdminProductFormViewModel?> GetProductFormAsync(int? productId, CancellationToken cancellationToken = default)
    {
        var categories = await categoryRepository.GetSubcategoryOptionsAsync(cancellationToken);

        if (productId is null)
        {
            return new AdminProductFormViewModel
            {
                Categories = categories,
                AvailableColors = ColorHelper.KnownColorNames
            };
        }

        var product = await productRepository.GetByIdForAdminAsync(productId.Value, cancellationToken);
        if (product is null)
            return null;

        var variantColors = product.ProductVariants
            .Select(v => v.Color)
            .Where(c => !string.IsNullOrWhiteSpace(c))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        var availableColors = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var color in variantColors)
            availableColors.Add(color);
        foreach (var imageColor in product.ProductImages.Select(i => i.Color))
        {
            if (!string.IsNullOrWhiteSpace(imageColor))
                availableColors.Add(imageColor.Trim());
        }

        return new AdminProductFormViewModel
        {
            ProductId = product.ProductID,
            ProductName = product.ProductName,
            CategoryId = product.CategoryID,
            Description = product.Description,
            Price = product.Price,
            IsActive = product.IsActive,
            ExistingImages = product.ProductImages
                .OrderByDescending(i => i.IsPrimary)
                .ThenBy(i => i.SortOrder)
                .ThenBy(i => i.ProductImageID)
                .Select(i => new AdminProductImageViewModel
                {
                    ProductImageId = i.ProductImageID,
                    ImageUrl = i.ImageURL,
                    IsPrimary = i.IsPrimary,
                    SortOrder = i.SortOrder,
                    Color = i.Color
                })
                .ToList(),
            Categories = categories,
            // Must match variant color names — those drive the storefront swatches.
            AvailableColors = availableColors.Count > 0
                ? availableColors.ToList()
                : ColorHelper.KnownColorNames
        };
    }

    public async Task<(bool Success, string? ErrorMessage)> CreateProductAsync(
        AdminProductFormViewModel model,
        CancellationToken cancellationToken = default)
    {
        var newFiles = GetValidNewImages(model.NewImages);
        if (newFiles.Count == 0)
            return (false, "Please upload at least one product image.");

        if (newFiles.Count > ProductImageStorage.MaxImagesPerProduct)
            return (false, $"You can upload up to {ProductImageStorage.MaxImagesPerProduct} images.");

        var savedPaths = new List<string>();
        foreach (var file in newFiles)
        {
            var path = await ProductImageStorage.SaveAsync(file, environment, cancellationToken);
            if (path is null)
                return (false, "One or more images use an unsupported file type. Use JPG, PNG, WEBP, or GIF.");

            savedPaths.Add(path);
        }

        var newImageColor = NormalizeImageColor(model.NewImageColor);
        var product = new Product
        {
            ProductName = model.ProductName.Trim(),
            CategoryID = model.CategoryId,
            Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim(),
            Price = model.Price,
            ImageURL = savedPaths[0],
            IsActive = model.IsActive,
            CreatedAt = DateTime.UtcNow,
            ProductImages = savedPaths.Select((path, index) => new ProductImage
            {
                ImageURL = path,
                SortOrder = index,
                IsPrimary = index == 0,
                Color = newImageColor
            }).ToList()
        };

        await productRepository.CreateAsync(product, cancellationToken);
        return (true, null);
    }

    public async Task<(bool Success, string? ErrorMessage)> UpdateProductAsync(
        AdminProductFormViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (!model.ProductId.HasValue)
            return (false, "Product not found.");

        var product = await productRepository.GetByIdForAdminAsync(model.ProductId.Value, cancellationToken);
        if (product is null)
            return (false, "Product not found.");

        var removeIds = model.RemoveImageIds?.Distinct().ToHashSet() ?? [];
        var remainingCount = product.ProductImages.Count(i => !removeIds.Contains(i.ProductImageID));
        var newFiles = GetValidNewImages(model.NewImages);

        if (remainingCount + newFiles.Count == 0)
            return (false, "A product must keep at least one image.");

        if (remainingCount + newFiles.Count > ProductImageStorage.MaxImagesPerProduct)
            return (false, $"You can keep up to {ProductImageStorage.MaxImagesPerProduct} images per product.");

        var imagesToRemove = product.ProductImages
            .Where(i => removeIds.Contains(i.ProductImageID))
            .ToList();

        foreach (var image in imagesToRemove)
        {
            ProductImageStorage.DeleteIfLocal(image.ImageURL, environment);
            product.ProductImages.Remove(image);
        }

        foreach (var image in product.ProductImages)
        {
            if (model.ImageColors.TryGetValue(image.ProductImageID, out var color))
                image.Color = NormalizeImageColor(color);
        }

        var nextSort = product.ProductImages.Count == 0
            ? 0
            : product.ProductImages.Max(i => i.SortOrder) + 1;

        var newImageColor = NormalizeImageColor(model.NewImageColor);
        foreach (var file in newFiles)
        {
            var path = await ProductImageStorage.SaveAsync(file, environment, cancellationToken);
            if (path is null)
                return (false, "One or more images use an unsupported file type. Use JPG, PNG, WEBP, or GIF.");

            product.ProductImages.Add(new ProductImage
            {
                ImageURL = path,
                SortOrder = nextSort++,
                IsPrimary = false,
                Color = newImageColor
            });
        }

        var ordered = product.ProductImages
            .OrderBy(i => i.SortOrder)
            .ThenBy(i => i.ProductImageID)
            .ToList();

        for (var i = 0; i < ordered.Count; i++)
        {
            ordered[i].SortOrder = i;
            ordered[i].IsPrimary = i == 0;
        }

        product.ProductName = model.ProductName.Trim();
        product.CategoryID = model.CategoryId;
        product.Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();
        product.Price = model.Price;
        product.IsActive = model.IsActive;
        product.ImageURL = ordered[0].ImageURL;

        await productRepository.UpdateAsync(product, cancellationToken);
        return (true, null);
    }

    private static List<IFormFile> GetValidNewImages(List<IFormFile>? files) =>
        files?
            .Where(f => f is { Length: > 0 })
            .ToList()
        ?? [];

    private static string? NormalizeImageColor(string? color) =>
        string.IsNullOrWhiteSpace(color) ? null : color.Trim();

    public async Task<(bool Success, string? ErrorMessage)> DeleteProductAsync(
        int productId,
        CancellationToken cancellationToken = default)
    {
        var deleted = await productRepository.DeleteAsync(productId, cancellationToken);
        return deleted ? (true, null) : (false, "Product not found.");
    }

    public async Task<AdminCategoryListViewModel> GetCategoriesAsync(CancellationToken cancellationToken = default)
    {
        var categories = await categoryRepository.GetAllForAdminAsync(cancellationToken);
        return new AdminCategoryListViewModel
        {
            Categories = categories.Select(MapCategoryRow).ToList()
        };
    }

    public async Task<AdminCategoryFormViewModel?> GetCategoryFormAsync(int? categoryId, CancellationToken cancellationToken = default)
    {
        var parentCategories = await categoryRepository.GetParentCategoryOptionsAsync(cancellationToken);

        if (categoryId is null)
        {
            return new AdminCategoryFormViewModel { ParentCategories = parentCategories };
        }

        var category = await categoryRepository.GetByIdForAdminAsync(categoryId.Value, cancellationToken);
        if (category is null)
            return null;

        return new AdminCategoryFormViewModel
        {
            CategoryId = category.CategoryID,
            CategoryName = category.CategoryName,
            Description = category.Description,
            ImageUrl = category.ImageURL,
            ParentCategoryId = category.ParentCategoryID,
            IsActive = category.IsActive,
            ParentCategories = parentCategories
        };
    }

    public async Task<(bool Success, string? ErrorMessage)> CreateCategoryAsync(
        AdminCategoryFormViewModel model,
        CancellationToken cancellationToken = default)
    {
        var category = new Category
        {
            CategoryName = model.CategoryName.Trim(),
            Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim(),
            ImageURL = string.IsNullOrWhiteSpace(model.ImageUrl) ? null : model.ImageUrl.Trim(),
            ParentCategoryID = model.ParentCategoryId,
            IsActive = model.IsActive
        };

        await categoryRepository.CreateAsync(category, cancellationToken);
        return (true, null);
    }

    public async Task<(bool Success, string? ErrorMessage)> UpdateCategoryAsync(
        AdminCategoryFormViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (!model.CategoryId.HasValue)
            return (false, "Category not found.");

        if (model.ParentCategoryId == model.CategoryId)
            return (false, "A category cannot be its own parent.");

        var category = await categoryRepository.GetByIdForAdminAsync(model.CategoryId.Value, cancellationToken);
        if (category is null)
            return (false, "Category not found.");

        category.CategoryName = model.CategoryName.Trim();
        category.Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();
        category.ImageURL = string.IsNullOrWhiteSpace(model.ImageUrl) ? null : model.ImageUrl.Trim();
        category.ParentCategoryID = model.ParentCategoryId;
        category.IsActive = model.IsActive;

        await categoryRepository.UpdateAsync(category, cancellationToken);
        return (true, null);
    }

    public async Task<(bool Success, string? ErrorMessage)> DeleteCategoryAsync(
        int categoryId,
        CancellationToken cancellationToken = default)
    {
        var result = await categoryRepository.DeleteAsync(categoryId, cancellationToken);
        return (result.Success, result.ErrorMessage);
    }

    public async Task<AdminOrderListViewModel> GetOrdersAsync(string? status, CancellationToken cancellationToken = default)
    {
        var activeStatus = string.IsNullOrWhiteSpace(status) ? "Pending" : status;
        if (!Statuses.Contains(activeStatus))
            activeStatus = "Pending";

        var orders = await orderRepository.GetOrdersByStatusAsync(activeStatus, cancellationToken);

        return new AdminOrderListViewModel
        {
            ActiveStatus = activeStatus,
            StatusTabs = Statuses,
            Orders = orders.Select(MapOrderRow).ToList(),
            StatusOptions = Statuses
                .Select((label, index) => new AdminSelectOptionViewModel { Value = index, Label = label })
                .ToList()
        };
    }

    public Task<(bool Success, string? ErrorMessage)> UpdateOrderStatusAsync(
        int orderId,
        string status,
        CancellationToken cancellationToken = default) =>
        orderService.UpdateStatusAsync(orderId, status, cancellationToken);

    private static AdminUserRowViewModel MapUserRow(User user) =>
        new()
        {
            UserId = user.UserID,
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role.ToString(),
            IsActive = user.IsActive,
            CreatedAtDisplay = user.CreatedAt.ToLocalTime().ToString("MMM d, yyyy")
        };

    private static AdminUserEditViewModel MapUserEdit(User user) =>
        new()
        {
            UserId = user.UserID,
            FullName = user.FullName,
            Email = user.Email,
            Phone = user.Phone,
            Address = user.Address,
            Role = user.Role.ToString(),
            IsActive = user.IsActive
        };

    private static AdminProductRowViewModel MapProductRow(Product product) =>
        new()
        {
            ProductId = product.ProductID,
            ProductName = product.ProductName,
            CategoryName = product.Category.ParentCategory is not null
                ? $"{product.Category.ParentCategory.CategoryName} → {product.Category.CategoryName}"
                : product.Category.CategoryName,
            PriceDisplay = FormatPrice(product.Price),
            ImageUrl = ProductMapper.ResolveCoverImage(product),
            IsActive = product.IsActive,
            VariantCount = product.ProductVariants.Count
        };

    private static AdminCategoryRowViewModel MapCategoryRow(Category category) =>
        new()
        {
            CategoryId = category.CategoryID,
            CategoryName = category.CategoryName,
            ParentCategoryName = category.ParentCategory?.CategoryName,
            ProductCount = category.Products.Count,
            SubcategoryCount = category.Subcategories.Count,
            IsActive = category.IsActive
        };

    private static AdminOrderRowViewModel MapOrderRow(Order order) =>
        new()
        {
            OrderId = order.OrderID,
            OrderNumber = $"#{order.OrderID}",
            CustomerName = order.User.FullName,
            CustomerEmail = order.User.Email,
            TotalDisplay = FormatPrice(order.TotalAmount),
            Status = order.Status,
            PaymentMethod = order.PaymentMethod,
            OrderDateDisplay = order.OrderDate.ToLocalTime().ToString("MMM d, yyyy"),
            ItemCount = order.OrderItems.Count
        };

    private static AdminRecentOrderViewModel MapRecentOrder(Order order) =>
        new()
        {
            OrderId = order.OrderID,
            OrderNumber = $"#{order.OrderID}",
            CustomerName = order.User.FullName,
            TotalDisplay = FormatPrice(order.TotalAmount),
            Status = order.Status,
            OrderDateDisplay = order.OrderDate.ToLocalTime().ToString("MMM d, yyyy")
        };

    private static string NormalizePeriod(string? period) =>
        period?.ToLowerInvariant() switch
        {
            "30" => "30",
            "month" => "month",
            "year" => "year",
            _ => "7"
        };

    private static (DateTime StartDate, DateTime EndDate, bool GroupByMonth) ResolveSalesPeriod(string period)
    {
        var today = DateTime.UtcNow.Date;

        return period switch
        {
            "30" => (today.AddDays(-29), today, false),
            "month" => (new DateTime(today.Year, today.Month, 1, 0, 0, 0, DateTimeKind.Utc), today, false),
            "year" => (new DateTime(today.Year, 1, 1, 0, 0, 0, DateTimeKind.Utc), today, true),
            _ => (today.AddDays(-6), today, false)
        };
    }

    private static string GetSalesChartTitle(string period) =>
        period switch
        {
            "30" => "Sales Over Time — Last 30 Days",
            "month" => "Sales Over Time — This Month",
            "year" => "Sales Over Time — This Year",
            _ => "Sales Over Time — Last 7 Days"
        };

    private static string FormatPrice(decimal price) => $"$ {price:N0}";
}
