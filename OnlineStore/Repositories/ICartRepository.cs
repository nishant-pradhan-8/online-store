using OnlineStore.Models;

namespace OnlineStore.Repositories;

public interface ICartRepository
{
    Task<IReadOnlyList<Cart>> GetByUserIdAsync(int userId, CancellationToken cancellationToken = default);
    Task<Cart?> GetByIdForUserAsync(int cartId, int userId, CancellationToken cancellationToken = default);
    Task<Cart?> GetByUserAndVariantAsync(int userId, int variantId, CancellationToken cancellationToken = default);
    Task<Cart> AddAsync(Cart cart, CancellationToken cancellationToken = default);
    Task UpdateAsync(Cart cart, CancellationToken cancellationToken = default);
    Task<bool> RemoveAsync(int cartId, int userId, CancellationToken cancellationToken = default);
    Task ClearByUserIdAsync(int userId, CancellationToken cancellationToken = default);
    Task<int> CountItemsAsync(int userId, CancellationToken cancellationToken = default);
}
