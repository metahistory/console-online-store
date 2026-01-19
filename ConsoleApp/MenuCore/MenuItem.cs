namespace ConsoleApp.MenuCore;

public record MenuItem(string Text, Func<MenuResult> Action, ConsoleKey? CustomKey = null, params UserRole[] AllowedRoles)
{
    public bool IsAllowed(UserRole role) => this.AllowedRoles.Length == 0 || this.AllowedRoles.Contains(role);
}
