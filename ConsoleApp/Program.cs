using ConsoleApp.Controllers;
using ConsoleApp.MenuCore;
using StoreDAL.Data;
using StoreDAL.Data.InitDataFactory;

namespace ConsoleApp;

public static class Program
{
    public static void Main()
    {
        AbstractDataFactory dataFactory = new TestDataFactory();
        StoreDbFactory factory = new (dataFactory);
        StoreDbContext dbContext = factory.CreateContext();

        var session = new UserSession();

        var mainMenuController = new MainMenuController();

        var mainMenu = new MainMenuScreen(session, mainMenuController);

        new MenuNavigator(mainMenu).Run();
    }
}