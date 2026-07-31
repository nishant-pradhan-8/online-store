namespace OnlineStore.ViewModels;

public class AdminOrderListViewModel
{
    public string ActiveStatus { get; set; } = "All";
    public string Search { get; init; } = string.Empty;
    public IReadOnlyList<string> StatusTabs { get; init; } = ["All", "Pending", "Processing", "Shipped", "Delivered", "Cancelled"];
    public IReadOnlyList<string> StatusOptions { get; init; } = ["Pending", "Processing", "Shipped", "Delivered", "Cancelled"];
    public IReadOnlyList<AdminOrderRowViewModel> Orders { get; init; } = [];

    public bool HasSearch => !string.IsNullOrWhiteSpace(Search);
    public bool IsAllTab => string.Equals(ActiveStatus, "All", StringComparison.OrdinalIgnoreCase);
}

public class AdminOrderRowViewModel
{
    public int OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public string TotalDisplay { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string PaymentMethod { get; set; } = string.Empty;
    public string OrderDateDisplay { get; set; } = string.Empty;
    public int ItemCount { get; set; }
}
