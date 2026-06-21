using OnlineStore.Helpers;
using OnlineStore.Models;
using OnlineStore.Repositories;
using OnlineStore.ViewModels;

namespace OnlineStore.Services;

public class ProductService(
    IProductRepository productRepository,
    ICategoryRepository categoryRepository) : IProductService
{
    private static readonly string[] DefaultSizeOrder = ["XS", "S", "M", "L", "XL", "2X"];

    public async Task<ProductsIndexViewModel> GetProductsIndexAsync(ProductFilterViewModel filters)
    {
        var products = await productRepository.GetFilteredProductsAsync(filters);

        return new ProductsIndexViewModel
        {
            Products = products.Select(ProductMapper.ToListItem).ToList(),
            CategoryFilters = await categoryRepository.GetCategoryFiltersAsync(),
            Filters = filters,
            FilterCounts = await productRepository.GetAvailabilityCountsAsync()
        };
    }

    public async Task<ProductDetailViewModel?> GetProductDetailAsync(int productId)
    {
        var product = await productRepository.GetActiveProductByIdAsync(productId);
        return product is null ? null : MapToDetail(product);
    }

    private static ProductDetailViewModel MapToDetail(Product product)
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

        var imageUrl = product.ImageURL ?? string.Empty;

        return new ProductDetailViewModel
        {
            ProductId = product.ProductID,
            ProductName = product.ProductName,
            Price = ProductMapper.FormatPrice(product.Price),
            Description = product.Description ?? string.Empty,
            Images =
            [
                new ProductImageViewModel
                {
                    ImageUrl = imageUrl,
                    ImageAlt = $"{product.ProductName} front view"
                }
            ],
            Colors = colors,
            Sizes = sizes.Count > 0 ? sizes : DefaultSizeOrder
        };
    }
}
