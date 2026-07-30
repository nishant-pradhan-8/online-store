using OnlineStore.Helpers;
using OnlineStore.Models;
using OnlineStore.Repositories;
using OnlineStore.ViewModels;

namespace OnlineStore.Services;

public class AuthService(IUserRepository userRepository) : IAuthService
{
    public async Task<AuthResult> RegisterAsync(RegisterViewModel model)
    {
        if (await userRepository.EmailExistsAsync(model.Email))
            return AuthResult.Failed("Email is already registered.");

        var user = new User
        {
            Email = model.Email.Trim(),
            PasswordHash = PasswordHelper.HashPassword(model.Password),
            FullName = model.FullName.Trim(),
            Phone = string.IsNullOrWhiteSpace(model.Phone) ? null : model.Phone.Trim(),
            Address = string.IsNullOrWhiteSpace(model.Address) ? null : model.Address.Trim(),
            Role = UserRole.Member,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        var created = await userRepository.CreateAsync(user);
        return AuthResult.Succeeded(created);
    }

    public async Task<AuthResult> LoginAsync(LoginViewModel model)
    {
        var user = await userRepository.GetByEmailAsync(model.Email.Trim());

        if (user is null || !PasswordHelper.VerifyPassword(model.Password, user.PasswordHash))
            return AuthResult.Failed("Invalid email or password.");

        return AuthResult.Succeeded(user);
    }

    public async Task<ProfileViewModel?> GetProfileAsync(int userId, CancellationToken cancellationToken = default)
    {
        var user = await userRepository.GetByIdAsync(userId);
        return user is null ? null : MapProfile(user);
    }

    public async Task<AuthResult> UpdateProfileAsync(
        int userId,
        ProfileViewModel model,
        CancellationToken cancellationToken = default)
    {
        var user = await userRepository.GetByIdForAdminAsync(userId, cancellationToken);
        if (user is null || !user.IsActive)
            return AuthResult.Failed("Your account was not found.");

        var email = model.Email.Trim();
        if (await userRepository.EmailExistsForOtherUserAsync(userId, email, cancellationToken))
            return AuthResult.Failed("Another account already uses this email address.");

        if (model.IsChangingPassword)
        {
            if (!PasswordHelper.VerifyPassword(model.CurrentPassword ?? string.Empty, user.PasswordHash))
                return AuthResult.Failed("Current password is incorrect.");

            user.PasswordHash = PasswordHelper.HashPassword(model.NewPassword!.Trim());
        }

        user.FullName = model.FullName.Trim();
        user.Email = email;
        user.Phone = string.IsNullOrWhiteSpace(model.Phone) ? null : model.Phone.Trim();
        user.Address = string.IsNullOrWhiteSpace(model.Address) ? null : model.Address.Trim();

        await userRepository.UpdateAsync(user, cancellationToken);
        return AuthResult.Succeeded(user);
    }

    private static ProfileViewModel MapProfile(User user) =>
        new()
        {
            FullName = user.FullName,
            Email = user.Email,
            Phone = user.Phone,
            Address = user.Address,
            MemberSince = user.CreatedAt.ToString("MMMM yyyy")
        };
}
