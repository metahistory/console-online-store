using StoreDAL.Enums;

namespace ConsoleApp.MenuCore;

public record MenuItem(string Text, Func<MenuResult> Action, ConsoleKey? CustomKey = null, params UserRoles[] AllowedRoles)
{
    public bool IsAllowed(UserRoles role) => this.AllowedRoles.Length == 0 || this.AllowedRoles.Contains(role);
}
