using Microsoft.EntityFrameworkCore;
using OnlineStore.Data;
using OnlineStore.Models;
using OnlineStore.ViewModels;

namespace OnlineStore.Repositories;

public class ProductRepository(OnlineStoreDbContext context) : IProductRepository
{
    public async Task<IReadOnlyList<Product>> GetActiveProductsAsync() =>
        await BuildProductQuery()
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();

    public async Task<(IReadOnlyList<Product> Products, int TotalCount)> GetFilteredProductsPageAsync(
        ProductFilterViewModel filters,
        int page,
        int pageSize)
    {
        var query = ApplyProductFilters(BuildProductQuery(), filters);

        var totalCount = await query.CountAsync();
        var products = await query
            .OrderByDescending(p => p.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (products, totalCount);
    }

    private static IQueryable<Product> ApplyProductFilters(IQueryable<Product> query, ProductFilterViewModel filters)
    {
        if (!string.IsNullOrWhiteSpace(filters.Search))
        {
            var term = filters.Search.Trim();
            query = query.Where(p =>
                p.ProductName.Contains(term) ||
                (p.Description != null && p.Description.Contains(term)) ||
                p.Category.CategoryName.Contains(term));
        }

        if (filters.Category.Count > 0)
        {
            query = query.Where(p =>
                filters.Category.Contains(p.CategoryID) ||
                (p.Category.ParentCategoryID != null &&
                 filters.Category.Contains(p.Category.ParentCategoryID.Value)));
        }

        if (filters.Size.Count > 0)
            query = query.Where(p => p.ProductVariants.Any(v => filters.Size.Contains(v.Size)));

        if (filters.Color.Count > 0)
            query = query.Where(p => p.ProductVariants.Any(v => filters.Color.Contains(v.Color)));

        if (filters.Price.Count > 0)
        {
            query = query.Where(p =>
                (filters.Price.Contains("0-50") && p.Price < 50m) ||
                (filters.Price.Contains("50-100") && p.Price >= 50m && p.Price < 100m) ||
                (filters.Price.Contains("100-200") && p.Price >= 100m && p.Price <= 200m) ||
                (filters.Price.Contains("200+") && p.Price > 200m));
        }

        if (filters.Availability.Count == 1)
        {
            if (filters.Availability.Contains("in-stock"))
            {
                query = query.Where(p => p.ProductVariants.Any(v => v.StockQuantity > 0));
            }
            else if (filters.Availability.Contains("out-of-stock"))
            {
                query = query.Where(p => p.ProductVariants.All(v => v.StockQuantity <= 0));
            }
        }

        return query;
    }

    public async Task<IReadOnlyList<Product>> GetFeaturedProductsAsync(int count)
    {
        var products = await BuildProductQuery()
            .Include(p => p.Category)
                .ThenInclude(c => c.ParentCategory)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();

        var groupedQueues = products
            .GroupBy(p => p.Category.ParentCategoryID ?? p.CategoryID)
            .Select(group => new Queue<Product>(
                group.OrderByDescending(p => p.CreatedAt).ToList()))
            .ToList();

        var featured = new List<Product>();

        while (featured.Count < count && groupedQueues.Any(queue => queue.Count > 0))
        {
            foreach (var queue in groupedQueues)
            {
                if (featured.Count >= count || queue.Count == 0)
                    continue;

                featured.Add(queue.Dequeue());
            }
        }

        return featured;
    }

    public async Task<IReadOnlyList<Product>> GetPopularProductsAsync(int count)
    {
        var topProductIds = await context.OrderItems
            .AsNoTracking()
            .Where(oi => oi.Order.Status != "Cancelled"
                && oi.ProductVariant.Product.IsActive)
            .GroupBy(oi => oi.ProductVariant.ProductID)
            .Select(g => new
            {
                ProductId = g.Key,
                QuantitySold = g.Sum(x => x.Quantity)
            })
            .OrderByDescending(x => x.QuantitySold)
            .Take(count)
            .Select(x => x.ProductId)
            .ToListAsync();

        if (topProductIds.Count == 0)
            return await GetFeaturedProductsAsync(count);

        var products = await BuildProductQuery()
            .Include(p => p.Category)
                .ThenInclude(c => c.ParentCategory)
            .Where(p => topProductIds.Contains(p.ProductID))
            .ToListAsync();

        var byId = products.ToDictionary(p => p.ProductID);
        var ordered = topProductIds
            .Where(byId.ContainsKey)
            .Select(id => byId[id])
            .ToList();

        if (ordered.Count >= count)
            return ordered;

        var fillers = await GetFeaturedProductsAsync(count);
        foreach (var product in fillers)
        {
            if (ordered.Count >= count)
                break;
            if (ordered.Any(p => p.ProductID == product.ProductID))
                continue;
            ordered.Add(product);
        }

        return ordered;
    }

    public Task<Product?> GetActiveProductByIdAsync(int productId) =>
        BuildProductQuery()
            .Where(p => p.ProductID == productId)
            .FirstOrDefaultAsync();

    public async Task<IReadOnlyList<Product>> GetActiveProductsByIdsAsync(IReadOnlyList<int> productIds)
    {
        if (productIds.Count == 0)
            return [];

        var uniqueIds = productIds.Distinct().ToList();
        return await BuildProductQuery()
            .Where(p => uniqueIds.Contains(p.ProductID))
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Product>> GetRelatedActiveProductsAsync(
        int productId,
        int categoryId,
        int count)
    {
        if (count <= 0)
            return [];

        return await BuildProductQuery()
            .Where(p => p.CategoryID == categoryId && p.ProductID != productId)
            .OrderByDescending(p => p.CreatedAt)
            .Take(count)
            .ToListAsync();
    }

    public async Task<ProductFilterCountsViewModel> GetAvailabilityCountsAsync()
    {
        var products = await context.Products
            .AsNoTracking()
            .Where(p => p.IsActive)
            .Include(p => p.ProductVariants)
            .ToListAsync();

        return new ProductFilterCountsViewModel
        {
            InStockCount = products.Count(p => p.ProductVariants.Any(v => v.StockQuantity > 0)),
            OutOfStockCount = products.Count(p => p.ProductVariants.All(v => v.StockQuantity <= 0))
        };
    }

    public async Task<IReadOnlyList<string>> GetDistinctActiveSizesAsync()
    {
        var sizes = await context.ProductVariants
            .AsNoTracking()
            .Where(v => v.Product.IsActive && !string.IsNullOrWhiteSpace(v.Size))
            .Select(v => v.Size)
            .Distinct()
            .ToListAsync();

        return sizes
            .OrderBy(size => SizeSortIndex(size))
            .ThenBy(size => size, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    private static int SizeSortIndex(string size)
    {
        string[] preferredOrder = ["XS", "S", "M", "L", "XL", "2X", "XXL"];
        var index = Array.FindIndex(preferredOrder, s =>
            string.Equals(s, size, StringComparison.OrdinalIgnoreCase));
        return index >= 0 ? index : int.MaxValue;
    }

    private IQueryable<Product> BuildProductQuery() =>
        context.Products
            .AsNoTracking()
            .Where(p => p.IsActive)
            .Include(p => p.Category)
            .Include(p => p.ProductVariants)
            .Include(p => p.ProductImages);

    public async Task<IReadOnlyList<Product>> GetAllForAdminAsync(
        string? search = null,
        string? status = null,
        CancellationToken cancellationToken = default)
    {
        var query = context.Products
            .AsNoTracking()
            .Include(p => p.Category)
                .ThenInclude(c => c.ParentCategory)
            .Include(p => p.ProductVariants)
            .Include(p => p.ProductImages)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(p => p.ProductName.Contains(term));
        }

        if (string.Equals(status, "active", StringComparison.OrdinalIgnoreCase))
            query = query.Where(p => p.IsActive);
        else if (string.Equals(status, "inactive", StringComparison.OrdinalIgnoreCase))
            query = query.Where(p => !p.IsActive);

        return await query
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public Task<Product?> GetByIdForAdminAsync(int productId, CancellationToken cancellationToken = default) =>
        context.Products
            .Include(p => p.Category)
            .Include(p => p.ProductVariants)
                .ThenInclude(v => v.OrderItems)
            .Include(p => p.ProductVariants)
                .ThenInclude(v => v.CartItems)
            .Include(p => p.ProductImages)
            .FirstOrDefaultAsync(p => p.ProductID == productId, cancellationToken);

    public async Task<Product> CreateAsync(Product product, CancellationToken cancellationToken = default)
    {
        context.Products.Add(product);
        await context.SaveChangesAsync(cancellationToken);
        return product;
    }

    public async Task<bool> UpdateAsync(Product product, CancellationToken cancellationToken = default)
    {
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(int productId, CancellationToken cancellationToken = default)
    {
        var product = await context.Products.FirstOrDefaultAsync(p => p.ProductID == productId, cancellationToken);
        if (product is null)
            return false;

        product.IsActive = false;
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public Task<int> CountAsync(CancellationToken cancellationToken = default) =>
        context.Products.AsNoTracking().CountAsync(p => p.IsActive, cancellationToken);

    public Task<int> CountLowStockVariantsAsync(int threshold, CancellationToken cancellationToken = default) =>
        context.ProductVariants
            .AsNoTracking()
            .CountAsync(
                v => v.Product.IsActive && v.StockQuantity > 0 && v.StockQuantity <= threshold,
                cancellationToken);

    public async Task<IReadOnlyList<ProductVariant>> GetLowStockVariantsAsync(
        int threshold,
        int take,
        CancellationToken cancellationToken = default) =>
        await context.ProductVariants
            .AsNoTracking()
            .Include(v => v.Product)
            .Where(v => v.Product.IsActive && v.StockQuantity > 0 && v.StockQuantity <= threshold)
            .OrderBy(v => v.StockQuantity)
            .ThenBy(v => v.Product.ProductName)
            .ThenBy(v => v.Size)
            .ThenBy(v => v.Color)
            .Take(take)
            .ToListAsync(cancellationToken);

    public Task<ProductVariant?> GetVariantByIdAsync(int variantId, CancellationToken cancellationToken = default) =>
        context.ProductVariants
            .Include(v => v.Product)
            .FirstOrDefaultAsync(v => v.VariantID == variantId, cancellationToken);

    public Task<ProductVariant?> GetVariantByOptionsAsync(
        int productId,
        string size,
        string color,
        CancellationToken cancellationToken = default) =>
        context.ProductVariants
            .Include(v => v.Product)
            .FirstOrDefaultAsync(
                v => v.ProductID == productId
                    && v.Size == size
                    && v.Color == color
                    && v.Product.IsActive,
                cancellationToken);
}
