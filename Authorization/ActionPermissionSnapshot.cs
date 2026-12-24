namespace DemoMVC.Authorization;

public sealed class ActionPermissionSnapshot
{
    private static readonly HashSet<string> AdministratorOnlyControllers =
        new(StringComparer.OrdinalIgnoreCase) { "Role", "UserRole", "Permission" };

    private readonly IReadOnlySet<(string Controller, string Action)> allowedActions;

    public ActionPermissionSnapshot(
        bool isAdministrator,
        IReadOnlySet<(string Controller, string Action)> allowedActions)
    {
        IsAdministrator = isAdministrator;
        this.allowedActions = allowedActions;
    }

    public bool IsAdministrator { get; }

    public bool CanAccess(string controller, string action) =>
        IsAdministrator ||
        (!IsAdministratorOnlyController(controller) && allowedActions.Contains((controller, action)));

    public static bool IsAdministratorOnlyController(string controller) =>
        AdministratorOnlyControllers.Contains(controller);
}
