using System.ComponentModel.DataAnnotations;

namespace OnlineStore.ViewModels;

public class StripePayViewModel
{
    public int OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string TotalDisplay { get; set; } = string.Empty;
    public string PublishableKey { get; set; } = string.Empty;
    public string ClientSecret { get; set; } = string.Empty;
    public string PaymentIntentId { get; set; } = string.Empty;
    public bool IsConfigured { get; set; }
    public IReadOnlyList<OrderHistoryLineItemViewModel> Items { get; init; } = [];
}

public class ConfirmStripePaymentViewModel
{
    [Required]
    public int OrderId { get; set; }

    [Required]
    public string PaymentIntentId { get; set; } = string.Empty;
}
