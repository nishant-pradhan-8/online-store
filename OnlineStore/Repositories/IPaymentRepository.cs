using OnlineStore.Models;

namespace OnlineStore.Repositories;

public interface IPaymentRepository
{
    Task<IReadOnlyList<Payment>> GetAllForAdminAsync(
        string? search = null,
        string? status = null,
        string? method = null,
        CancellationToken cancellationToken = default);

    Task<Payment?> GetByOrderIdAsync(int orderId, CancellationToken cancellationToken = default);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
