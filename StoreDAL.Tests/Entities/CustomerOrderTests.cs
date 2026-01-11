using StoreDAL.Entities;
using StoreDAL.Tests.Entities.Base;

namespace StoreDAL.Tests.Entities;

public class CustomerOrderTests : ModelTestBase<CustomerOrder>
{
    [Test]
    public void IsPublicClass()
    {
        this.AssertThatClassIsPublic(false);
    }

    [Test]
    public void InheritsBaseEntity()
    {
        this.AssertThatClassInheritBaseEntity();
    }

    [TestCase("customer_orders")]
    public void HasTableAttribute(string tableName)
    {
        this.AssertThatHasTableAttribute(tableName);
    }

    [TestCase("Id", typeof(int), "id")]
    [TestCase("UserId", typeof(int), "customer_id")]
    [TestCase("OperationTime", typeof(string), "operation_time")]
    [TestCase("OrderStateId", typeof(int), "order_state_id")]
    [TestCase("User", typeof(User), null)]
    [TestCase("State", typeof(OrderState), null)]
    [TestCase("Details", typeof(IList<OrderDetail>), null)]
    public void HasProperty(string propertyName, Type propertyType, string? columnName)
    {
        _ = this.AssertThatClassHasProperty(propertyName, propertyType, columnName);
    }

    [TestCase("Id")]
    public void HasKeyAttribute(string propertyName)
    {
        this.AssertThatPropertyHasKeyAttribute(propertyName);
    }

    [TestCase("UserId", "User")]
    [TestCase("OrderStateId", "State")]
    public void HasForeignKeyAttribute(string propertyName, string navigationPropertyName)
    {
        this.AssertThatPropertyHasForeignKeyAttribute(propertyName, navigationPropertyName);
    }
}
