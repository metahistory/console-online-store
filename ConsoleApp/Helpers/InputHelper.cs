namespace ConsoleApp.Helpers;
using System;
using System.Globalization;
using StoreBLL.Models;

internal static class InputHelper
{
    public static CategoryModel ReadCategoryiModel()
    {
        throw new NotImplementedException();
    }

    public static ManufacturerModel ReadManufacturerModel()
    {
        throw new NotImplementedException();
    }

    public static OrderStateModel ReadOrderStateModel()
    {
        Console.WriteLine("Input State Id");
        var id = int.Parse(Console.ReadLine() !, CultureInfo.InvariantCulture);
        Console.WriteLine("Input State Name");
        var name = Console.ReadLine();
        ArgumentNullException.ThrowIfNull(name);
        return new OrderStateModel(id, name);
    }

    public static UserRoleModel ReadUserRoleModel()
    {
        Console.WriteLine("Input User Role Id");
        var id = int.Parse(Console.ReadLine() !, CultureInfo.InvariantCulture);
        Console.WriteLine("Input User Role Name");
        var name = Console.ReadLine();
        ArgumentNullException.ThrowIfNull(name);
        return new UserRoleModel(id, name);
    }

    public static UserModel ReadRegisterUserModel()
    {
        string name = ConsoleInputRequired("Input User Name:");
        string lastName = ConsoleInputRequired("Input User Last Name:");
        string login = ConsoleInputRequired("Input User Login:");
        string password = ConsoleInputRequired("Input User Password:");

        return new UserModel(0)
        {
            Name = name,
            LastName = lastName,
            Login = login,
            Password = password,
        };
    }

    public static UserModel ReadLoginUserModel()
    {
        string login = ConsoleInputRequired("Input User Login:");
        string password = ConsoleInputRequired("Input User Password:");

        return new UserModel(0)
        {
            Login = login,
            Password = password,
        };
    }

    public static string? ConsoleInput(string message)
    {
        Console.WriteLine(message);
        string? input = Console.ReadLine();
        return input;
    }

    public static string ConsoleInputRequired(string message)
    {
        string? input = null;

        while (string.IsNullOrEmpty(input))
        {
            Console.WriteLine(message);
            input = Console.ReadLine();
        }

        return input;
    }
}
