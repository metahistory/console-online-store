using StoreDAL.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection;

namespace StoreDAL.Tests.Entities.Base;

public abstract class ModelTestBase<T>
    where T : class
{
    private Type? classType;

    protected Type ClassType => classType!;

    [SetUp]
    public void SetUp()
    {
        classType = typeof(T);
    }

    protected void AssertThatClassIsPublic(bool isSealed)
    {
        Assert.That(ClassType.IsClass, Is.True);
        Assert.That(ClassType.IsPublic, Is.True);
        Assert.That(ClassType.IsAbstract, Is.False);
        Assert.That(ClassType.IsSealed, isSealed ? Is.True : Is.False);
    }

    protected void AssertThatClassInheritBaseEntity()
    {
        Assert.That(ClassType.BaseType, Is.EqualTo(typeof(BaseEntity)));
    }

    protected PropertyInfo AssertThatClassHasProperty(string propertyName, Type expectedPropertyType, string? columnName)
    {
        var propertyInfo = ClassType.GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public);

        Assert.That(propertyInfo, Is.Not.Null);
        Assert.That(propertyInfo!.PropertyType, Is.EqualTo(expectedPropertyType));

        Assert.That(propertyInfo!.GetMethod!.IsPublic, Is.True);
        Assert.That(propertyInfo!.SetMethod!.IsPublic, Is.True);

        if (columnName is not null)
        {
            var columnAttribute = propertyInfo!.GetCustomAttribute<ColumnAttribute>();
            Assert.That(columnAttribute, Is.Not.Null);
            Assert.That(columnAttribute!.Name, Is.EqualTo(columnName));
        }

        return propertyInfo!;
    }

    protected void AssertThatHasTableAttribute(string tableName)
    {
        var tableAttribute = ClassType.GetCustomAttribute<TableAttribute>();
        Assert.That(tableAttribute, Is.Not.Null);
        Assert.That(tableAttribute!.Name, Is.EqualTo(tableName));
    }

    protected void AssertThatPropertyHasKeyAttribute(string propertyName)
    {
        var propertyInfo = ClassType.GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public);
        Assert.That(propertyInfo, Is.Not.Null);

        var keyAttribute = propertyInfo!.GetCustomAttribute<KeyAttribute>();
        Assert.That(keyAttribute, Is.Not.Null);
    }

    protected void AssertThatPropertyHasForeignKeyAttribute(string propertyName, string navigationProperty)
    {
        var propertyInfo = ClassType.GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public);
        Assert.That(propertyInfo, Is.Not.Null);

        var foreignKeyAttribute = propertyInfo!.GetCustomAttribute<ForeignKeyAttribute>();
        Assert.That(foreignKeyAttribute, Is.Not.Null);
        Assert.That(foreignKeyAttribute!.Name, Is.EqualTo(navigationProperty));
    }
}
