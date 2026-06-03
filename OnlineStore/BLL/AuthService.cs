using OnlineStore.DAL;
using OnlineStore.Helpers;
using OnlineStore.Models;
using OnlineStore.Models.ViewModels;

namespace OnlineStore.BLL;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;

    public AuthService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<(bool Success, User? User, string? ErrorMessage)> RegisterAsync(RegisterViewModel model)
    {
        if (await _userRepository.UsernameExistsAsync(model.Username))
            return (false, null, "Username is already taken.");

        if (await _userRepository.EmailExistsAsync(model.Email))
            return (false, null, "Email is already registered.");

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

        var created = await _userRepository.CreateAsync(user);
        return (true, created, null);
    }

    public async Task<(bool Success, User? User, string? ErrorMessage)> LoginAsync(LoginViewModel model)
    {
        var user = await _userRepository.GetByUsernameAsync(model.Username.Trim());

        if (user is null || !PasswordHelper.VerifyPassword(model.Password, user.PasswordHash))
            return (false, null, "Invalid username or password.");

        return (true, user, null);
    }
}
