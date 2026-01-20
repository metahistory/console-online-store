using StoreDAL.Entities;
using StoreDAL.Models;
using StoreDAL.Tests.Entities.Base;

namespace StoreDAL.Tests.Entities;

[TestFixture]
public class UserRolesTests : ModelTestBase<UserRoles>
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

    [TestCase("user_roles")]
    public void HasTableAttribute(string tableName)
    {
        this.AssertThatHasTableAttribute(tableName);
    }

    [TestCase("Id", typeof(int), "id")]
    [TestCase("RoleName", typeof(string), "user_role_name")]
    [TestCase("User", typeof(IList<User>), null)]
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
