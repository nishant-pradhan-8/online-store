using Microsoft.EntityFrameworkCore;
using OnlineStore.Data;
using OnlineStore.Models;

namespace OnlineStore.DAL;

public class UserRepository : IUserRepository
{
    private readonly OnlineStoreDbContext _context;

    public UserRepository(OnlineStoreDbContext context)
    {
        _context = context;
    }

    public Task<User?> GetByUsernameAsync(string username)
    {
        return _context.Users
            .FirstOrDefaultAsync(u => u.Username == username && u.IsActive);
    }

    public Task<User?> GetByEmailAsync(string email)
    {
        return _context.Users
            .FirstOrDefaultAsync(u => u.Email == email && u.IsActive);
    }

    public Task<User?> GetByIdAsync(int userId)
    {
        return _context.Users
            .FirstOrDefaultAsync(u => u.UserID == userId && u.IsActive);
    }

    public Task<bool> UsernameExistsAsync(string username)
    {
        return _context.Users.AnyAsync(u => u.Username == username);
    }

    public Task<bool> EmailExistsAsync(string email)
    {
        return _context.Users.AnyAsync(u => u.Email == email);
    }

    public async Task<User> CreateAsync(User user)
    {
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return user;
    }
}
