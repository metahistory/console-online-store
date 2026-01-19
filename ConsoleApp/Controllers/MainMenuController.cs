using ConsoleApp.MenuCore;

namespace ConsoleApp.Controllers;

public class MainMenuController
{
    public MenuResult Register()
    {
        Console.WriteLine("Register");
        return MenuResult.Stay();
    }

    public MenuResult Login()
    {
        Console.WriteLine("Login");
        return MenuResult.Stay();
    }

    public MenuResult Logout()
    {
        Console.WriteLine("Logout");
        return MenuResult.Stay();
    }
}
