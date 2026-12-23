using OnlineStore.ViewModels;

namespace OnlineStore.Services;

public interface IOrderService
{
    Task<CheckoutViewModel?> GetCheckoutAsync(
        int userId,
        string? couponCode = null,
        CancellationToken cancellationToken = default);

    Task<(bool Success, int? OrderId, string? ErrorMessage, bool RequiresStripePayment)> PlaceOrderAsync(
        int userId,
        CheckoutViewModel model,
        CancellationToken cancellationToken = default);

    Task<StripePayViewModel?> GetStripePayAsync(int userId, int orderId, CancellationToken cancellationToken = default);

    Task<(bool Success, string? ErrorMessage)> ConfirmStripePaymentAsync(
        int userId,
        ConfirmStripePaymentViewModel model,
        CancellationToken cancellationToken = default);

    Task<OrderConfirmationViewModel?> GetConfirmationAsync(int userId, int orderId, CancellationToken cancellationToken = default);
    Task<OrderHistoryViewModel> GetHistoryAsync(int userId, CancellationToken cancellationToken = default);
    Task<OrderStatusViewModel?> GetStatusAsync(int userId, int orderId, CancellationToken cancellationToken = default);
    Task<(bool Success, string? ErrorMessage)> UpdateStatusAsync(int orderId, string newStatus, CancellationToken cancellationToken = default);
}
