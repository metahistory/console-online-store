using System.ComponentModel.DataAnnotations.Schema;

namespace StoreDAL.Entities;

[Table("customer_orders")]
public class CustomerOrder : BaseEntity
{
    public CustomerOrder()
     : base()
    {
    }

    public CustomerOrder(int id, string operationTime, int userId, int orderStateId)
        : base(id)
    {
        this.OperationTime = operationTime;
        this.UserId = userId;
        this.OrderStateId = orderStateId;
    }

    [Column("customer_id")]
    [ForeignKey(nameof(User))]
    public int UserId { get; set; }

    [Column("operation_time")]
    public string OperationTime { get; set; }

    [Column("order_state_id")]
    [ForeignKey(nameof(State))]
    public int OrderStateId { get; set; }

    public User User { get; set; }

    public OrderState State { get; set; }

    public virtual IList<OrderDetail> Details { get; set; }
}