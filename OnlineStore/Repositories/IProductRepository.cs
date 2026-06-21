using OnlineStore.Models;
using OnlineStore.ViewModels;

namespace OnlineStore.Repositories;

public interface IProductRepository
{
    Task<IReadOnlyList<Product>> GetActiveProductsAsync();
    Task<IReadOnlyList<Product>> GetFilteredProductsAsync(ProductFilterViewModel filters);
    Task<IReadOnlyList<Product>> GetFeaturedProductsAsync(int count);
    Task<Product?> GetActiveProductByIdAsync(int productId);
    Task<ProductFilterCountsViewModel> GetAvailabilityCountsAsync();
}
