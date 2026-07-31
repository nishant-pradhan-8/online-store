using OnlineStore.Models;

namespace OnlineStore.Repositories;

public interface IFeedbackRepository
{
    Task<IReadOnlyList<Feedback>> GetByProductIdAsync(int productId, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(int userId, int orderId, int productId, CancellationToken cancellationToken = default);
    Task<bool> UserPurchasedProductInOrderAsync(int userId, int orderId, int productId, CancellationToken cancellationToken = default);
    Task<Feedback> CreateAsync(Feedback feedback, CancellationToken cancellationToken = default);
    Task<GeneralFeedback> CreateGeneralAsync(GeneralFeedback feedback, CancellationToken cancellationToken = default);
}
