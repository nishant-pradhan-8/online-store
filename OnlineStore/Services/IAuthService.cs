using OnlineStore.Models;
using OnlineStore.ViewModels;

namespace OnlineStore.Services;

public interface IAuthService
{
    Task<AuthResult> RegisterAsync(RegisterViewModel model);
    Task<AuthResult> LoginAsync(LoginViewModel model);
    Task<ProfileViewModel?> GetProfileAsync(int userId, CancellationToken cancellationToken = default);
    Task<AuthResult> UpdateProfileAsync(int userId, ProfileViewModel model, CancellationToken cancellationToken = default);
}

public sealed record AuthResult(bool Success, User? User, string? ErrorMessage)
{
    public static AuthResult Succeeded(User user) => new(true, user, null);

    public static AuthResult Failed(string errorMessage) => new(false, null, errorMessage);
}
