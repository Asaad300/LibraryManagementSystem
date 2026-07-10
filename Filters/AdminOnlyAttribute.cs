using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace LibraryManagementSystem.Filters;

/// <summary>
/// Restricts an action or controller to users whose session role is "Admin".
/// Students (or unauthenticated users) are redirected to /Account/AccessDenied.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false)]
public sealed class AdminOnlyAttribute : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var session = context.HttpContext.Session;
        var role    = session.GetString("MemberRole");

        if (string.IsNullOrEmpty(role))
        {
            // Not logged in at all
            context.Result = new RedirectToActionResult("Login", "Account", null);
            return;
        }

        if (!string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase))
        {
            // Logged in but not admin
            context.Result = new RedirectToActionResult("AccessDenied", "Account", null);
        }

        base.OnActionExecuting(context);
    }
}
