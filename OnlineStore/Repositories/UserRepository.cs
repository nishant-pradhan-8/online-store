using Microsoft.EntityFrameworkCore;
using OnlineStore.Data;
using OnlineStore.Models;

namespace OnlineStore.Repositories;

public class UserRepository(OnlineStoreDbContext context) : IUserRepository
{
    public Task<User?> GetByUsernameAsync(string username) =>
        context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Username == username && u.IsActive);

    public Task<User?> GetByEmailAsync(string email) =>
        context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email == email && u.IsActive);

    public Task<User?> GetByIdAsync(int userId) =>
        context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.UserID == userId && u.IsActive);

    public Task<bool> UsernameExistsAsync(string username) =>
        context.Users.AnyAsync(u => u.Username == username);

    public Task<bool> EmailExistsAsync(string email) =>
        context.Users.AnyAsync(u => u.Email == email);

    public async Task<User> CreateAsync(User user)
    {
        context.Users.Add(user);
        await context.SaveChangesAsync();
        return user;
    }
}
