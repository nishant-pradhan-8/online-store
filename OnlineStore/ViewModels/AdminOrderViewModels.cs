namespace OnlineStore.ViewModels;

public class AdminOrderListViewModel
{
    public string ActiveStatus { get; set; } = "Pending";
    public IReadOnlyList<string> StatusTabs { get; init; } = ["Pending", "Processing", "Shipped", "Delivered", "Cancelled"];
    public IReadOnlyList<AdminOrderRowViewModel> Orders { get; init; } = [];
    public IReadOnlyList<AdminSelectOptionViewModel> StatusOptions { get; init; } = [];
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
