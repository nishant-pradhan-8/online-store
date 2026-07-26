using Microsoft.EntityFrameworkCore;
using OnlineStore.Data;
using OnlineStore.Models;

namespace OnlineStore.Repositories;

public class CartRepository(OnlineStoreDbContext context) : ICartRepository
{
    public async Task<IReadOnlyList<Cart>> GetByUserIdAsync(int userId, CancellationToken cancellationToken = default) =>
        await context.CartItems
            .AsNoTracking()
            .Include(c => c.ProductVariant)
                .ThenInclude(v => v.Product)
                    .ThenInclude(p => p.Category)
            .Include(c => c.ProductVariant)
                .ThenInclude(v => v.Product)
                    .ThenInclude(p => p.ProductImages)
            .Where(c => c.UserID == userId)
            .OrderByDescending(c => c.AddedAt)
            .ToListAsync(cancellationToken);

    public Task<Cart?> GetByIdForUserAsync(int cartId, int userId, CancellationToken cancellationToken = default) =>
        context.CartItems
            .Include(c => c.ProductVariant)
                .ThenInclude(v => v.Product)
            .FirstOrDefaultAsync(c => c.CartID == cartId && c.UserID == userId, cancellationToken);

    public Task<Cart?> GetByUserAndVariantAsync(int userId, int variantId, CancellationToken cancellationToken = default) =>
        context.CartItems
            .FirstOrDefaultAsync(c => c.UserID == userId && c.VariantID == variantId, cancellationToken);

    public async Task<Cart> AddAsync(Cart cart, CancellationToken cancellationToken = default)
    {
        context.CartItems.Add(cart);
        await context.SaveChangesAsync(cancellationToken);
        return cart;
    }

    public async Task UpdateAsync(Cart cart, CancellationToken cancellationToken = default) =>
        await context.SaveChangesAsync(cancellationToken);

    public async Task<bool> RemoveAsync(int cartId, int userId, CancellationToken cancellationToken = default)
    {
        var item = await context.CartItems
            .FirstOrDefaultAsync(c => c.CartID == cartId && c.UserID == userId, cancellationToken);

        if (item is null)
            return false;

        context.CartItems.Remove(item);
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task ClearByUserIdAsync(int userId, CancellationToken cancellationToken = default)
    {
        var items = await context.CartItems
            .Where(c => c.UserID == userId)
            .ToListAsync(cancellationToken);

        if (items.Count == 0)
            return;

        context.CartItems.RemoveRange(items);
        await context.SaveChangesAsync(cancellationToken);
    }

    public Task<int> CountItemsAsync(int userId, CancellationToken cancellationToken = default) =>
        context.CartItems
            .AsNoTracking()
            .Where(c => c.UserID == userId)
            .SumAsync(c => (int?)c.Quantity ?? 0, cancellationToken);
}
