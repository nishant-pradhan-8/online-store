using Microsoft.EntityFrameworkCore;
using OnlineStore.Data;
using OnlineStore.Helpers;
using OnlineStore.Models;

namespace OnlineStore.Repositories;

public class PaymentRepository(OnlineStoreDbContext context) : IPaymentRepository
{
    public async Task<IReadOnlyList<Payment>> GetAllForAdminAsync(
        string? search = null,
        string? status = null,
        string? method = null,
        CancellationToken cancellationToken = default)
    {
        var query = context.Payments
            .AsNoTracking()
            .Include(p => p.Order)
                .ThenInclude(o => o.User)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            var digits = term.TrimStart('#');
            query = query.Where(p =>
                p.Order.User.FullName.Contains(term) ||
                p.Order.User.Email.Contains(term) ||
                p.OrderID.ToString().Contains(digits) ||
                (p.TransactionRef != null && p.TransactionRef.Contains(term)));
        }

        if (!string.IsNullOrWhiteSpace(status)
            && Enum.TryParse<PaymentStatus>(status, ignoreCase: true, out var parsedStatus))
        {
            query = query.Where(p => p.PaymentStatus == parsedStatus);
        }

        if (!string.IsNullOrWhiteSpace(method)
            && PaymentMethodHelper.TryParse(method, out var parsedMethod))
        {
            query = query.Where(p => p.PaymentMethod == parsedMethod);
        }

        return await query
            .OrderByDescending(p => p.CreatedAt)
            .ThenByDescending(p => p.PaymentID)
            .ToListAsync(cancellationToken);
    }

    public Task<Payment?> GetByOrderIdAsync(int orderId, CancellationToken cancellationToken = default) =>
        context.Payments.FirstOrDefaultAsync(p => p.OrderID == orderId, cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        context.SaveChangesAsync(cancellationToken);
}
