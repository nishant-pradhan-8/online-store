using Microsoft.EntityFrameworkCore;
using OnlineStore.Data;
using OnlineStore.Models;

namespace OnlineStore.Repositories;

public class UserRepository(OnlineStoreDbContext context) : IUserRepository
{
    public Task<User?> GetByEmailAsync(string email) =>
        context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email == email && u.IsActive);

    public Task<User?> GetByIdAsync(int userId) =>
        context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.UserID == userId && u.IsActive);

    public Task<bool> EmailExistsAsync(string email) =>
        context.Users.AnyAsync(u => u.Email == email);

    public async Task<User> CreateAsync(User user)
    {
        context.Users.Add(user);
        await context.SaveChangesAsync();
        return user;
    }

    public async Task<IReadOnlyList<User>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await context.Users
            .AsNoTracking()
            .OrderByDescending(u => u.CreatedAt)
            .ToListAsync(cancellationToken);

    public Task<User?> GetByIdForAdminAsync(int userId, CancellationToken cancellationToken = default) =>
        context.Users
            .FirstOrDefaultAsync(u => u.UserID == userId, cancellationToken);

    public Task<bool> EmailExistsForOtherUserAsync(int userId, string email, CancellationToken cancellationToken = default) =>
        context.Users.AnyAsync(u => u.UserID != userId && u.Email == email, cancellationToken);

    public async Task<bool> UpdateAsync(User user, CancellationToken cancellationToken = default)
    {
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(int userId, CancellationToken cancellationToken = default)
    {
        var user = await context.Users.FirstOrDefaultAsync(u => u.UserID == userId, cancellationToken);
        if (user is null)
            return false;

        user.IsActive = false;
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public Task<int> CountAsync(CancellationToken cancellationToken = default) =>
        context.Users.AsNoTracking().CountAsync(cancellationToken);
}
