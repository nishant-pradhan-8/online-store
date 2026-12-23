using OnlineStore.Models;

namespace OnlineStore.Helpers;

public static class PaymentMethodHelper
{
    public static string ToDisplay(PaymentMethodType method) => method switch
    {
        PaymentMethodType.CashOnDelivery => "Cash on Delivery",
        PaymentMethodType.Esewa => "Esewa",
        PaymentMethodType.Khalti => "Khalti",
        PaymentMethodType.ConnectIps => "Connect IPS",
        PaymentMethodType.Stripe => "Stripe",
        _ => method.ToString()
    };

    public static bool TryParse(string? value, out PaymentMethodType method)
    {
        method = default;
        if (string.IsNullOrWhiteSpace(value))
            return false;

        var normalized = value.Trim();
        if (normalized.Equals("Cash on Delivery", StringComparison.OrdinalIgnoreCase)
            || normalized.Equals("Cash on delivery", StringComparison.OrdinalIgnoreCase)
            || normalized.Equals(nameof(PaymentMethodType.CashOnDelivery), StringComparison.OrdinalIgnoreCase))
        {
            method = PaymentMethodType.CashOnDelivery;
            return true;
        }

        if (normalized.Equals("Esewa", StringComparison.OrdinalIgnoreCase)
            || normalized.Equals(nameof(PaymentMethodType.Esewa), StringComparison.OrdinalIgnoreCase))
        {
            method = PaymentMethodType.Esewa;
            return true;
        }

        if (normalized.Equals("Khalti", StringComparison.OrdinalIgnoreCase)
            || normalized.Equals(nameof(PaymentMethodType.Khalti), StringComparison.OrdinalIgnoreCase))
        {
            method = PaymentMethodType.Khalti;
            return true;
        }

        if (normalized.Equals("Connect IPS", StringComparison.OrdinalIgnoreCase)
            || normalized.Equals("ConnectIPS", StringComparison.OrdinalIgnoreCase)
            || normalized.Equals(nameof(PaymentMethodType.ConnectIps), StringComparison.OrdinalIgnoreCase))
        {
            method = PaymentMethodType.ConnectIps;
            return true;
        }

        if (normalized.Equals("Stripe", StringComparison.OrdinalIgnoreCase)
            || normalized.Equals(nameof(PaymentMethodType.Stripe), StringComparison.OrdinalIgnoreCase))
        {
            method = PaymentMethodType.Stripe;
            return true;
        }

        return false;
    }

    public static PaymentMethodType ParseOrDefault(string? value) =>
        TryParse(value, out var method) ? method : PaymentMethodType.CashOnDelivery;

    public static string ToDisplay(PaymentStatus status) => status switch
    {
        PaymentStatus.Pending => "Pending",
        PaymentStatus.Paid => "Paid",
        PaymentStatus.Failed => "Failed",
        PaymentStatus.Refunded => "Refunded",
        _ => status.ToString()
    };
}
