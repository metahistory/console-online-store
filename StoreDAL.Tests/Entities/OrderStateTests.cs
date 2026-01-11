using StoreDAL.Entities;
using StoreDAL.Tests.Entities.Base;

namespace StoreDAL.Tests.Entities;

public class OrderStateTests : ModelTestBase<OrderState>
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

    [TestCase("order_states")]
    public void HasTableAttribute(string tableName)
    {
        this.AssertThatHasTableAttribute(tableName);
    }

    [TestCase("Id", typeof(int), "id")]
    [TestCase("StateName", typeof(string), "state_name")]
    public void HasProperty(string propertyName, Type propertyType, string? columnName)
    {
        _ = this.AssertThatClassHasProperty(propertyName, propertyType, columnName);
    }

    [TestCase("Id")]
    public void HasKeyAttribute(string propertyName)
    {
        this.AssertThatPropertyHasKeyAttribute(propertyName);
    }
}
