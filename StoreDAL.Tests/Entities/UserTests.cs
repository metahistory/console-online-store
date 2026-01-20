using StoreDAL.Entities;
using StoreDAL.Models;
using StoreDAL.Tests.Entities.Base;

namespace StoreDAL.Tests.Entities;

[TestFixture]
public class UserTests : ModelTestBase<User>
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

    [TestCase("users")]
    public void HasTableAttribute(string tableName)
    {
        this.AssertThatHasTableAttribute(tableName);
    }

    [TestCase("Id", typeof(int), "id")]
    [TestCase("Name", typeof(string), "first_name")]
    [TestCase("LastName", typeof(string), "last_name")]
    [TestCase("Login", typeof(string), "login")]
    [TestCase("Password", typeof(string), "Password")]
    [TestCase("RoleId", typeof(int), "user_role_id")]
    [TestCase("Role", typeof(UserRoles), null)]
    public void HasProperty(string propertyName, Type propertyType, string? columnName)
    {
        _ = this.AssertThatClassHasProperty(propertyName, propertyType, columnName);
    }

    [TestCase("Id")]
    public void HasKeyAttribute(string propertyName)
    {
        this.AssertThatPropertyHasKeyAttribute(propertyName);
    }

    [TestCase("RoleId", "Role")]
    public void HasForeignKeyAttribute(string propertyName, string navigationPropertyName)
    {
        this.AssertThatPropertyHasForeignKeyAttribute(propertyName, navigationPropertyName);
    }
}
