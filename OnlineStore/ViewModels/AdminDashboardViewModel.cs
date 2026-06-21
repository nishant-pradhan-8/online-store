namespace OnlineStore.ViewModels;

public class AdminDashboardViewModel
{
    public int TotalUsers { get; set; }
    public int TotalProducts { get; set; }
    public int PendingOrders { get; set; }
    public int TotalOrders { get; set; }
    public IReadOnlyList<AdminRecentOrderViewModel> RecentOrders { get; init; } = [];
}

public class AdminRecentOrderViewModel
{
    public int OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string TotalDisplay { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string OrderDateDisplay { get; set; } = string.Empty;
}
