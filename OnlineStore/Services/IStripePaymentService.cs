namespace OnlineStore.Services;

public interface IStripePaymentService
{
    bool IsConfigured { get; }
    string PublishableKey { get; }

    Task<(string PaymentIntentId, string ClientSecret)> CreatePaymentIntentAsync(
        decimal amount,
        int orderId,
        CancellationToken cancellationToken = default);

    Task<StripePaymentIntentResult?> GetPaymentIntentAsync(
        string paymentIntentId,
        CancellationToken cancellationToken = default);
}

public sealed record StripePaymentIntentResult(
    string Id,
    string Status,
    string ClientSecret,
    long Amount,
    string Currency);
