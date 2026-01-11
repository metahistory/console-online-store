using StoreDAL.Entities;
using StoreDAL.Tests.Entities.Base;

namespace StoreDAL.Tests.Entities;

public class OrderDetailTests : ModelTestBase<OrderDetail>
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

    [TestCase("customer_order_details")]
    public void HasTableAttribute(string tableName)
    {
        this.AssertThatHasTableAttribute(tableName);
    }

    [TestCase("Id", typeof(int), "id")]
    [TestCase("OrderId", typeof(int), "customer_order_id")]
    [TestCase("ProductId", typeof(int), "product_id")]
    [TestCase("Price", typeof(decimal), "price")]
    [TestCase("ProductAmount", typeof(int), "product_amount")]
    public void HasProperty(string propertyName, Type propertyType, string? columnName)
    {
        _ = this.AssertThatClassHasProperty(propertyName, propertyType, columnName);
    }

    [TestCase("Id")]
    public void HasKeyAttribute(string propertyName)
    {
        this.AssertThatPropertyHasKeyAttribute(propertyName);
    }

    [TestCase("OrderId", "Order")]
    [TestCase("ProductId", "Product")]
    public void HasForeignKeyAttribute(string propertyName, string navigationPropertyName)
    {
        this.AssertThatPropertyHasForeignKeyAttribute(propertyName, navigationPropertyName);
    }
}
