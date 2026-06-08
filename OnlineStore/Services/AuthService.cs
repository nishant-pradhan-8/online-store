using OnlineStore.Helpers;
using OnlineStore.Models;
using OnlineStore.Repositories;
using OnlineStore.ViewModels;

namespace OnlineStore.Services;

public class AuthService(IUserRepository userRepository) : IAuthService
{
    public async Task<AuthResult> RegisterAsync(RegisterViewModel model)
    {
        if (await userRepository.UsernameExistsAsync(model.Username))
            return AuthResult.Failed("Username is already taken.");

        if (await userRepository.EmailExistsAsync(model.Email))
            return AuthResult.Failed("Email is already registered.");

        var user = new User
        {
            Username = model.Username.Trim(),
            Email = model.Email.Trim(),
            PasswordHash = PasswordHelper.HashPassword(model.Password),
            FullName = model.FullName.Trim(),
            Phone = string.IsNullOrWhiteSpace(model.Phone) ? null : model.Phone.Trim(),
            Address = string.IsNullOrWhiteSpace(model.Address) ? null : model.Address.Trim(),
            Role = "Member",
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        var created = await userRepository.CreateAsync(user);
        return AuthResult.Succeeded(created);
    }

    public async Task<AuthResult> LoginAsync(LoginViewModel model)
    {
        var user = await userRepository.GetByUsernameAsync(model.Username.Trim());

        if (user is null || !PasswordHelper.VerifyPassword(model.Password, user.PasswordHash))
            return AuthResult.Failed("Invalid username or password.");

        return AuthResult.Succeeded(user);
    }
}
