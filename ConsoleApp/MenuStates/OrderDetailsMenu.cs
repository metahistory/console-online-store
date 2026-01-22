using ConsoleApp.Controllers;
using ConsoleApp.MenuCore;
using StoreBLL.Services;
using StoreDAL.Enums;

namespace ConsoleApp.MenuStates;

public class OrderDetailsMenu : AbstractMenu, IInitializableMenu
{
    private readonly OrderDetailsMenuController controller;
    private int orderId;

    public OrderDetailsMenu(UserSession session, OrderDetailsMenuController controller)
        : base(session)
    {
        this.controller = controller;
    }

    public override string Title => "Order Details";

    public void Initialize(object? parameter)
    {
        this.orderId = (int)parameter;
    }

    protected override void Load()
    {

        var order = this.controller.GetOrder(this.orderId);

        if (order != null)
        {
            Console.WriteLine($"{order.Product.Title} {order.OrderDetail.Price:C} x{order.OrderDetail.ProductAmount} Status: {order.OrderState.StateName}");
        }

        if (this.controller.IsCancelOrderOptionAvailable)
        {
            this.Items.Add(new MenuItem(
                "Cancel Order",
                MenuResult.Stay,
                null,
                UserRoles.Registered,
                UserRoles.Admin));
        }

        if (this.controller.IsConfirmDeliveryOptionAvailable)
        {
            this.Items.Add(new MenuItem(
                "Confirm Delivery",
                MenuResult.Stay,
                null,
                UserRoles.Registered,
                UserRoles.Admin));
        }

        this.Items =
        [
            new MenuItem(
                "Go Back",
                MenuResult.Back,
                ConsoleKey.Escape)
        ];
    }
}
