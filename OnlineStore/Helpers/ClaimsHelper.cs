using System.Security.Claims;

namespace OnlineStore.Helpers;

public static class ClaimsHelper
{
    public static int? GetUserId(ClaimsPrincipal user)
    {
        var value = user.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(value, out var userId) ? userId : null;
    }

    public static string? GetUsername(ClaimsPrincipal user) =>
        user.FindFirstValue(ClaimTypes.Name);

    public static string? GetFullName(ClaimsPrincipal user) =>
        user.FindFirstValue(ClaimTypes.GivenName);

    public static string? GetRole(ClaimsPrincipal user) =>
        user.FindFirstValue(ClaimTypes.Role);

    public static bool IsAdmin(ClaimsPrincipal user) =>
        user.IsInRole("Admin");
}
