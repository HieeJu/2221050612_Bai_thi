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
        (IsPermissionManagedAction(controller, action) &&
         !IsAdministratorOnlyController(controller) &&
         allowedActions.Contains((controller, action)));

    public static bool IsAdministratorOnlyController(string controller) =>
        AdministratorOnlyControllers.Contains(controller);

    public static bool IsPermissionManagedAction(string controller, string action) =>
        !string.Equals(controller, "Lesson4", StringComparison.OrdinalIgnoreCase) ||
        (!string.Equals(action, "DemoViewBag", StringComparison.OrdinalIgnoreCase) &&
         !string.Equals(action, "Search", StringComparison.OrdinalIgnoreCase));
}
