using OnlineStore.Models;

namespace OnlineStore.Repositories;

public interface ICouponRepository
{
    Task<IReadOnlyList<Coupon>> GetAllForAdminAsync(CancellationToken cancellationToken = default);
    Task<Coupon?> GetByIdAsync(int couponId, CancellationToken cancellationToken = default);
    Task<Coupon?> GetByCodeAsync(string code, CancellationToken cancellationToken = default);
    Task<bool> CodeExistsAsync(string code, int? excludeCouponId = null, CancellationToken cancellationToken = default);
    Task CreateAsync(Coupon coupon, CancellationToken cancellationToken = default);
    Task UpdateAsync(Coupon coupon, CancellationToken cancellationToken = default);
    Task DeleteAsync(Coupon coupon, CancellationToken cancellationToken = default);
}
