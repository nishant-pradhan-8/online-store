using OnlineStore.Models;

namespace OnlineStore.Repositories;

public interface IOrderRepository
{
    Task<decimal> GetTotalRevenueAsync(CancellationToken cancellationToken = default);
    Task<int> GetTotalOrderCountAsync(CancellationToken cancellationToken = default);
    Task<int> GetPendingOrderCountAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyDictionary<DateTime, decimal>> GetDailyRevenueAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);
    Task<IReadOnlyDictionary<int, decimal>> GetMonthlyRevenueAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);
    Task<IReadOnlyDictionary<string, int>> GetOrderCountsByStatusAsync(IReadOnlyList<string> statuses, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<(string ProductName, int QuantitySold)>> GetTopProductsByQuantityAsync(int count, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<(string CategoryName, decimal Revenue)>> GetRevenueByTopLevelCategoryAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Order>> GetRecentOrdersAsync(int count, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Order>> GetOrdersByStatusAsync(
        string? status,
        string? search = null,
        CancellationToken cancellationToken = default);
    Task<Order?> GetByIdAsync(int orderId, CancellationToken cancellationToken = default);
    Task<Order?> GetByIdForUserAsync(int orderId, int userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Order>> GetByUserIdAsync(int userId, CancellationToken cancellationToken = default);
    Task<Order> PlaceOrderAsync(Order order, int? couponId = null, CancellationToken cancellationToken = default);
    Task<bool> UpdateStatusAsync(int orderId, string status, CancellationToken cancellationToken = default);
}
