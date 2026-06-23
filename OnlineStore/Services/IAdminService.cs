using OnlineStore.ViewModels;

namespace OnlineStore.Services;

public interface IAdminService
{
    Task<AdminDashboardViewModel> GetDashboardAsync(string period = "7", CancellationToken cancellationToken = default);
    Task<AdminUserListViewModel> GetUsersAsync(CancellationToken cancellationToken = default);
    Task<AdminUserEditViewModel?> GetUserEditAsync(int userId, CancellationToken cancellationToken = default);
    Task<(bool Success, string? ErrorMessage)> UpdateUserAsync(AdminUserEditViewModel model, CancellationToken cancellationToken = default);
    Task<(bool Success, string? ErrorMessage)> DeleteUserAsync(int userId, int? currentUserId, CancellationToken cancellationToken = default);
    Task<AdminProductListViewModel> GetProductsAsync(CancellationToken cancellationToken = default);
    Task<AdminProductFormViewModel?> GetProductFormAsync(int? productId, CancellationToken cancellationToken = default);
    Task<(bool Success, string? ErrorMessage)> CreateProductAsync(AdminProductFormViewModel model, CancellationToken cancellationToken = default);
    Task<(bool Success, string? ErrorMessage)> UpdateProductAsync(AdminProductFormViewModel model, CancellationToken cancellationToken = default);
    Task<(bool Success, string? ErrorMessage)> DeleteProductAsync(int productId, CancellationToken cancellationToken = default);
    Task<AdminCategoryListViewModel> GetCategoriesAsync(CancellationToken cancellationToken = default);
    Task<AdminCategoryFormViewModel?> GetCategoryFormAsync(int? categoryId, CancellationToken cancellationToken = default);
    Task<(bool Success, string? ErrorMessage)> CreateCategoryAsync(AdminCategoryFormViewModel model, CancellationToken cancellationToken = default);
    Task<(bool Success, string? ErrorMessage)> UpdateCategoryAsync(AdminCategoryFormViewModel model, CancellationToken cancellationToken = default);
    Task<(bool Success, string? ErrorMessage)> DeleteCategoryAsync(int categoryId, CancellationToken cancellationToken = default);
    Task<AdminOrderListViewModel> GetOrdersAsync(string? status, CancellationToken cancellationToken = default);
    Task<(bool Success, string? ErrorMessage)> UpdateOrderStatusAsync(int orderId, string status, CancellationToken cancellationToken = default);
    IReadOnlyList<string> OrderStatuses { get; }
}
