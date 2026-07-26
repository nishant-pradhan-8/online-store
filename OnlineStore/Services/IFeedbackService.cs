using OnlineStore.ViewModels;

namespace OnlineStore.Services;

public interface IFeedbackService
{
    Task<(bool Success, ProductFeedbackSubmitViewModel? Model, string? ErrorMessage)> GetSubmitFormAsync(
        int userId,
        int orderId,
        int productId,
        CancellationToken cancellationToken = default);

    Task<(bool Success, int? ProductId, string? ErrorMessage)> SubmitProductFeedbackAsync(
        int userId,
        ProductFeedbackSubmitViewModel model,
        CancellationToken cancellationToken = default);

    Task<(bool Success, string? ErrorMessage)> SubmitGeneralFeedbackAsync(
        GeneralFeedbackViewModel model,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ProductReviewViewModel>> GetProductReviewsAsync(
        int productId,
        CancellationToken cancellationToken = default);
}
