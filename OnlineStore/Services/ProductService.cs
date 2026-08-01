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
    private const int RelatedProductCount = 4;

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
            AvailableSizes = await productRepository.GetDistinctActiveSizesAsync(),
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

    public async Task<ProductDetailViewModel?> GetProductDetailAsync(int productId, int? userId = null)
    {
        var product = await productRepository.GetActiveProductByIdAsync(productId);
        if (product is null)
            return null;

        var reviews = await feedbackService.GetProductReviewsAsync(productId, userId);
        var reviewableOrderId = userId is int uid
            ? await feedbackService.GetReviewableOrderIdAsync(uid, productId)
            : null;
        var hasPurchased = userId is int purchaserId
            && await feedbackService.HasPurchasedProductAsync(purchaserId, productId);
        var editForm = userId is int editorId && reviewableOrderId is null
            ? await feedbackService.GetEditFormAsync(editorId, productId)
            : null;

        var related = await productRepository.GetRelatedActiveProductsAsync(
            product.ProductID,
            product.CategoryID,
            RelatedProductCount);

        return MapToDetail(
            product,
            reviews,
            reviewableOrderId,
            editForm,
            userId.HasValue,
            hasPurchased,
            related.Select(ProductMapper.ToCard).ToList());
    }

    private static ProductDetailViewModel MapToDetail(
        Product product,
        IReadOnlyList<ProductReviewViewModel> reviews,
        int? reviewableOrderId,
        ProductFeedbackSubmitViewModel? editForm,
        bool isLoggedIn,
        bool hasPurchased,
        IReadOnlyList<ProductCardViewModel> relatedProducts)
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
            .Where(size => !string.IsNullOrWhiteSpace(size))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(size => Array.IndexOf(DefaultSizeOrder, size) is var index and >= 0 ? index : int.MaxValue)
            .ThenBy(size => size)
            .ToList();

        var variants = product.ProductVariants
            .Where(v => !string.IsNullOrWhiteSpace(v.Size) && !string.IsNullOrWhiteSpace(v.Color))
            .Select(v => new ProductVariantAvailabilityViewModel
            {
                Size = v.Size,
                Color = v.Color,
                StockQuantity = v.StockQuantity
            })
            .ToList();

        ProductFeedbackSubmitViewModel? reviewForm = null;
        if (reviewableOrderId.HasValue)
        {
            reviewForm = new ProductFeedbackSubmitViewModel
            {
                OrderId = reviewableOrderId.Value,
                ProductId = product.ProductID,
                ProductName = product.ProductName,
                OrderNumber = $"#{reviewableOrderId.Value}",
                ReturnUrl = $"/Products/Detail/{product.ProductID}#reviews"
            };
        }
        else if (editForm is not null)
        {
            reviewForm = editForm;
        }

        return new ProductDetailViewModel
        {
            ProductId = product.ProductID,
            ProductName = product.ProductName,
            Price = ProductMapper.FormatPrice(product.Price),
            Description = product.Description ?? string.Empty,
            Images = ProductMapper.ToGallery(product),
            Colors = colors,
            Sizes = sizes,
            Variants = variants,
            Reviews = reviews,
            ReviewCount = reviews.Count,
            AverageRating = reviews.Count > 0 ? reviews.Average(r => r.Rating) : 0,
            IsLoggedIn = isLoggedIn,
            HasPurchased = hasPurchased,
            CanWriteReview = reviewableOrderId.HasValue,
            CanEditReview = editForm is not null,
            ReviewOrderId = reviewableOrderId,
            ReviewForm = reviewForm,
            RelatedProducts = relatedProducts
        };
    }

    public async Task<WishlistViewModel> GetWishlistProductsAsync(IReadOnlyList<int> productIds)
    {
        var products = await GetProductCardsByIdsAsync(productIds);
        return new WishlistViewModel { Products = products };
    }

    public async Task<IReadOnlyList<ProductCardViewModel>> GetProductCardsByIdsAsync(IReadOnlyList<int> productIds)
    {
        if (productIds.Count == 0)
            return [];

        var products = await productRepository.GetActiveProductsByIdsAsync(productIds);
        var byId = products.ToDictionary(p => p.ProductID);

        return productIds
            .Where(byId.ContainsKey)
            .Distinct()
            .Select(id => ProductMapper.ToCard(byId[id]))
            .ToList();
    }
}
