using StoreDAL.Entities;
using StoreDAL.Tests.Entities.Base;

namespace StoreDAL.Tests.Entities;

public class ProductTests : ModelTestBase<Product>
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

    [TestCase("products")]
    public void HasTableAttribute(string tableName)
    {
        this.AssertThatHasTableAttribute(tableName);
    }

    [TestCase("Id", typeof(int), "id")]
    [TestCase("TitleId", typeof(int), "product_title_id")]
    [TestCase("ManufacturerId", typeof(int), "manufacturer_id")]
    [TestCase("UnitPrice", typeof(decimal), "unit_price")]
    [TestCase("Description", typeof(string), "comment")]
    public void HasProperty(string propertyName, Type propertyType, string? columnName)
    {
        _ = this.AssertThatClassHasProperty(propertyName, propertyType, columnName);
    }

    [TestCase("Id")]
    public void HasKeyAttribute(string propertyName)
    {
        this.AssertThatPropertyHasKeyAttribute(propertyName);
    }

    [TestCase("TitleId", "Title")]
    [TestCase("ManufacturerId", "Manufacturer")]
    public void HasForeignKeyAttribute(string propertyName, string navigationPropertyName)
    {
        this.AssertThatPropertyHasForeignKeyAttribute(propertyName, navigationPropertyName);
    }
}
