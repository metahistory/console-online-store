using ConsoleApp.Controllers;
using ConsoleApp.MenuCore;

namespace ConsoleApp.MenuStates;

public class OrdersMenu : AbstractMenu
{
    private readonly OrdersMenuController controller;

    public OrdersMenu(UserSession session, OrdersMenuController controller)
        : base(session)
    {
        this.controller = controller;
    }

    public override string Title => "Orders Menu";

    protected override void Load()
    {
        this.Items =
        [
            new MenuItem(
            "Go Back",
            MenuResult.Back,
            ConsoleKey.Escape)
        ];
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
