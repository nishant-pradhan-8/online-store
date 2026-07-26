using OnlineStore.Helpers;
using OnlineStore.Models;
using OnlineStore.Repositories;
using OnlineStore.ViewModels;

namespace OnlineStore.Services;

public class CartService(
    ICartRepository cartRepository,
    IProductRepository productRepository) : ICartService
{
    public const decimal ShippingCost = 10m;

    public async Task<CartIndexViewModel> GetCartAsync(int userId, CancellationToken cancellationToken = default)
    {
        var items = await cartRepository.GetByUserIdAsync(userId, cancellationToken);
        var mapped = items.Select(MapItem).ToList();
        var subtotal = mapped.Sum(i => i.UnitPrice * i.Quantity);
        var total = subtotal + (mapped.Count > 0 ? ShippingCost : 0m);

        return new CartIndexViewModel
        {
            Items = mapped,
            Shipping = mapped.Count > 0 ? ShippingCost : 0m,
            Subtotal = subtotal,
            Total = total,
            SubtotalDisplay = ProductMapper.FormatPrice(subtotal),
            ShippingDisplay = ProductMapper.FormatPrice(mapped.Count > 0 ? ShippingCost : 0m),
            TotalDisplay = ProductMapper.FormatPrice(total)
        };
    }

    public async Task<(bool Success, string? ErrorMessage)> AddAsync(
        int userId,
        CartAddViewModel model,
        CancellationToken cancellationToken = default)
    {
        var variant = await productRepository.GetVariantByOptionsAsync(
            model.ProductId,
            model.Size.Trim(),
            model.Color.Trim(),
            cancellationToken);

        if (variant is null)
            return (false, "Selected size and color combination is not available.");

        if (variant.StockQuantity < model.Quantity)
            return (false, "Not enough stock available for this item.");

        var existing = await cartRepository.GetByUserAndVariantAsync(userId, variant.VariantID, cancellationToken);
        if (existing is not null)
        {
            var newQuantity = existing.Quantity + model.Quantity;
            if (variant.StockQuantity < newQuantity)
                return (false, "Not enough stock available for this item.");

            existing.Quantity = newQuantity;
            await cartRepository.UpdateAsync(existing, cancellationToken);
            return (true, null);
        }

        await cartRepository.AddAsync(new Cart
        {
            UserID = userId,
            VariantID = variant.VariantID,
            Quantity = model.Quantity,
            AddedAt = DateTime.UtcNow
        }, cancellationToken);

        return (true, null);
    }

    public async Task<(bool Success, string? ErrorMessage)> UpdateAsync(
        int userId,
        CartUpdateViewModel model,
        CancellationToken cancellationToken = default)
    {
        var item = await cartRepository.GetByIdForUserAsync(model.CartItemId, userId, cancellationToken);
        if (item is null)
            return (false, "Cart item not found.");

        if (item.ProductVariant.StockQuantity < model.Quantity)
            return (false, "Not enough stock available for this item.");

        item.Quantity = model.Quantity;
        await cartRepository.UpdateAsync(item, cancellationToken);
        return (true, null);
    }

    public async Task<(bool Success, string? ErrorMessage)> RemoveAsync(
        int userId,
        int cartItemId,
        CancellationToken cancellationToken = default)
    {
        var removed = await cartRepository.RemoveAsync(cartItemId, userId, cancellationToken);
        return removed ? (true, null) : (false, "Cart item not found.");
    }

    public Task<int> GetItemCountAsync(int userId, CancellationToken cancellationToken = default) =>
        cartRepository.CountItemsAsync(userId, cancellationToken);

    internal static CartItemViewModel MapItem(Cart cart)
    {
        var product = cart.ProductVariant.Product;
        return new CartItemViewModel
        {
            CartItemId = cart.CartID,
            ProductId = product.ProductID,
            Category = product.Category?.CategoryName ?? string.Empty,
            ProductName = product.ProductName,
            PriceDisplay = ProductMapper.FormatPrice(product.Price),
            UnitPrice = product.Price,
            ImageUrl = product.ImageURL ?? "/images/placeholder.jpg",
            ImageAlt = $"{product.ProductName} product image",
            Size = cart.ProductVariant.Size,
            ColorHex = ColorHelper.ToHex(cart.ProductVariant.Color),
            ColorName = cart.ProductVariant.Color,
            Quantity = cart.Quantity
        };
    }
}
