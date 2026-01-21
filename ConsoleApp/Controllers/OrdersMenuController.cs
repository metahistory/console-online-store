using ConsoleApp.MenuCore;
using ConsoleApp.MenuStates;
using StoreBLL.Models;
using StoreBLL.Services;
using StoreBLL.ViewModels;

namespace ConsoleApp.Controllers;

public class OrdersMenuController
{
    private readonly UserSession session;
    private readonly CustomerOrderService orderService;

    public OrdersMenuController(UserSession session, CustomerOrderService orderService)
    {
        this.session = session;
        this.orderService = orderService;
    }

    public IEnumerable<MenuItem> Items()
    {
        ArgumentNullException.ThrowIfNull(this.session.User);

        var result = this.orderService.GetOrders(this.session.User.Id);

        foreach (var item in result)
        {
            yield return new MenuItem(
                $"{item.Product.Title} x{item.OrderDetail.ProductAmount} Status: {item.OrderState.StateName}",
                () => this.NavigateToOrderDetails(item),
                null);
        }
    }

    private MenuResult NavigateToOrderDetails(ProductOrderVm productOrder)
    {
        var menu = new OrderDetailsMenu(this.session, new OrderDetailsMenuController(productOrder, orderService));
        return MenuResult.Navigate(menu);
    }
}
