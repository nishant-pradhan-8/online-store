using Microsoft.EntityFrameworkCore;
using OnlineStore.Data;
using OnlineStore.Models;

namespace OnlineStore.Repositories;

public class FeedbackRepository(OnlineStoreDbContext context) : IFeedbackRepository
{
    public async Task<IReadOnlyList<Feedback>> GetByProductIdAsync(
        int productId,
        CancellationToken cancellationToken = default) =>
        await context.Feedbacks
            .AsNoTracking()
            .Include(f => f.User)
            .Where(f => f.ProductID == productId)
            .OrderByDescending(f => f.CreatedAt)
            .ToListAsync(cancellationToken);

    public Task<bool> ExistsAsync(
        int userId,
        int orderId,
        int productId,
        CancellationToken cancellationToken = default) =>
        context.Feedbacks
            .AsNoTracking()
            .AnyAsync(
                f => f.UserID == userId && f.OrderID == orderId && f.ProductID == productId,
                cancellationToken);

    public Task<bool> UserPurchasedProductInOrderAsync(
        int userId,
        int orderId,
        int productId,
        CancellationToken cancellationToken = default) =>
        context.OrderItems
            .AsNoTracking()
            .AnyAsync(
                oi => oi.OrderID == orderId
                    && oi.Order.UserID == userId
                    && oi.ProductVariant.ProductID == productId,
                cancellationToken);

    public async Task<Feedback> CreateAsync(Feedback feedback, CancellationToken cancellationToken = default)
    {
        context.Feedbacks.Add(feedback);
        await context.SaveChangesAsync(cancellationToken);
        return feedback;
    }

    public async Task<GeneralFeedback> CreateGeneralAsync(
        GeneralFeedback feedback,
        CancellationToken cancellationToken = default)
    {
        context.GeneralFeedbacks.Add(feedback);
        await context.SaveChangesAsync(cancellationToken);
        return feedback;
    }
}
