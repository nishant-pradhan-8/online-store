using OnlineStore.Models;

namespace OnlineStore.Helpers;

public static class SessionHelper
{
    public const string UserIdKey = "UserID";
    public const string UsernameKey = "Username";
    public const string UserRoleKey = "UserRole";
    public const string FullNameKey = "FullName";

    public static void SetUserSession(ISession session, User user)
    {
        session.SetInt32(UserIdKey, user.UserID);
        session.SetString(UsernameKey, user.Username);
        session.SetString(UserRoleKey, user.Role);
        session.SetString(FullNameKey, user.FullName);
    }

    public static void ClearUserSession(ISession session)
    {
        session.Clear();
    }
}
