using Microsoft.EntityFrameworkCore;
using OnlineStore.Helpers;
using OnlineStore.Models;

namespace OnlineStore.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<OnlineStoreDbContext>();

        await context.Database.MigrateAsync();

        if (await context.Users.AnyAsync())
            return;

        context.Users.Add(new User
        {
            Username = "admin",
            Email = "admin@xivqr.com",
            PasswordHash = PasswordHelper.HashPassword("Admin@123"),
            FullName = "Store Admin",
            Role = "Admin",
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        });

        await context.SaveChangesAsync();
    }
}
