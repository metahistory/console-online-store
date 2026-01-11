using StoreDAL.Entities;
using StoreDAL.Tests.Entities.Base;

namespace StoreDAL.Tests.Entities;

public class CategoryTests : ModelTestBase<Category>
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

    [TestCase("categories")]
    public void HasTableAttribute(string tableName)
    {
        this.AssertThatHasTableAttribute(tableName);
    }

    [TestCase("Id", typeof(int), "id")]
    [TestCase("Name", typeof(string), "category_name")]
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
