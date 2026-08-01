using Microsoft.EntityFrameworkCore;
using OnlineStore.Data;
using OnlineStore.Helpers;
using OnlineStore.Models;

namespace OnlineStore.Repositories;

public class CouponRepository(OnlineStoreDbContext context) : ICouponRepository
{
    public async Task<IReadOnlyList<Coupon>> GetAllForAdminAsync(CancellationToken cancellationToken = default) =>
        await context.Coupons
            .AsNoTracking()
            .OrderByDescending(c => c.CreatedAt)
            .ThenBy(c => c.Code)
            .ToListAsync(cancellationToken);

    public Task<Coupon?> GetByIdAsync(int couponId, CancellationToken cancellationToken = default) =>
        context.Coupons.FirstOrDefaultAsync(c => c.CouponID == couponId, cancellationToken);

    public Task<Coupon?> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        var normalized = CouponHelper.NormalizeCode(code);
        return context.Coupons.FirstOrDefaultAsync(c => c.Code == normalized, cancellationToken);
    }

    public Task<bool> CodeExistsAsync(string code, int? excludeCouponId = null, CancellationToken cancellationToken = default)
    {
        var normalized = CouponHelper.NormalizeCode(code);
        var query = context.Coupons.AsNoTracking().Where(c => c.Code == normalized);
        if (excludeCouponId.HasValue)
            query = query.Where(c => c.CouponID != excludeCouponId.Value);
        return query.AnyAsync(cancellationToken);
    }

    public async Task CreateAsync(Coupon coupon, CancellationToken cancellationToken = default)
    {
        context.Coupons.Add(coupon);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Coupon coupon, CancellationToken cancellationToken = default)
    {
        context.Coupons.Update(coupon);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Coupon coupon, CancellationToken cancellationToken = default)
    {
        context.Coupons.Remove(coupon);
        await context.SaveChangesAsync(cancellationToken);
    }
}
