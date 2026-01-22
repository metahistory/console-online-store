using ConsoleApp.Controllers;
using ConsoleApp.MenuCore;

namespace ConsoleApp.MenuStates;

public class ProductsListMenu : AbstractMenu, IMenuScreen
{
    private readonly ProductsListMenuController controller;

    public ProductsListMenu(UserSession session, ProductsListMenuController controller)
        : base(session)
    {
        this.controller = controller;
    }

    public override string Title => $"Products (page: {this.controller.Page})";

    protected override void Load()
    {
        this.Items.Add(new MenuItem(
            "Prev Page",
            this.controller.PrevPage,
            ConsoleKey.LeftArrow));

        this.Items.Add(new MenuItem(
            "Next Page",
            this.controller.NextPage,
            ConsoleKey.RightArrow));

        this.Items.Add(new MenuItem(
            "Go Back",
            MenuResult.Back,
            ConsoleKey.Escape));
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
