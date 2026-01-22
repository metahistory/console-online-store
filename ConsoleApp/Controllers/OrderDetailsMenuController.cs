using StoreBLL.Services;
using StoreBLL.ViewModels;
using StoreDAL.Enums;

namespace ConsoleApp.Controllers;

public class OrderDetailsMenuController
{
    private readonly CustomerOrderService orderService;

    public OrderDetailsMenuController(CustomerOrderService orderService)
    {
        this.orderService = orderService;
    }

    public OrderVm? Order { get; set; }

    public bool IsConfirmDeliveryOptionAvailable
    {
        get
        {
            if (this.Order == null)
            {
                return false;
            }

            return this.Order.OrderState.Id == (int)OrderStates.DeliveredToClient;
        }
    }

    public bool IsCancelOrderOptionAvailable
    {
        get
        {
            if (this.Order == null)
            {
                return false;
            }

            OrderStates[] states =
            [
                OrderStates.NewOrder,
                OrderStates.DeliveredToClient
            ];

            return states.Any(s => (int)s == this.Order.OrderState.Id);
        }
    }

    public OrderVm GetOrder(int orderId)
    {
        return this.orderService.GetOrder(orderId);
    }
}
