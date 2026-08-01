using OnlineStore.ViewModels;

namespace OnlineStore.Services;

public interface IProductService
{
    Task<ProductsIndexViewModel> GetProductsIndexAsync(ProductFilterViewModel filters);
    Task<ProductDetailViewModel?> GetProductDetailAsync(int productId, int? userId = null);
    Task<WishlistViewModel> GetWishlistProductsAsync(IReadOnlyList<int> productIds);
    Task<IReadOnlyList<ProductCardViewModel>> GetProductCardsByIdsAsync(IReadOnlyList<int> productIds);
}
