using OnlineStore.Models;

namespace OnlineStore.Helpers;

public static class SessionHelper
{
    private const string UserIdKey = "UserID";
    private const string UsernameKey = "Username";
    private const string RoleKey = "Role";
    private const string FullNameKey = "FullName";

    public static void SetUser(HttpContext httpContext, User user)
    {
        var session = httpContext.Session;
        session.SetInt32(UserIdKey, user.UserID);
        session.SetString(UsernameKey, user.Username);
        session.SetString(RoleKey, user.Role);
        session.SetString(FullNameKey, user.FullName);
    }

    public static bool IsAuthenticated(HttpContext httpContext) =>
        httpContext.Session.GetInt32(UserIdKey) is not null;

    public static int? GetUserId(HttpContext httpContext) =>
        httpContext.Session.GetInt32(UserIdKey);

    public static string? GetUsername(HttpContext httpContext) =>
        httpContext.Session.GetString(UsernameKey);

    public static string? GetFullName(HttpContext httpContext) =>
        httpContext.Session.GetString(FullNameKey);

    public static string? GetRole(HttpContext httpContext) =>
        httpContext.Session.GetString(RoleKey);

    public static bool IsAdmin(HttpContext httpContext) =>
        GetRole(httpContext) == "Admin";

    public static void Clear(HttpContext httpContext) =>
        httpContext.Session.Clear();
}
