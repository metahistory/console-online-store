using ConsoleApp.Controllers;
using ConsoleApp.MenuCore;
using StoreDAL.Enums;

namespace ConsoleApp.MenuStates;

public class MainMenu : AbstractMenu
{
    private readonly MainMenuController mainMenuController;
    private readonly ProductsMenu productsMenu;
    private readonly OrdersMenu ordersMenu;

    public MainMenu(UserSession session, MainMenuController mainMenuController, ProductsMenu productsMenu, OrdersMenu ordersMenu)
        : base(session)
    {
        this.mainMenuController = mainMenuController;
        this.productsMenu = productsMenu;
        this.ordersMenu = ordersMenu;
    }

    public override string Title => "Main Menu";

    protected override void Load()
    {
        this.Items =
        [
            new MenuItem(
                "Login",
                mainMenuController.Login,
                null,
                UserRoles.Guest),
            new MenuItem(
                "Register",
                mainMenuController.Register,
                null,
                UserRoles.Guest),
            new MenuItem(
                "Products",
                () => MenuResult.Navigate(productsMenu),
                null,
                UserRoles.Guest,
                UserRoles.Registered,
                UserRoles.Admin),
            new MenuItem(
                "Orders",
                () => MenuResult.Navigate(ordersMenu),
                null,
                UserRoles.Registered,
                UserRoles.Admin),
            new MenuItem(
                "Logout",
                mainMenuController.Logout,
                null,
                UserRoles.Registered,
                UserRoles.Admin)
        ];
    }
}
