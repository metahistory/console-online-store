using ConsoleApp.Controllers;
using ConsoleApp.MenuCore;
using StoreDAL.Enums;

namespace ConsoleApp.MenuStates;

public class ProductsMenu : AbstractMenu, IMenuScreen
{
    public ProductsMenu(UserSession session, ProductsMenuController productsMenuController, ProductsListMenu productsListMenu)
        : base(session)
    {
        this.Items.Add(new MenuItem(
            "Show Products",
            () => MenuResult.Navigate(productsListMenu),
            null,
            UserRoles.Guest,
            UserRoles.Registered,
            UserRoles.Admin));

        this.Items.Add(new MenuItem(
            "Go Back",
            MenuResult.Back,
            ConsoleKey.Escape));
    }

    public override string Title => "Products Menu";
}
