using DemoMVC.Data;
using DemoMVC.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DemoMVC.Authorization;

public interface IActionPermissionService
{
    Task<ActionPermissionSnapshot> GetSnapshotAsync(HttpContext httpContext);
}

public sealed class ActionPermissionService(
    ApplicationDbContext context,
    UserManager<ApplicationUser> userManager) : IActionPermissionService
{
    private static readonly object SnapshotItemKey = new();

    public async Task<ActionPermissionSnapshot> GetSnapshotAsync(HttpContext httpContext)
    {
        if (httpContext.Items.TryGetValue(SnapshotItemKey, out var cached) &&
            cached is ActionPermissionSnapshot snapshot)
        {
            return snapshot;
        }

        var principal = httpContext.User;
        if (principal.Identity?.IsAuthenticated != true)
        {
            return Cache(httpContext, new ActionPermissionSnapshot(
                isAdministrator: false,
                new HashSet<(string Controller, string Action)>()));
        }

        var user = await userManager.GetUserAsync(principal)
            ?? throw new InvalidOperationException("Authenticated user was not found.");
        var roleNames = await userManager.GetRolesAsync(user);
        if (roleNames.Contains("Admin", StringComparer.Ordinal))
        {
            return Cache(httpContext, new ActionPermissionSnapshot(
                isAdministrator: true,
                new HashSet<(string Controller, string Action)>()));
        }

        var grantedActions = await context.RoleActionPermissions
            .Where(permission => roleNames.Contains(permission.Role.Name!))
            .Select(permission => new
            {
                permission.ControllerAction.Controller,
                permission.ControllerAction.Action
            })
            .ToListAsync();

        return Cache(httpContext, new ActionPermissionSnapshot(
            isAdministrator: false,
            grantedActions
                .Select(action => (action.Controller, action.Action))
                .ToHashSet()));
    }

    private static ActionPermissionSnapshot Cache(
        HttpContext httpContext,
        ActionPermissionSnapshot snapshot)
    {
        httpContext.Items[SnapshotItemKey] = snapshot;
        return snapshot;
    }
}
