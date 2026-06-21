using OnlineStore.Models;

namespace OnlineStore.Repositories;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email);
    Task<User?> GetByIdAsync(int userId);
    Task<bool> EmailExistsAsync(string email);
    Task<User> CreateAsync(User user);
}
