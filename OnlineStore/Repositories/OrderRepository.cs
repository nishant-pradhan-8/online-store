using Microsoft.EntityFrameworkCore;
using OnlineStore.Data;
using OnlineStore.Models;

namespace OnlineStore.Repositories;

public class OrderRepository(OnlineStoreDbContext context) : IOrderRepository
{
    private static readonly HashSet<string> RevenueExcludedStatuses = new(StringComparer.OrdinalIgnoreCase) { "Cancelled" };

    public Task<decimal> GetTotalRevenueAsync(CancellationToken cancellationToken = default) =>
        context.Orders
            .AsNoTracking()
            .Where(o => !RevenueExcludedStatuses.Contains(o.Status))
            .SumAsync(o => o.TotalAmount, cancellationToken);

    public Task<int> GetTotalOrderCountAsync(CancellationToken cancellationToken = default) =>
        context.Orders.AsNoTracking().CountAsync(cancellationToken);

    public Task<int> GetPendingOrderCountAsync(CancellationToken cancellationToken = default) =>
        context.Orders
            .AsNoTracking()
            .CountAsync(o => o.Status == "Pending", cancellationToken);

    public async Task<IReadOnlyDictionary<DateTime, decimal>> GetDailyRevenueAsync(
        DateTime startDate,
        DateTime endDate,
        CancellationToken cancellationToken = default)
    {
        var rows = await context.Orders
            .AsNoTracking()
            .Where(o =>
                o.OrderDate.Date >= startDate.Date &&
                o.OrderDate.Date <= endDate.Date &&
                !RevenueExcludedStatuses.Contains(o.Status))
            .GroupBy(o => o.OrderDate.Date)
            .Select(g => new { Date = g.Key, Revenue = g.Sum(o => o.TotalAmount) })
            .ToListAsync(cancellationToken);

        return rows.ToDictionary(r => r.Date, r => r.Revenue);
    }

    public async Task<IReadOnlyDictionary<int, decimal>> GetMonthlyRevenueAsync(
        DateTime startDate,
        DateTime endDate,
        CancellationToken cancellationToken = default)
    {
        var rows = await context.Orders
            .AsNoTracking()
            .Where(o =>
                o.OrderDate.Date >= startDate.Date &&
                o.OrderDate.Date <= endDate.Date &&
                !RevenueExcludedStatuses.Contains(o.Status))
            .GroupBy(o => o.OrderDate.Month)
            .Select(g => new { Month = g.Key, Revenue = g.Sum(o => o.TotalAmount) })
            .ToListAsync(cancellationToken);

        return rows.ToDictionary(r => r.Month, r => r.Revenue);
    }

    public async Task<IReadOnlyDictionary<string, int>> GetOrderCountsByStatusAsync(
        IReadOnlyList<string> statuses,
        CancellationToken cancellationToken = default)
    {
        var counts = await context.Orders
            .AsNoTracking()
            .GroupBy(o => o.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);

        return statuses.ToDictionary(
            status => status,
            status => counts.FirstOrDefault(c => c.Status == status)?.Count ?? 0);
    }

    public async Task<IReadOnlyList<(string ProductName, int QuantitySold)>> GetTopProductsByQuantityAsync(
        int count,
        CancellationToken cancellationToken = default)
    {
        var rows = await context.OrderItems
            .AsNoTracking()
            .Where(oi => !RevenueExcludedStatuses.Contains(oi.Order.Status))
            .GroupBy(oi => oi.ProductVariant.Product.ProductName)
            .Select(g => new
            {
                ProductName = g.Key,
                QuantitySold = g.Sum(x => x.Quantity)
            })
            .OrderByDescending(x => x.QuantitySold)
            .Take(count)
            .ToListAsync(cancellationToken);

        return rows.Select(r => (r.ProductName, r.QuantitySold)).ToList();
    }

    public async Task<IReadOnlyList<(string CategoryName, decimal Revenue)>> GetRevenueByTopLevelCategoryAsync(
        CancellationToken cancellationToken = default)
    {
        var rows = await context.OrderItems
            .AsNoTracking()
            .Where(oi => !RevenueExcludedStatuses.Contains(oi.Order.Status))
            .Select(oi => new
            {
                Revenue = oi.Quantity * oi.UnitPrice,
                TopLevelCategoryName = oi.ProductVariant.Product.Category.ParentCategory != null
                    ? oi.ProductVariant.Product.Category.ParentCategory.CategoryName
                    : oi.ProductVariant.Product.Category.CategoryName
            })
            .GroupBy(x => x.TopLevelCategoryName)
            .Select(g => new
            {
                CategoryName = g.Key,
                Revenue = g.Sum(x => x.Revenue)
            })
            .OrderBy(x => x.CategoryName)
            .ToListAsync(cancellationToken);

        return rows.Select(r => (r.CategoryName, r.Revenue)).ToList();
    }

    public async Task<IReadOnlyList<Order>> GetRecentOrdersAsync(int count, CancellationToken cancellationToken = default) =>
        await context.Orders
            .AsNoTracking()
            .Include(o => o.User)
            .OrderByDescending(o => o.OrderDate)
            .ThenByDescending(o => o.OrderID)
            .Take(count)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Order>> GetOrdersByStatusAsync(
        string? status,
        string? search = null,
        CancellationToken cancellationToken = default)
    {
        var query = context.Orders
            .AsNoTracking()
            .Include(o => o.User)
            .Include(o => o.Payment)
            .Include(o => o.OrderItems)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(status)
            && !string.Equals(status, "All", StringComparison.OrdinalIgnoreCase))
        {
            query = query.Where(o => o.Status == status);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            var digits = term.TrimStart('#');
            query = query.Where(o =>
                o.User.FullName.Contains(term) ||
                o.User.Email.Contains(term) ||
                o.OrderID.ToString().Contains(digits));
        }

        return await query
            .OrderByDescending(o => o.OrderDate)
            .ThenByDescending(o => o.OrderID)
            .ToListAsync(cancellationToken);
    }

    public Task<Order?> GetByIdAsync(int orderId, CancellationToken cancellationToken = default) =>
        context.Orders
            .Include(o => o.Payment)
            .FirstOrDefaultAsync(o => o.OrderID == orderId, cancellationToken);

    public Task<Order?> GetByIdForUserAsync(int orderId, int userId, CancellationToken cancellationToken = default) =>
        context.Orders
            .AsNoTracking()
            .Include(o => o.User)
            .Include(o => o.Payment)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.ProductVariant)
                    .ThenInclude(v => v.Product)
                        .ThenInclude(p => p.ProductImages)
            .FirstOrDefaultAsync(o => o.OrderID == orderId && o.UserID == userId, cancellationToken);

    public async Task<IReadOnlyList<Order>> GetByUserIdAsync(int userId, CancellationToken cancellationToken = default) =>
        await context.Orders
            .AsNoTracking()
            .Include(o => o.Payment)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.ProductVariant)
                    .ThenInclude(v => v.Product)
                        .ThenInclude(p => p.ProductImages)
            .Where(o => o.UserID == userId)
            .OrderByDescending(o => o.OrderDate)
            .ThenByDescending(o => o.OrderID)
            .ToListAsync(cancellationToken);

    public async Task<Order> PlaceOrderAsync(Order order, int? couponId = null, CancellationToken cancellationToken = default)
    {
        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            foreach (var item in order.OrderItems)
            {
                var variant = await context.ProductVariants
                    .FirstOrDefaultAsync(v => v.VariantID == item.VariantID, cancellationToken)
                    ?? throw new InvalidOperationException($"Variant {item.VariantID} was not found.");

                if (variant.StockQuantity < item.Quantity)
                    throw new InvalidOperationException($"Insufficient stock for SKU {variant.SKU}.");

                variant.StockQuantity -= item.Quantity;
            }

            if (couponId is int id)
            {
                var coupon = await context.Coupons.FirstOrDefaultAsync(c => c.CouponID == id, cancellationToken)
                    ?? throw new InvalidOperationException("Coupon was not found.");

                if (coupon.MaxUses.HasValue && coupon.UsedCount >= coupon.MaxUses.Value)
                    throw new InvalidOperationException("This coupon has reached its usage limit.");

                coupon.UsedCount += 1;
            }

            context.Orders.Add(order);

            var cartItems = await context.CartItems
                .Where(c => c.UserID == order.UserID)
                .ToListAsync(cancellationToken);

            context.CartItems.RemoveRange(cartItems);

            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return order;
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<bool> UpdateStatusAsync(int orderId, string status, CancellationToken cancellationToken = default)
    {
        var order = await context.Orders.FirstOrDefaultAsync(o => o.OrderID == orderId, cancellationToken);
        if (order is null)
            return false;

        order.Status = status;
        order.UpdatedAt = DateTime.UtcNow;
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
