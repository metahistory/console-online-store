using ConsoleApp.MenuCore;
using StoreDAL.Enums;

namespace ConsoleApp.MenuStates;

public class ProductsMenu : AbstractMenu, IMenuScreen
{
    private readonly ProductsListMenu productsListMenu;

    public ProductsMenu(UserSession session, ProductsListMenu productsListMenu)
        : base(session)
    {
        this.productsListMenu = productsListMenu;
    }

    public override string Title => "Products Menu";

    protected override void Load()
    {
        this.Items =
        [
            new MenuItem(
                "Show Products",
                () => MenuResult.Navigate(this.productsListMenu),
                null,
                UserRoles.Guest,
                UserRoles.Registered,
                UserRoles.Admin),
        new MenuItem(
            "Go Back",
            MenuResult.Back,
            ConsoleKey.Escape)
        ];
    }
}
