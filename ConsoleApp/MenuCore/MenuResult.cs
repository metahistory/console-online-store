namespace ConsoleApp.MenuCore;

public record MenuResult(
    MenuActionType Action,
    IMenuScreen? Target = null,
    object? Parameter = null)
{
    public static MenuResult Stay() => new (MenuActionType.Stay);
    public static MenuResult Back() => new (MenuActionType.Back);
    public static MenuResult Exit() => new (MenuActionType.Exit);
    public static MenuResult Navigate(IMenuScreen menu, object? parameter = null)
        => new (MenuActionType.Navigate, menu, parameter);
}
