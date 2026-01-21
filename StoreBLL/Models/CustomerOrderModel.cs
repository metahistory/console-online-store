namespace StoreBLL.Models;

public class CustomerOrderModel : AbstractModel
{
    public CustomerOrderModel(int id)
        : base(id)
    {
    }

    public int UserId { get; set; }

    public string OperationTime { get; set; }

    public int OrderStateId { get; set; }
}
