using OnlineStore.Models;

namespace OnlineStore.Repositories;

public interface IPaymentRepository
{
    Task<IReadOnlyList<Payment>> GetAllForAdminAsync(
        string? search = null,
        string? status = null,
        string? method = null,
        CancellationToken cancellationToken = default);
}
