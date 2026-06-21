using OnlineStore.Models;
using OnlineStore.ViewModels;

namespace OnlineStore.Services;

internal static class ProductMapper
{
    public static ProductCardViewModel ToCard(Product product) =>
        new()
        {
            ProductId = product.ProductID,
            Category = product.Category.CategoryName,
            ProductName = product.ProductName,
            Price = FormatPrice(product.Price),
            ImageUrl = product.ImageURL ?? string.Empty,
            ImageAlt = $"{product.ProductName} product image"
        };

    public static ProductListItemViewModel ToListItem(Product product)
    {
        var colors = product.ProductVariants
            .Select(v => v.Color)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        var firstColor = colors.FirstOrDefault() ?? "Black";

        return new ProductListItemViewModel
        {
            ProductId = product.ProductID,
            Category = product.Category.CategoryName,
            ProductName = product.ProductName,
            Price = FormatPrice(product.Price),
            ImageUrl = product.ImageURL ?? string.Empty,
            ImageAlt = $"{product.ProductName} product image",
            ColorHex = Helpers.ColorHelper.ToHex(firstColor),
            AdditionalColors = Math.Max(0, colors.Count - 1)
        };
    }

    public static string FormatPrice(decimal price) => $"$ {price:0}";
}
