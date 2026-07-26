using OnlineStore.ViewModels;

namespace OnlineStore.Services;

public interface ICartService
{
    Task<CartIndexViewModel> GetCartAsync(int userId, CancellationToken cancellationToken = default);
    Task<(bool Success, string? ErrorMessage)> AddAsync(int userId, CartAddViewModel model, CancellationToken cancellationToken = default);
    Task<(bool Success, string? ErrorMessage)> UpdateAsync(int userId, CartUpdateViewModel model, CancellationToken cancellationToken = default);
    Task<(bool Success, string? ErrorMessage)> RemoveAsync(int userId, int cartItemId, CancellationToken cancellationToken = default);
    Task<int> GetItemCountAsync(int userId, CancellationToken cancellationToken = default);
}
