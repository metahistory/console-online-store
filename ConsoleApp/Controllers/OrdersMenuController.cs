using ConsoleApp.MenuCore;
using ConsoleApp.MenuStates;
using StoreBLL.Services;

namespace ConsoleApp.Controllers;

public class OrdersMenuController
{
    private readonly UserSession session;
    private readonly CustomerOrderService orderService;
    private readonly OrderDetailsMenu orderDetailsMenu;

    public OrdersMenuController(UserSession session, CustomerOrderService orderService, OrderDetailsMenu orderDetailsMenu)
    {
        this.session = session;
        this.orderService = orderService;
        this.orderDetailsMenu = orderDetailsMenu;
    }

    public IEnumerable<MenuItem> Items()
    {
        ArgumentNullException.ThrowIfNull(this.session.User);

        var result = this.orderService.GetOrders(this.session.User.Id);

        foreach (var item in result)
        {
            yield return new MenuItem(
                $"{item.Product.Title} x{item.OrderDetail.ProductAmount} Status: {item.OrderState.StateName}",
                () => MenuResult.Navigate(this.orderDetailsMenu, item.OrderDetail.OrderId),
                null);
        }
    }
}
