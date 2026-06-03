using OnlineStore.Models;
using OnlineStore.Models.ViewModels;

namespace OnlineStore.BLL;

public interface IAuthService
{
    Task<(bool Success, User? User, string? ErrorMessage)> RegisterAsync(RegisterViewModel model);
    Task<(bool Success, User? User, string? ErrorMessage)> LoginAsync(LoginViewModel model);
}
