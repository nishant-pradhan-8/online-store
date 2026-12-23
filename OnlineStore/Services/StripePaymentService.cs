using Stripe;

namespace OnlineStore.Services;

public class StripePaymentService(IConfiguration configuration) : IStripePaymentService
{
    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(PublishableKey) && !string.IsNullOrWhiteSpace(SecretKey);

    public string PublishableKey => configuration["Stripe:PublishableKey"] ?? string.Empty;

    private string SecretKey => configuration["Stripe:SecretKey"] ?? string.Empty;

    public async Task<(string PaymentIntentId, string ClientSecret)> CreatePaymentIntentAsync(
        decimal amount,
        int orderId,
        CancellationToken cancellationToken = default)
    {
        EnsureConfigured();

        var amountCents = ToStripeAmount(amount);
        var service = new PaymentIntentService();
        var intent = await service.CreateAsync(
            new PaymentIntentCreateOptions
            {
                Amount = amountCents,
                Currency = "usd",
                AutomaticPaymentMethods = new PaymentIntentAutomaticPaymentMethodsOptions
                {
                    Enabled = true
                },
                Metadata = new Dictionary<string, string>
                {
                    ["orderId"] = orderId.ToString()
                }
            },
            cancellationToken: cancellationToken);

        return (intent.Id, intent.ClientSecret);
    }

    public async Task<StripePaymentIntentResult?> GetPaymentIntentAsync(
        string paymentIntentId,
        CancellationToken cancellationToken = default)
    {
        if (!IsConfigured || string.IsNullOrWhiteSpace(paymentIntentId))
            return null;

        EnsureConfigured();

        try
        {
            var intent = await new PaymentIntentService().GetAsync(
                paymentIntentId,
                cancellationToken: cancellationToken);

            return new StripePaymentIntentResult(
                intent.Id,
                intent.Status,
                intent.ClientSecret,
                intent.Amount,
                intent.Currency);
        }
        catch (StripeException)
        {
            return null;
        }
    }

    private void EnsureConfigured()
    {
        if (!IsConfigured)
            throw new InvalidOperationException("Stripe is not configured.");

        StripeConfiguration.ApiKey = SecretKey;
    }

    private static long ToStripeAmount(decimal amount)
    {
        var cents = (long)Math.Round(amount * 100m, MidpointRounding.AwayFromZero);
        return cents < 50 ? 50 : cents;
    }
}
