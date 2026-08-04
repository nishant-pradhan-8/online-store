using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using OnlineStore.Helpers;
using OnlineStore.Models;

namespace OnlineStore.Filters;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class SessionAuthorizeAttribute : Attribute, IAuthorizationFilter
{
    public string? Roles { get; set; }

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var httpContext = context.HttpContext;
        var returnUrl = $"{httpContext.Request.Path}{httpContext.Request.QueryString}";

        if (!SessionHelper.IsAuthenticated(httpContext))
        {
            context.Result = new RedirectToActionResult("Login", "Account", new { returnUrl });
            return;
        }

        if (string.IsNullOrWhiteSpace(Roles))
            return;

        var userRole = SessionHelper.GetUserRole(httpContext);
        if (userRole is null)
        {
            context.Result = new RedirectToActionResult("Login", "Account", new { returnUrl });
            return;
        }

        var allowedRoles = Roles
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(role => Enum.TryParse<UserRole>(role, out var parsed) ? parsed : (UserRole?)null)
            .Where(role => role is not null)
            .Select(role => role!.Value)
            .ToHashSet();

        if (!allowedRoles.Contains(userRole.Value))
            context.Result = new RedirectToActionResult("Login", "Account", new { returnUrl });
    }
}
