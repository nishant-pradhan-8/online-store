using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using OnlineStore.Helpers;

namespace OnlineStore.Filters;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class SessionAuthorizeAttribute : Attribute, IAuthorizationFilter
{
    public string? Roles { get; set; }

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var httpContext = context.HttpContext;

        if (!SessionHelper.IsAuthenticated(httpContext))
        {
            context.Result = new RedirectToActionResult("Login", "Account", null);
            return;
        }

        if (string.IsNullOrWhiteSpace(Roles))
            return;

        var userRole = SessionHelper.GetRole(httpContext);
        var allowedRoles = Roles.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        if (userRole is null || !allowedRoles.Contains(userRole))
            context.Result = new RedirectToActionResult("Login", "Account", null);
    }
}
