using OnlineStore.Helpers;
using OnlineStore.Models;
using OnlineStore.Repositories;
using OnlineStore.ViewModels;

namespace OnlineStore.Services;

public class ProductService(
    IProductRepository productRepository,
    ICategoryRepository categoryRepository,
    IFeedbackService feedbackService) : IProductService
{
    private static readonly string[] DefaultSizeOrder = ["XS", "S", "M", "L", "XL", "2X"];

    private const int PageSize = 12;

    public async Task<ProductsIndexViewModel> GetProductsIndexAsync(ProductFilterViewModel filters)
    {
        var page = Math.Max(1, filters.Page);
        var (products, totalCount) = await productRepository.GetFilteredProductsPageAsync(filters, page, PageSize);

        var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)PageSize));
        if (page > totalPages)
        {
            page = totalPages;
            (products, totalCount) = await productRepository.GetFilteredProductsPageAsync(filters, page, PageSize);
        }

        filters.Page = page;

        return new ProductsIndexViewModel
        {
            Products = products.Select(ProductMapper.ToListItem).ToList(),
            CategoryFilters = await categoryRepository.GetCategoryFiltersAsync(),
            Filters = filters,
            FilterCounts = await productRepository.GetAvailabilityCountsAsync(),
            Pagination = new PaginationViewModel
            {
                CurrentPage = page,
                PageSize = PageSize,
                TotalCount = totalCount,
                TotalPages = totalCount == 0 ? 0 : totalPages
            }
        };
    }

    public async Task<ProductDetailViewModel?> GetProductDetailAsync(int productId)
    {
        var product = await productRepository.GetActiveProductByIdAsync(productId);
        if (product is null)
            return null;

        var reviews = await feedbackService.GetProductReviewsAsync(productId);
        return MapToDetail(product, reviews);
    }

    private static ProductDetailViewModel MapToDetail(Product product, IReadOnlyList<ProductReviewViewModel> reviews)
    {
        var colors = product.ProductVariants
            .Select(v => v.Color)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Select(name => new ProductColorOptionViewModel
            {
                Name = name,
                Hex = ColorHelper.ToHex(name)
            })
            .ToList();

        var sizes = product.ProductVariants
            .Select(v => v.Size)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(size => Array.IndexOf(DefaultSizeOrder, size) is var index and >= 0 ? index : int.MaxValue)
            .ThenBy(size => size)
            .ToList();

        return new ProductDetailViewModel
        {
            ProductId = product.ProductID,
            ProductName = product.ProductName,
            Price = ProductMapper.FormatPrice(product.Price),
            Description = product.Description ?? string.Empty,
            Images = ProductMapper.ToGallery(product),
            Colors = colors,
            Sizes = sizes.Count > 0 ? sizes : DefaultSizeOrder,
            Reviews = reviews,
            ReviewCount = reviews.Count,
            AverageRating = reviews.Count > 0 ? reviews.Average(r => r.Rating) : 0
        };
    }

    public async Task<WishlistViewModel> GetWishlistProductsAsync(IReadOnlyList<int> productIds)
    {
        if (productIds.Count == 0)
            return new WishlistViewModel();

        var products = await productRepository.GetActiveProductsByIdsAsync(productIds);
        var byId = products.ToDictionary(p => p.ProductID);

        var ordered = productIds
            .Where(byId.ContainsKey)
            .Distinct()
            .Select(id => ProductMapper.ToCard(byId[id]))
            .ToList();

        return new WishlistViewModel { Products = ordered };
    }
}
