using ConsoleApp.Controllers;
using ConsoleApp.MenuCore;

namespace ConsoleApp;

public class MainMenuScreen : MenuScreenBase
{
    public override string Title => "Main Menu";

    public MainMenuScreen(UserSession session, MainMenuController mainMenuController)
        : base(session)
    {
        this.Items.Add(new MenuItem(
            "Login",
            mainMenuController.Login,
            null,
            UserRole.Guest));

        this.Items.Add(new MenuItem(
            "Register",
            mainMenuController.Register,
            null,
            UserRole.Guest));

        this.Items.Add(new MenuItem(
            "Products",
            mainMenuController.Logout,
            null,
            UserRole.RegisteredUser,
            UserRole.Admin));
    }
}
