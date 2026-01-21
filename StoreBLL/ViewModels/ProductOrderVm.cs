using StoreBLL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoreBLL.ViewModels;

public class ProductOrderVm
{
    public ProductModel Product { get; set; }

    public OrderDetailModel OrderDetail { get; set; }

    public OrderStateModel OrderState { get; set; }
}
