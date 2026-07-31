using OnlineStore.Models;

namespace OnlineStore.Repositories;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email);
    Task<User?> GetByIdAsync(int userId);
    Task<bool> EmailExistsAsync(string email);
    Task<User> CreateAsync(User user);
    Task<IReadOnlyList<User>> GetAllAsync(
        string? search = null,
        string? role = null,
        string? status = null,
        CancellationToken cancellationToken = default);
    Task<User?> GetByIdForAdminAsync(int userId, CancellationToken cancellationToken = default);
    Task<bool> EmailExistsForOtherUserAsync(int userId, string email, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(User user, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int userId, CancellationToken cancellationToken = default);
    Task<int> CountAsync(CancellationToken cancellationToken = default);
}
