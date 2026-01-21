namespace StoreBLL.Models;

public class OrderDetailModel : AbstractModel
{
    public OrderDetailModel(int id)
        : base(id)
    {
    }

    public int OrderId { get; set; }

    public int ProductId { get; set; }

    public decimal Price { get; set; }

    public int ProductAmount { get; set; }
}
