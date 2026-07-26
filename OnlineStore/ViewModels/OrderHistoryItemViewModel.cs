namespace OnlineStore.ViewModels;

public class OrderHistoryItemViewModel
{
    public int OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string OrderDateDisplay { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string StatusDisplay { get; set; } = string.Empty;
    public string TotalDisplay { get; set; } = string.Empty;
    public int ItemCount { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public IReadOnlyList<OrderHistoryLineItemViewModel> Items { get; init; } = [];
}
