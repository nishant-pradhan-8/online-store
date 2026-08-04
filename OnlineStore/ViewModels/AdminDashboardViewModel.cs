namespace OnlineStore.ViewModels;

public class AdminDashboardViewModel
{
    public decimal TotalRevenue { get; set; }
    public string TotalRevenueDisplay { get; set; } = string.Empty;
    public int TotalOrders { get; set; }
    public int PendingOrders { get; set; }
    public int TotalUsers { get; set; }
    public int TotalProducts { get; set; }
    public int LowStockAlerts { get; set; }
    public string Period { get; set; } = "7";
    public string SalesChartTitle { get; set; } = string.Empty;
    public IReadOnlyList<AdminRecentOrderViewModel> RecentOrders { get; init; } = [];
    public IReadOnlyList<AdminLowStockItemViewModel> LowStockItems { get; init; } = [];
    public int LowStockThreshold { get; set; }

    public AdminChartDecimalSeriesViewModel DailyRevenueChart { get; init; } = new();
    public AdminChartIntSeriesViewModel OrderStatusChart { get; init; } = new();
    public AdminChartIntSeriesViewModel TopProductsChart { get; init; } = new();
    public AdminChartDecimalSeriesViewModel CategoryRevenueChart { get; init; } = new();
}

public class AdminChartDecimalSeriesViewModel
{
    public List<string> Labels { get; init; } = [];
    public List<decimal> Values { get; init; } = [];
}

public class AdminChartIntSeriesViewModel
{
    public List<string> Labels { get; init; } = [];
    public List<int> Values { get; init; } = [];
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

public class AdminLowStockItemViewModel
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public string Size { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public int StockQuantity { get; set; }
}
