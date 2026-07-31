using OnlineStore.Models;

namespace OnlineStore.Repositories;

public interface IFeedbackRepository
{
    Task<IReadOnlyList<Feedback>> GetByProductIdAsync(int productId, CancellationToken cancellationToken = default);
    Task<Feedback?> GetByIdForUserAsync(int feedbackId, int userId, CancellationToken cancellationToken = default);
    Task<Feedback?> GetLatestByUserAndProductAsync(int userId, int productId, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(int userId, int orderId, int productId, CancellationToken cancellationToken = default);
    Task<bool> UserPurchasedProductInOrderAsync(int userId, int orderId, int productId, CancellationToken cancellationToken = default);
    Task<bool> UserPurchasedProductAsync(int userId, int productId, CancellationToken cancellationToken = default);
    Task<int?> GetLatestReviewableOrderIdAsync(int userId, int productId, CancellationToken cancellationToken = default);
    Task<Feedback> CreateAsync(Feedback feedback, CancellationToken cancellationToken = default);
    Task UpdateAsync(Feedback feedback, CancellationToken cancellationToken = default);
    Task DeleteAsync(Feedback feedback, CancellationToken cancellationToken = default);
    Task<GeneralFeedback> CreateGeneralAsync(GeneralFeedback feedback, CancellationToken cancellationToken = default);
}
