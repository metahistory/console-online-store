using ConsoleApp.Controllers;
using ConsoleApp.MenuCore;

namespace ConsoleApp.MenuStates;

public class ProductsListMenu : AbstractMenu, IMenuScreen
{
    private readonly ProductsListMenuController controller;

    public ProductsListMenu(UserSession session, ProductsListMenuController controller)
        : base(session)
    {
        this.Items.Add(new MenuItem(
            "Prev Page",
            controller.PrevPage,
            ConsoleKey.LeftArrow));

        this.Items.Add(new MenuItem(
            "Next Page",
            controller.NextPage,
            ConsoleKey.RightArrow));

        this.Items.Add(new MenuItem(
            "Go Back",
            MenuResult.Back,
            ConsoleKey.Escape));

        this.controller = controller;
    }

    public override string Title => "Products List";

    protected override void RenderHeader()
    {
        Console.WriteLine($"{this.Title} (page: {this.controller.Page})");
    }

    protected override void RenderItems(IReadOnlyList<MenuItem> items)
    {
        base.RenderItems(this.controller.Items().ToList());
        base.RenderItems(items);
    }

    protected override MenuResult ResolveInput(IReadOnlyList<MenuItem> items, ConsoleKey key)
    {
        var customItem = this.ResolveCustomKey(items, key);
        if (customItem != null)
        {
            return customItem.Action();
        }

        var numericItem = this.ResolveNumericKey(this.controller.Items().ToList(), key);

        if (numericItem != null)
        {
            return numericItem.Action();
        }

        return MenuResult.Stay();
    }
}
