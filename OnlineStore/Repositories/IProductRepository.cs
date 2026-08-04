using OnlineStore.Models;
using OnlineStore.ViewModels;

namespace OnlineStore.Repositories;

public interface IProductRepository
{
    Task<IReadOnlyList<Product>> GetActiveProductsAsync();
    Task<(IReadOnlyList<Product> Products, int TotalCount)> GetFilteredProductsPageAsync(
        ProductFilterViewModel filters,
        int page,
        int pageSize);
    Task<IReadOnlyList<Product>> GetFeaturedProductsAsync(int count);
    Task<IReadOnlyList<Product>> GetPopularProductsAsync(int count);
    Task<Product?> GetActiveProductByIdAsync(int productId);
    Task<IReadOnlyList<Product>> GetActiveProductsByIdsAsync(IReadOnlyList<int> productIds);
    Task<IReadOnlyList<Product>> GetRelatedActiveProductsAsync(
        int productId,
        int categoryId,
        int count);
    Task<ProductFilterCountsViewModel> GetAvailabilityCountsAsync();
    Task<IReadOnlyList<string>> GetDistinctActiveSizesAsync();
    Task<IReadOnlyList<Product>> GetAllForAdminAsync(
        string? search = null,
        string? status = null,
        CancellationToken cancellationToken = default);
    Task<Product?> GetByIdForAdminAsync(int productId, CancellationToken cancellationToken = default);
    Task<Product> CreateAsync(Product product, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(Product product, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int productId, CancellationToken cancellationToken = default);
    Task<int> CountAsync(CancellationToken cancellationToken = default);
    Task<int> CountLowStockVariantsAsync(int threshold, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ProductVariant>> GetLowStockVariantsAsync(
        int threshold,
        int take,
        CancellationToken cancellationToken = default);
    Task<ProductVariant?> GetVariantByIdAsync(int variantId, CancellationToken cancellationToken = default);
    Task<ProductVariant?> GetVariantByOptionsAsync(int productId, string size, string color, CancellationToken cancellationToken = default);
}
