using ConsoleApp.Helpers;
using ConsoleApp.MenuCore;
using StoreBLL.Helpers.Security;
using StoreBLL.Models;
using StoreBLL.Services;
using StoreDAL.Enums;

namespace ConsoleApp.Controllers;

public class MainMenuController
{
    private readonly UserSession session;
    private readonly UserService userService;
    private readonly IPasswordHasher passwordHasher;

    public MainMenuController(UserSession session, UserService userService, IPasswordHasher passwordHasher)
    {
        this.session = session;
        this.userService = userService;
        this.passwordHasher = passwordHasher;
    }

    public MenuResult Register()
    {
        var userModel = InputHelper.ReadRegisterUserModel();

        userModel.RoleId = (int)UserRoles.Registered;

        var user = this.userService.GetByLogin(userModel.Login);

        if (user != null)
        {
            Console.WriteLine("User with the login already exists! Press any key to continue...");
            Console.ReadKey();
            return MenuResult.Stay();
        }

        this.userService.Add(userModel);

        user = this.userService.GetByLogin(userModel.Login);

        this.session.Login((UserModel)user);

        Console.WriteLine("Successfully registered. Press any key to continue...");

        return MenuResult.Stay();
    }

    public MenuResult Login()
    {
        var userModel = InputHelper.ReadLoginUserModel();

        ArgumentNullException.ThrowIfNull(userModel);
        ArgumentNullException.ThrowIfNull(userModel.Login);
        ArgumentNullException.ThrowIfNull(userModel.Password);

        if (this.userService.GetByLogin(userModel.Login) is not UserModel user)
        {
            Console.WriteLine("User with login does not exists! Press any key to continue...");
            Console.ReadKey();
            return MenuResult.Stay();
        }

        string passwordHash = this.passwordHasher.GenerateHash(userModel.Password);

        if (passwordHash != user.Password)
        {
            Console.WriteLine("Wrong Password! Press any key to continue...");
            Console.ReadKey();
            return MenuResult.Stay();
        }

        this.session.Login(user);

        Console.WriteLine("Successfully logged!. Press any key to continue...");
        Console.ReadKey();

        return MenuResult.Stay();
    }

    public MenuResult Logout()
    {
        this.session.Logout();
        return MenuResult.Stay();
    }
}
