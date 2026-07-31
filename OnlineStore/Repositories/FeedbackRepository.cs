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

    public Task<Feedback?> GetByIdForUserAsync(
        int feedbackId,
        int userId,
        CancellationToken cancellationToken = default) =>
        context.Feedbacks
            .FirstOrDefaultAsync(f => f.FeedbackID == feedbackId && f.UserID == userId, cancellationToken);

    public Task<Feedback?> GetLatestByUserAndProductAsync(
        int userId,
        int productId,
        CancellationToken cancellationToken = default) =>
        context.Feedbacks
            .AsNoTracking()
            .Where(f => f.UserID == userId && f.ProductID == productId)
            .OrderByDescending(f => f.CreatedAt)
            .ThenByDescending(f => f.FeedbackID)
            .FirstOrDefaultAsync(cancellationToken);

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

    public Task<bool> UserPurchasedProductAsync(
        int userId,
        int productId,
        CancellationToken cancellationToken = default) =>
        context.OrderItems
            .AsNoTracking()
            .AnyAsync(
                oi => oi.Order.UserID == userId
                    && oi.Order.Status != "Cancelled"
                    && oi.ProductVariant.ProductID == productId,
                cancellationToken);

    public Task<int?> GetLatestReviewableOrderIdAsync(
        int userId,
        int productId,
        CancellationToken cancellationToken = default) =>
        context.Orders
            .AsNoTracking()
            .Where(o => o.UserID == userId && o.Status != "Cancelled")
            .Where(o => o.OrderItems.Any(oi => oi.ProductVariant.ProductID == productId))
            .Where(o => !context.Feedbacks.Any(f =>
                f.UserID == userId &&
                f.OrderID == o.OrderID &&
                f.ProductID == productId))
            .OrderByDescending(o => o.OrderDate)
            .ThenByDescending(o => o.OrderID)
            .Select(o => (int?)o.OrderID)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<Feedback> CreateAsync(Feedback feedback, CancellationToken cancellationToken = default)
    {
        context.Feedbacks.Add(feedback);
        await context.SaveChangesAsync(cancellationToken);
        return feedback;
    }

    public async Task UpdateAsync(Feedback feedback, CancellationToken cancellationToken = default)
    {
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Feedback feedback, CancellationToken cancellationToken = default)
    {
        context.Feedbacks.Remove(feedback);
        await context.SaveChangesAsync(cancellationToken);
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
