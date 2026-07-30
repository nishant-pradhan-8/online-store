using OnlineStore.Models;

namespace OnlineStore.Helpers;

public static class SessionHelper
{
    private const string UserIdKey = "UserID";
    private const string EmailKey = "Email";
    private const string RoleKey = "Role";
    private const string FullNameKey = "FullName";

    public static void SetUser(HttpContext httpContext, User user)
    {
        // Clear prior session data before writing auth keys (mitigates session fixation).
        httpContext.Session.Clear();

        var session = httpContext.Session;
        session.SetInt32(UserIdKey, user.UserID);
        session.SetString(EmailKey, user.Email);
        session.SetString(RoleKey, user.Role.ToString());
        session.SetString(FullNameKey, user.FullName);
    }

    public static bool IsAuthenticated(HttpContext httpContext) =>
        httpContext.Session.GetInt32(UserIdKey) is not null;

    public static int? GetUserId(HttpContext httpContext) =>
        httpContext.Session.GetInt32(UserIdKey);

    public static string? GetEmail(HttpContext httpContext) =>
        httpContext.Session.GetString(EmailKey);

    public static string? GetFullName(HttpContext httpContext) =>
        httpContext.Session.GetString(FullNameKey);

    public static UserRole? GetUserRole(HttpContext httpContext)
    {
        var role = httpContext.Session.GetString(RoleKey);
        return Enum.TryParse<UserRole>(role, out var parsed) ? parsed : null;
    }

    public static bool IsAdmin(HttpContext httpContext) =>
        GetUserRole(httpContext) == UserRole.Admin;

    public static void Clear(HttpContext httpContext) =>
        httpContext.Session.Clear();
}
