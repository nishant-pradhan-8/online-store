using OnlineStore.ViewModels;

namespace OnlineStore.Services;

public interface IAdminService
{
    Task<AdminDashboardViewModel> GetDashboardAsync(string period = "7", CancellationToken cancellationToken = default);
    Task<AdminUserListViewModel> GetUsersAsync(string? search = null, string? role = null, string? status = null, CancellationToken cancellationToken = default);
    Task<AdminUserEditViewModel?> GetUserEditAsync(int userId, CancellationToken cancellationToken = default);
    Task<(bool Success, string? ErrorMessage)> UpdateUserAsync(AdminUserEditViewModel model, CancellationToken cancellationToken = default);
    Task<(bool Success, string? ErrorMessage)> DeleteUserAsync(int userId, int? currentUserId, CancellationToken cancellationToken = default);
    Task<AdminProductListViewModel> GetProductsAsync(string? search = null, string? status = null, CancellationToken cancellationToken = default);
    Task<AdminProductFormViewModel?> GetProductFormAsync(int? productId, CancellationToken cancellationToken = default);
    Task<(bool Success, string? ErrorMessage)> CreateProductAsync(AdminProductFormViewModel model, CancellationToken cancellationToken = default);
    Task<(bool Success, string? ErrorMessage)> UpdateProductAsync(AdminProductFormViewModel model, CancellationToken cancellationToken = default);
    Task<(bool Success, string? ErrorMessage)> DeleteProductAsync(int productId, CancellationToken cancellationToken = default);
    Task<AdminCategoryListViewModel> GetCategoriesAsync(CancellationToken cancellationToken = default);
    Task<AdminCategoryFormViewModel?> GetCategoryFormAsync(int? categoryId, CancellationToken cancellationToken = default);
    Task<(bool Success, string? ErrorMessage)> CreateCategoryAsync(AdminCategoryFormViewModel model, CancellationToken cancellationToken = default);
    Task<(bool Success, string? ErrorMessage)> UpdateCategoryAsync(AdminCategoryFormViewModel model, CancellationToken cancellationToken = default);
    Task<(bool Success, string? ErrorMessage)> DeleteCategoryAsync(int categoryId, CancellationToken cancellationToken = default);
    Task<AdminCouponListViewModel> GetCouponsAsync(CancellationToken cancellationToken = default);
    Task<AdminCouponFormViewModel?> GetCouponFormAsync(int? couponId, CancellationToken cancellationToken = default);
    Task<(bool Success, string? ErrorMessage)> CreateCouponAsync(AdminCouponFormViewModel model, CancellationToken cancellationToken = default);
    Task<(bool Success, string? ErrorMessage)> UpdateCouponAsync(AdminCouponFormViewModel model, CancellationToken cancellationToken = default);
    Task<(bool Success, string? ErrorMessage)> DeleteCouponAsync(int couponId, CancellationToken cancellationToken = default);
    Task<AdminOrderListViewModel> GetOrdersAsync(string? status, string? search = null, CancellationToken cancellationToken = default);
    Task<AdminPaymentListViewModel> GetPaymentsAsync(string? search = null, string? status = null, string? method = null, CancellationToken cancellationToken = default);
    Task<(bool Success, string? ErrorMessage)> UpdateOrderStatusAsync(int orderId, string status, CancellationToken cancellationToken = default);
    IReadOnlyList<string> OrderStatuses { get; }
}
