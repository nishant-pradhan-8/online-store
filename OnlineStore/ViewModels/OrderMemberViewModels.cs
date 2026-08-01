namespace OnlineStore.ViewModels;

public class OrderConfirmationViewModel
{
    public int OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string OrderDateDisplay { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string StatusDisplay { get; set; } = string.Empty;
    public string ShippingAddress { get; set; } = string.Empty;
    public string PaymentMethod { get; set; } = string.Empty;
    public string? CouponCode { get; set; }
    public string? DiscountDisplay { get; set; }
    public string TotalDisplay { get; set; } = string.Empty;
    public IReadOnlyList<OrderHistoryLineItemViewModel> Items { get; init; } = [];
}

public class OrderStatusViewModel
{
    public int OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string OrderDateDisplay { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string StatusDisplay { get; set; } = string.Empty;
    public bool IsCancelled { get; set; }
    public int CurrentStepIndex { get; set; }
    public IReadOnlyList<OrderStatusStepViewModel> Steps { get; init; } = [];
    public IReadOnlyList<OrderHistoryLineItemViewModel> Items { get; init; } = [];
    public string TotalDisplay { get; set; } = string.Empty;
    public string ShippingAddress { get; set; } = string.Empty;
}

public class OrderStatusStepViewModel
{
    public string Status { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
    public bool IsCurrent { get; set; }
}
