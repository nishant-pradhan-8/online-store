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
    ICouponRepository couponRepository,
    IPaymentRepository paymentRepository,
    IOrderService orderService,
    IWebHostEnvironment environment) : IAdminService
{
    private const int LowStockThreshold = 10;
    private const int RecentOrderCount = 5;
    private const int LowStockItemCount = 20;
    private const int TopProductCount = 5;

    private static readonly string[] DefaultSizes = ["XS", "S", "M", "L", "XL", "2X"];
    private static readonly string[] Statuses = ["Pending", "Processing", "Shipped", "Delivered", "Cancelled"];
    private static readonly string[] OrderStatusTabs = ["All", "Pending", "Processing", "Shipped", "Delivered", "Cancelled"];
    private static readonly string[] PaymentStatuses = ["Pending", "Paid", "Failed", "Refunded"];

    public IReadOnlyList<string> OrderStatuses => Statuses;

    public async Task<AdminDashboardViewModel> GetDashboardAsync(string period = "7", CancellationToken cancellationToken = default)
    {
        var normalizedPeriod = NormalizePeriod(period);
        var (startDate, endDate, groupByMonth) = ResolveSalesPeriod(normalizedPeriod);

        var totalRevenue = await orderRepository.GetTotalRevenueAsync(cancellationToken);
        var totalOrders = await orderRepository.GetTotalOrderCountAsync(cancellationToken);
        var pendingOrders = await orderRepository.GetPendingOrderCountAsync(cancellationToken);
        var totalUsers = await userRepository.CountAsync(cancellationToken);
        var totalProducts = await productRepository.CountAsync(cancellationToken);
        var lowStockAlerts = await productRepository.CountLowStockVariantsAsync(LowStockThreshold, cancellationToken);
        var lowStockItems = await productRepository.GetLowStockVariantsAsync(
            LowStockThreshold,
            LowStockItemCount,
            cancellationToken);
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
            TotalProducts = totalProducts,
            LowStockAlerts = lowStockAlerts,
            LowStockThreshold = LowStockThreshold,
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
            RecentOrders = recentOrders.Select(MapRecentOrder).ToList(),
            LowStockItems = lowStockItems.Select(v => new AdminLowStockItemViewModel
            {
                ProductId = v.ProductID,
                ProductName = v.Product.ProductName,
                Sku = v.SKU,
                Size = v.Size,
                Color = v.Color,
                StockQuantity = v.StockQuantity
            }).ToList()
        };
    }

    public async Task<AdminUserListViewModel> GetUsersAsync(
        string? search = null,
        string? role = null,
        string? status = null,
        CancellationToken cancellationToken = default)
    {
        var normalizedSearch = NormalizeSearch(search);
        var normalizedRole = NormalizeRole(role);
        var normalizedStatus = NormalizeActiveStatus(status);

        var users = await userRepository.GetAllAsync(
            normalizedSearch,
            normalizedRole,
            normalizedStatus,
            cancellationToken);

        return new AdminUserListViewModel
        {
            Search = normalizedSearch ?? string.Empty,
            Role = normalizedRole ?? string.Empty,
            Status = normalizedStatus ?? string.Empty,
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

    public async Task<AdminProductListViewModel> GetProductsAsync(
        string? search = null,
        string? status = null,
        CancellationToken cancellationToken = default)
    {
        var normalizedSearch = NormalizeSearch(search);
        var normalizedStatus = NormalizeActiveStatus(status);

        var products = await productRepository.GetAllForAdminAsync(
            normalizedSearch,
            normalizedStatus,
            cancellationToken);

        return new AdminProductListViewModel
        {
            Search = normalizedSearch ?? string.Empty,
            Status = normalizedStatus ?? string.Empty,
            Products = products.Select(MapProductRow).ToList()
        };
    }

    public async Task<AdminProductFormViewModel?> GetProductFormAsync(int? productId, CancellationToken cancellationToken = default)
    {
        var parentCategories = await categoryRepository.GetParentCategoryOptionsAsync(cancellationToken);
        var categories = await categoryRepository.GetSubcategoryOptionsAsync(cancellationToken);
        var sizes = DefaultSizes;

        if (productId is null)
        {
            return new AdminProductFormViewModel
            {
                ParentCategories = parentCategories,
                Categories = categories,
                AvailableColors = ColorHelper.KnownColorNames,
                AvailableSizes = sizes,
                Variants =
                [
                    new AdminProductVariantRowViewModel
                    {
                        Size = "M",
                        Color = "Black",
                        StockQuantity = 25
                    }
                ]
            };
        }

        var product = await productRepository.GetByIdForAdminAsync(productId.Value, cancellationToken);
        if (product is null)
            return null;

        var availableColors = new SortedSet<string>(ColorHelper.KnownColorNames, StringComparer.OrdinalIgnoreCase);
        foreach (var color in product.ProductVariants.Select(v => v.Color))
        {
            if (!string.IsNullOrWhiteSpace(color))
                availableColors.Add(color.Trim());
        }

        foreach (var imageColor in product.ProductImages.Select(i => i.Color))
        {
            if (!string.IsNullOrWhiteSpace(imageColor))
                availableColors.Add(imageColor.Trim());
        }

        return new AdminProductFormViewModel
        {
            ProductId = product.ProductID,
            ProductName = product.ProductName,
            ParentCategoryId = product.Category.ParentCategoryID ?? 0,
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
            Variants = product.ProductVariants
                .OrderBy(v => v.Color)
                .ThenBy(v => v.Size)
                .Select(v => new AdminProductVariantRowViewModel
                {
                    VariantId = v.VariantID,
                    Size = v.Size,
                    Color = v.Color,
                    StockQuantity = v.StockQuantity,
                    SKU = v.SKU
                })
                .ToList(),
            ParentCategories = parentCategories,
            Categories = categories,
            AvailableColors = availableColors.ToList(),
            AvailableSizes = sizes
        };
    }

    public async Task<(bool Success, string? ErrorMessage)> CreateProductAsync(
        AdminProductFormViewModel model,
        CancellationToken cancellationToken = default)
    {
        var categoryError = await ValidateProductCategoryAsync(model, cancellationToken);
        if (categoryError is not null)
            return (false, categoryError);

        var newFiles = GetValidNewImages(model.NewImages);
        if (newFiles.Count == 0)
            return (false, "Please upload at least one product image.");

        if (newFiles.Count > ProductImageStorage.MaxImagesPerProduct)
            return (false, $"You can upload up to {ProductImageStorage.MaxImagesPerProduct} images.");

        var variants = GetActiveVariantRows(model.Variants);
        if (variants.Count == 0)
            return (false, "Add at least one size/color variant with stock.");

        var variantError = ValidateVariantRows(variants);
        if (variantError is not null)
            return (false, variantError);

        var savedPaths = new List<string>();
        foreach (var file in newFiles)
        {
            var path = await ProductImageStorage.SaveAsync(file, environment, cancellationToken);
            if (path is null)
                return (false, "One or more images use an unsupported file type. Use JPG, PNG, WEBP, or GIF.");

            savedPaths.Add(path);
        }

        var productName = model.ProductName.Trim();
        var product = new Product
        {
            ProductName = productName,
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
                Color = GetNewImageColor(model.NewImageColors, index)
            }).ToList(),
            ProductVariants = variants.Select((row, index) => new ProductVariant
            {
                Size = row.Size.Trim(),
                Color = row.Color.Trim(),
                StockQuantity = row.StockQuantity,
                SKU = ResolveSku(row.SKU, productName, row.Color, row.Size, index + 1)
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

        var categoryError = await ValidateProductCategoryAsync(model, cancellationToken);
        if (categoryError is not null)
            return (false, categoryError);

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

        for (var i = 0; i < newFiles.Count; i++)
        {
            var path = await ProductImageStorage.SaveAsync(newFiles[i], environment, cancellationToken);
            if (path is null)
                return (false, "One or more images use an unsupported file type. Use JPG, PNG, WEBP, or GIF.");

            product.ProductImages.Add(new ProductImage
            {
                ImageURL = path,
                SortOrder = nextSort++,
                IsPrimary = false,
                Color = GetNewImageColor(model.NewImageColors, i)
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

        var syncError = SyncVariants(product, model.Variants);
        if (syncError is not null)
            return (false, syncError);

        if (product.ProductVariants.Count == 0)
            return (false, "A product must keep at least one size/color variant.");

        product.ProductName = model.ProductName.Trim();
        product.CategoryID = model.CategoryId;
        product.Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();
        product.Price = model.Price;
        product.IsActive = model.IsActive;
        product.ImageURL = ordered[0].ImageURL;

        await productRepository.UpdateAsync(product, cancellationToken);
        return (true, null);
    }

    private static List<AdminProductVariantRowViewModel> GetActiveVariantRows(
        List<AdminProductVariantRowViewModel>? rows) =>
        rows?
            .Where(r => !r.Remove)
            .Where(r => !string.IsNullOrWhiteSpace(r.Size) || !string.IsNullOrWhiteSpace(r.Color) || r.VariantId > 0)
            .ToList()
        ?? [];

    private static string? ValidateVariantRows(IReadOnlyList<AdminProductVariantRowViewModel> rows)
    {
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var row in rows)
        {
            if (string.IsNullOrWhiteSpace(row.Size) || string.IsNullOrWhiteSpace(row.Color))
                return "Each variant needs a size and color.";

            if (row.StockQuantity < 0)
                return "Variant stock cannot be negative.";

            var key = $"{row.Size.Trim()}|{row.Color.Trim()}";
            if (!seen.Add(key))
                return $"Duplicate variant: {row.Color.Trim()} / {row.Size.Trim()}.";
        }

        return null;
    }

    private static string? SyncVariants(Product product, List<AdminProductVariantRowViewModel>? rows)
    {
        var submitted = rows ?? [];
        var remaining = new List<AdminProductVariantRowViewModel>();

        foreach (var row in submitted)
        {
            if (row.Remove)
            {
                if (row.VariantId <= 0)
                    continue;

                var existing = product.ProductVariants.FirstOrDefault(v => v.VariantID == row.VariantId);
                if (existing is null)
                    continue;

                if (existing.OrderItems.Count > 0)
                    return $"Cannot remove variant {existing.SKU} because it appears on past orders. Set stock to 0 instead.";

                foreach (var cartItem in existing.CartItems.ToList())
                    existing.CartItems.Remove(cartItem);

                product.ProductVariants.Remove(existing);
                continue;
            }

            remaining.Add(row);
        }

        var validationError = ValidateVariantRows(remaining);
        if (validationError is not null)
            return validationError;

        var productName = product.ProductName;
        var nextSkuIndex = product.ProductVariants.Count + 1;

        foreach (var row in remaining)
        {
            var size = row.Size.Trim();
            var color = row.Color.Trim();

            if (row.VariantId > 0)
            {
                var existing = product.ProductVariants.FirstOrDefault(v => v.VariantID == row.VariantId);
                if (existing is null)
                    continue;

                existing.Size = size;
                existing.Color = color;
                existing.StockQuantity = row.StockQuantity;
                existing.SKU = string.IsNullOrWhiteSpace(row.SKU)
                    ? existing.SKU
                    : row.SKU.Trim();
                continue;
            }

            product.ProductVariants.Add(new ProductVariant
            {
                Size = size,
                Color = color,
                StockQuantity = row.StockQuantity,
                SKU = ResolveSku(row.SKU, productName, color, size, nextSkuIndex++)
            });
        }

        var duplicateCheck = product.ProductVariants
            .GroupBy(v => $"{v.Size}|{v.Color}", StringComparer.OrdinalIgnoreCase)
            .FirstOrDefault(g => g.Count() > 1);

        if (duplicateCheck is not null)
            return "Duplicate size/color variants are not allowed.";

        return null;
    }

    private static string ResolveSku(string? sku, string productName, string color, string size, int index)
    {
        if (!string.IsNullOrWhiteSpace(sku))
            return sku.Trim();

        var prefix = string.Concat(productName.Where(char.IsLetterOrDigit).Take(8)).ToUpperInvariant();
        if (string.IsNullOrEmpty(prefix))
            prefix = "ITEM";

        var colorPart = color.Length >= 3
            ? color[..3].ToUpperInvariant()
            : color.ToUpperInvariant();

        return $"{prefix}-{colorPart}-{size.ToUpperInvariant()}-{index}";
    }

    private async Task<string?> ValidateProductCategoryAsync(
        AdminProductFormViewModel model,
        CancellationToken cancellationToken)
    {
        if (model.ParentCategoryId <= 0 || model.CategoryId <= 0)
            return "Select both a parent category and a subcategory.";

        var subcategory = await categoryRepository.GetByIdForAdminAsync(model.CategoryId, cancellationToken);
        if (subcategory is null || !subcategory.IsActive || subcategory.ParentCategoryID is null)
            return "Select a valid subcategory.";

        if (subcategory.ParentCategoryID != model.ParentCategoryId)
            return "The subcategory does not belong to the selected parent category.";

        return null;
    }

    private static List<IFormFile> GetValidNewImages(List<IFormFile>? files) =>
        files?
            .Where(f => f is { Length: > 0 })
            .ToList()
        ?? [];

    private static string? NormalizeImageColor(string? color) =>
        string.IsNullOrWhiteSpace(color) ? null : color.Trim();

    private static string? GetNewImageColor(List<string?>? colors, int index)
    {
        if (colors is null || index < 0 || index >= colors.Count)
            return null;

        return NormalizeImageColor(colors[index]);
    }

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
            ExistingImageUrl = category.ImageURL,
            ParentCategoryId = category.ParentCategoryID,
            IsActive = category.IsActive,
            ParentCategories = parentCategories
        };
    }

    public async Task<(bool Success, string? ErrorMessage)> CreateCategoryAsync(
        AdminCategoryFormViewModel model,
        CancellationToken cancellationToken = default)
    {
        string? imageUrl = null;
        if (model.ImageFile is not null)
        {
            if (!ProductImageStorage.IsValidImage(model.ImageFile))
                return (false, "Use JPG, PNG, WEBP, or GIF for the category image.");

            imageUrl = await ProductImageStorage.SaveCategoryAsync(model.ImageFile, environment, cancellationToken);
            if (imageUrl is null)
                return (false, "Could not save the category image.");
        }

        var category = new Category
        {
            CategoryName = model.CategoryName.Trim(),
            Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim(),
            ImageURL = imageUrl,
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

        if (model.ImageFile is not null)
        {
            if (!ProductImageStorage.IsValidImage(model.ImageFile))
                return (false, "Use JPG, PNG, WEBP, or GIF for the category image.");

            var imageUrl = await ProductImageStorage.SaveCategoryAsync(model.ImageFile, environment, cancellationToken);
            if (imageUrl is null)
                return (false, "Could not save the category image.");

            ProductImageStorage.DeleteIfLocal(category.ImageURL, environment);
            category.ImageURL = imageUrl;
        }
        else if (model.RemoveImage)
        {
            ProductImageStorage.DeleteIfLocal(category.ImageURL, environment);
            category.ImageURL = null;
        }

        category.CategoryName = model.CategoryName.Trim();
        category.Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();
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

    public async Task<AdminCouponListViewModel> GetCouponsAsync(CancellationToken cancellationToken = default)
    {
        var coupons = await couponRepository.GetAllForAdminAsync(cancellationToken);
        return new AdminCouponListViewModel
        {
            Coupons = coupons.Select(MapCouponRow).ToList()
        };
    }

    public async Task<AdminCouponFormViewModel?> GetCouponFormAsync(
        int? couponId,
        CancellationToken cancellationToken = default)
    {
        if (couponId is null)
            return new AdminCouponFormViewModel();

        var coupon = await couponRepository.GetByIdAsync(couponId.Value, cancellationToken);
        if (coupon is null)
            return null;

        return new AdminCouponFormViewModel
        {
            CouponId = coupon.CouponID,
            Code = coupon.Code,
            Description = coupon.Description,
            DiscountType = coupon.DiscountType,
            DiscountValue = coupon.DiscountValue,
            MinOrderAmount = coupon.MinOrderAmount,
            MaxUses = coupon.MaxUses,
            StartsAt = coupon.StartsAt,
            EndsAt = coupon.EndsAt,
            IsActive = coupon.IsActive,
            UsedCount = coupon.UsedCount
        };
    }

    public async Task<(bool Success, string? ErrorMessage)> CreateCouponAsync(
        AdminCouponFormViewModel model,
        CancellationToken cancellationToken = default)
    {
        var code = CouponHelper.NormalizeCode(model.Code);
        if (await couponRepository.CodeExistsAsync(code, null, cancellationToken))
            return (false, "A coupon with this code already exists.");

        var coupon = new Coupon
        {
            Code = code,
            Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim(),
            DiscountType = model.DiscountType,
            DiscountValue = model.DiscountValue,
            MinOrderAmount = model.MinOrderAmount is > 0 ? model.MinOrderAmount : null,
            MaxUses = model.MaxUses,
            UsedCount = 0,
            StartsAt = model.StartsAt?.Date,
            EndsAt = model.EndsAt?.Date,
            IsActive = model.IsActive,
            CreatedAt = DateTime.UtcNow
        };

        await couponRepository.CreateAsync(coupon, cancellationToken);
        return (true, null);
    }

    public async Task<(bool Success, string? ErrorMessage)> UpdateCouponAsync(
        AdminCouponFormViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (!model.CouponId.HasValue)
            return (false, "Coupon not found.");

        var coupon = await couponRepository.GetByIdAsync(model.CouponId.Value, cancellationToken);
        if (coupon is null)
            return (false, "Coupon not found.");

        var code = CouponHelper.NormalizeCode(model.Code);
        if (await couponRepository.CodeExistsAsync(code, coupon.CouponID, cancellationToken))
            return (false, "A coupon with this code already exists.");

        coupon.Code = code;
        coupon.Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();
        coupon.DiscountType = model.DiscountType;
        coupon.DiscountValue = model.DiscountValue;
        coupon.MinOrderAmount = model.MinOrderAmount is > 0 ? model.MinOrderAmount : null;
        coupon.MaxUses = model.MaxUses;
        coupon.StartsAt = model.StartsAt?.Date;
        coupon.EndsAt = model.EndsAt?.Date;
        coupon.IsActive = model.IsActive;

        await couponRepository.UpdateAsync(coupon, cancellationToken);
        return (true, null);
    }

    public async Task<(bool Success, string? ErrorMessage)> DeleteCouponAsync(
        int couponId,
        CancellationToken cancellationToken = default)
    {
        var coupon = await couponRepository.GetByIdAsync(couponId, cancellationToken);
        if (coupon is null)
            return (false, "Coupon not found.");

        await couponRepository.DeleteAsync(coupon, cancellationToken);
        return (true, null);
    }

    public async Task<AdminOrderListViewModel> GetOrdersAsync(
        string? status,
        string? search = null,
        CancellationToken cancellationToken = default)
    {
        var activeStatus = string.IsNullOrWhiteSpace(status) ? "All" : status.Trim();
        if (!OrderStatusTabs.Contains(activeStatus, StringComparer.OrdinalIgnoreCase))
            activeStatus = "All";
        else
            activeStatus = OrderStatusTabs.First(t => t.Equals(activeStatus, StringComparison.OrdinalIgnoreCase));

        var normalizedSearch = NormalizeSearch(search);
        var filterStatus = string.Equals(activeStatus, "All", StringComparison.OrdinalIgnoreCase)
            ? null
            : activeStatus;
        var orders = await orderRepository.GetOrdersByStatusAsync(filterStatus, normalizedSearch, cancellationToken);

        return new AdminOrderListViewModel
        {
            ActiveStatus = activeStatus,
            Search = normalizedSearch ?? string.Empty,
            StatusTabs = OrderStatusTabs,
            StatusOptions = Statuses,
            Orders = orders.Select(MapOrderRow).ToList()
        };
    }

    public async Task<AdminPaymentListViewModel> GetPaymentsAsync(
        string? search = null,
        string? status = null,
        string? method = null,
        CancellationToken cancellationToken = default)
    {
        var normalizedSearch = NormalizeSearch(search);
        var normalizedStatus = NormalizePaymentStatus(status);
        var normalizedMethod = NormalizePaymentMethod(method);

        var payments = await paymentRepository.GetAllForAdminAsync(
            normalizedSearch,
            normalizedStatus,
            normalizedMethod,
            cancellationToken);

        return new AdminPaymentListViewModel
        {
            Search = normalizedSearch ?? string.Empty,
            Status = normalizedStatus ?? string.Empty,
            Method = normalizedMethod ?? string.Empty,
            StatusOptions = PaymentStatuses,
            MethodOptions =
            [
                new AdminSelectOptionViewModel
                {
                    Value = 0,
                    Label = PaymentMethodHelper.ToDisplay(PaymentMethodType.CashOnDelivery)
                },
                new AdminSelectOptionViewModel
                {
                    Value = 1,
                    Label = PaymentMethodHelper.ToDisplay(PaymentMethodType.Esewa)
                },
                new AdminSelectOptionViewModel
                {
                    Value = 2,
                    Label = PaymentMethodHelper.ToDisplay(PaymentMethodType.Khalti)
                },
                new AdminSelectOptionViewModel
                {
                    Value = 3,
                    Label = PaymentMethodHelper.ToDisplay(PaymentMethodType.ConnectIps)
                },
                new AdminSelectOptionViewModel
                {
                    Value = 4,
                    Label = PaymentMethodHelper.ToDisplay(PaymentMethodType.Stripe)
                }
            ],
            Payments = payments.Select(MapPaymentRow).ToList()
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

    private static AdminCouponRowViewModel MapCouponRow(Coupon coupon)
    {
        var usage = coupon.MaxUses.HasValue
            ? $"{coupon.UsedCount} / {coupon.MaxUses}"
            : $"{coupon.UsedCount} / ∞";

        string validity;
        if (coupon.StartsAt is null && coupon.EndsAt is null)
            validity = "No expiry";
        else if (coupon.StartsAt is not null && coupon.EndsAt is not null)
            validity = $"{coupon.StartsAt:MMM d, yyyy} – {coupon.EndsAt:MMM d, yyyy}";
        else if (coupon.StartsAt is not null)
            validity = $"From {coupon.StartsAt:MMM d, yyyy}";
        else
            validity = $"Until {coupon.EndsAt:MMM d, yyyy}";

        return new AdminCouponRowViewModel
        {
            CouponId = coupon.CouponID,
            Code = coupon.Code,
            Description = coupon.Description ?? "—",
            DiscountLabel = CouponHelper.FormatDiscountLabel(coupon),
            MinOrderDisplay = coupon.MinOrderAmount is > 0
                ? FormatPrice(coupon.MinOrderAmount.Value)
                : "—",
            UsageDisplay = usage,
            ValidityDisplay = validity,
            IsActive = coupon.IsActive
        };
    }

    private static AdminOrderRowViewModel MapOrderRow(Order order) =>
        new()
        {
            OrderId = order.OrderID,
            OrderNumber = $"#{order.OrderID}",
            CustomerName = order.User.FullName,
            CustomerEmail = order.User.Email,
            TotalDisplay = FormatPrice(order.TotalAmount),
            Status = order.Status,
            PaymentMethod = order.Payment is null
                ? "—"
                : PaymentMethodHelper.ToDisplay(order.Payment.PaymentMethod),
            OrderDateDisplay = order.OrderDate.ToLocalTime().ToString("MMM d, yyyy"),
            ItemCount = order.OrderItems.Count
        };

    private static AdminPaymentRowViewModel MapPaymentRow(Payment payment) =>
        new()
        {
            PaymentId = payment.PaymentID,
            OrderId = payment.OrderID,
            OrderNumber = $"#{payment.OrderID}",
            CustomerName = payment.Order.User.FullName,
            CustomerEmail = payment.Order.User.Email,
            Method = PaymentMethodHelper.ToDisplay(payment.PaymentMethod),
            Status = PaymentMethodHelper.ToDisplay(payment.PaymentStatus),
            AmountDisplay = FormatPrice(payment.Amount),
            TransactionRef = string.IsNullOrWhiteSpace(payment.TransactionRef) ? "—" : payment.TransactionRef,
            PaidAtDisplay = payment.PaidAt.HasValue
                ? payment.PaidAt.Value.ToLocalTime().ToString("MMM d, yyyy")
                : "—",
            CreatedAtDisplay = payment.CreatedAt.ToLocalTime().ToString("MMM d, yyyy")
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

    private static string? NormalizeSearch(string? search) =>
        string.IsNullOrWhiteSpace(search) ? null : search.Trim();

    private static string? NormalizeRole(string? role) =>
        role?.Trim() switch
        {
            "Admin" => "Admin",
            "Member" => "Member",
            _ => null
        };

    private static string? NormalizeActiveStatus(string? status) =>
        status?.Trim().ToLowerInvariant() switch
        {
            "active" => "active",
            "inactive" => "inactive",
            _ => null
        };

    private static string? NormalizePaymentStatus(string? status)
    {
        if (string.IsNullOrWhiteSpace(status))
            return null;

        return PaymentStatuses.FirstOrDefault(s =>
            s.Equals(status.Trim(), StringComparison.OrdinalIgnoreCase));
    }

    private static string? NormalizePaymentMethod(string? method)
    {
        if (!PaymentMethodHelper.TryParse(method, out var parsed))
            return null;

        return PaymentMethodHelper.ToDisplay(parsed);
    }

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
