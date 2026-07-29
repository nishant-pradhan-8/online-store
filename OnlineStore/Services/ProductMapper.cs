using OnlineStore.Helpers;
using OnlineStore.Models;
using OnlineStore.ViewModels;

namespace OnlineStore.Services;

internal static class ProductMapper
{
    public static ProductCardViewModel ToCard(Product product)
    {
        var variant = GetDefaultVariant(product);

        return new ProductCardViewModel
        {
            ProductId = product.ProductID,
            Category = product.Category.CategoryName,
            ProductName = product.ProductName,
            Price = FormatPrice(product.Price),
            ImageUrl = ResolveCoverImage(product),
            ImageAlt = $"{product.ProductName} product image",
            DefaultSize = variant?.Size ?? string.Empty,
            DefaultColor = variant?.Color ?? string.Empty,
            CanAddToCart = variant is not null
        };
    }

    public static ProductListItemViewModel ToListItem(Product product)
    {
        var colors = product.ProductVariants
            .Select(v => v.Color)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        var firstColor = colors.FirstOrDefault() ?? "Black";
        var variant = GetDefaultVariant(product);

        return new ProductListItemViewModel
        {
            ProductId = product.ProductID,
            Category = product.Category.CategoryName,
            ProductName = product.ProductName,
            Price = FormatPrice(product.Price),
            ImageUrl = ResolveCoverImage(product),
            ImageAlt = $"{product.ProductName} product image",
            ColorHex = ColorHelper.ToHex(firstColor),
            AdditionalColors = Math.Max(0, colors.Count - 1),
            DefaultSize = variant?.Size ?? string.Empty,
            DefaultColor = variant?.Color ?? string.Empty,
            CanAddToCart = variant is not null
        };
    }

    public static IReadOnlyList<ProductImageViewModel> ToGallery(Product product)
    {
        var images = product.ProductImages
            .OrderByDescending(i => i.IsPrimary)
            .ThenBy(i => i.SortOrder)
            .ThenBy(i => i.ProductImageID)
            .Select((image, index) => new ProductImageViewModel
            {
                ImageUrl = image.ImageURL,
                ImageAlt = string.IsNullOrWhiteSpace(image.Color)
                    ? $"{product.ProductName} image {index + 1}"
                    : $"{product.ProductName} {image.Color} image {index + 1}",
                Color = string.IsNullOrWhiteSpace(image.Color) ? null : image.Color.Trim()
            })
            .ToList();

        if (images.Count > 0)
            return images;

        return
        [
            new ProductImageViewModel
            {
                ImageUrl = ResolveCoverImage(product),
                ImageAlt = $"{product.ProductName} front view",
                Color = null
            }
        ];
    }

    public static string FormatPrice(decimal price) => $"$ {price:0}";

    public static string ResolveCoverImage(Product product)
    {
        var primary = product.ProductImages?
            .OrderByDescending(i => i.IsPrimary)
            .ThenBy(i => i.SortOrder)
            .Select(i => i.ImageURL)
            .FirstOrDefault();

        if (!string.IsNullOrWhiteSpace(primary))
            return primary;

        if (!string.IsNullOrWhiteSpace(product.ImageURL))
            return product.ImageURL;

        return ProductImageStorage.PlaceholderPath;
    }

    private static ProductVariant? GetDefaultVariant(Product product) =>
        product.ProductVariants
            .OrderByDescending(v => v.StockQuantity > 0)
            .ThenBy(v => v.VariantID)
            .FirstOrDefault(v => v.StockQuantity > 0)
        ?? product.ProductVariants.OrderBy(v => v.VariantID).FirstOrDefault();
}
