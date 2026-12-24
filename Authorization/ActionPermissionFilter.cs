using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace DemoMVC.Authorization;

public sealed class ActionPermissionFilter(
    IActionPermissionService permissionService) : IAsyncAuthorizationFilter
{
    public async Task OnAuthorizationAsync(AuthorizationFilterContext filterContext)
    {
        if (filterContext.ActionDescriptor.EndpointMetadata.OfType<IAllowAnonymous>().Any())
        {
            return;
        }

        var principal = filterContext.HttpContext.User;
        if (principal.Identity?.IsAuthenticated != true)
        {
            filterContext.Result = new ChallengeResult();
            return;
        }

        if (filterContext.RouteData.Values["controller"]?.ToString() == "Account" &&
            filterContext.RouteData.Values["action"]?.ToString() == "Logout")
        {
            return;
        }

        var controller = filterContext.RouteData.Values["controller"]?.ToString();
        var action = filterContext.RouteData.Values["action"]?.ToString();
        if (string.IsNullOrWhiteSpace(controller) || string.IsNullOrWhiteSpace(action))
        {
            filterContext.Result = new ForbidResult();
            return;
        }

        var permissions = await permissionService.GetSnapshotAsync(filterContext.HttpContext);
        if (!permissions.CanAccess(controller, action))
        {
            filterContext.Result = new ForbidResult();
        }
    }
}
