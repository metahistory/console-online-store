using StoreBLL.Services;
using StoreBLL.ViewModels;
using StoreDAL.Enums;

namespace ConsoleApp.Controllers;

public class OrderDetailsMenuController
{
    private readonly CustomerOrderService orderService;

    public OrderDetailsMenuController(ProductOrderVm productOrder, CustomerOrderService orderService)
    {
        this.Order = productOrder;
        this.orderService = orderService;
    }

    public ProductOrderVm Order { get; set; }

    public bool IsConfirmDeliveryOptionAvailable
    {
        get
        {
            return this.Order.OrderState.Id == (int)OrderStates.DeliveredToClient;
        }
    }

    public bool IsCancelOrderOptionAvailable
    {
        get
        {
            OrderStates[] states =
            [
                OrderStates.NewOrder,
                OrderStates.DeliveredToClient
            ];

            return states.Any(s => (int)s == this.Order.OrderState.Id);
        }
    }
}
