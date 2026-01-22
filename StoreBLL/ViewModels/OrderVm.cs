using StoreBLL.Models;

namespace StoreBLL.ViewModels;

public class OrderVm
{
    public ProductModel Product { get; set; }

    public OrderDetailModel OrderDetail { get; set; }

    public OrderStateModel OrderState { get; set; }
}
