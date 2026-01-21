using ConsoleApp.Controllers;
using ConsoleApp.MenuCore;
using StoreDAL.Enums;

namespace ConsoleApp.MenuStates;

public class MainMenu : AbstractMenu
{
    public MainMenu(UserSession session, MainMenuController mainMenuController, ProductsMenu productsMenu, OrdersMenu ordersMenu)
        : base(session)
    {
        this.Items.Add(new MenuItem(
            "Login",
            mainMenuController.Login,
            null,
            UserRoles.Guest));

        this.Items.Add(new MenuItem(
            "Register",
            mainMenuController.Register,
            null,
            UserRoles.Guest));

        this.Items.Add(new MenuItem(
            "Products",
            () => MenuResult.Navigate(productsMenu),
            null,
            UserRoles.Guest,
            UserRoles.Registered,
            UserRoles.Admin));

        this.Items.Add(new MenuItem(
            "Orders",
            () => MenuResult.Navigate(ordersMenu),
            null,
            UserRoles.Registered,
            UserRoles.Admin));

        this.Items.Add(new MenuItem(
            "Logout",
            mainMenuController.Logout,
            null,
            UserRoles.Registered,
            UserRoles.Admin));
    }

    public override string Title => "Main Menu";
}
