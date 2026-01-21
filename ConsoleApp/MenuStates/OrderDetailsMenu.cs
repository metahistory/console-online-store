using ConsoleApp.Controllers;
using ConsoleApp.MenuCore;
using StoreBLL.Services;
using StoreDAL.Enums;

namespace ConsoleApp.MenuStates;

public class OrderDetailsMenu : AbstractMenu
{
    public OrderDetailsMenu(UserSession session, OrderDetailsMenuController controller)
        : base(session)
    {
        if (controller.IsCancelOrderOptionAvailable)
        {
            this.Items.Add(new MenuItem(
                "Cancel Order",
                MenuResult.Stay,
                null,
                UserRoles.Registered,
                UserRoles.Admin));
        }

        if (controller.IsConfirmDeliveryOptionAvailable)
        {
            this.Items.Add(new MenuItem(
                "Confirm Delivery",
                MenuResult.Stay,
                null,
                UserRoles.Registered,
                UserRoles.Admin));
        }

        this.Items.Add(new MenuItem(
            "Go Back",
            MenuResult.Back,
            ConsoleKey.Escape));
    }

    public override string Title => "Order Details";
}
