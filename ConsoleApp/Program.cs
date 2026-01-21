using ConsoleApp.Controllers;
using ConsoleApp.MenuCore;
using ConsoleApp.MenuStates;
using StoreBLL.Helpers.Security;
using StoreBLL.Services;
using StoreDAL.Data;
using StoreDAL.Data.InitDataFactory;
using StoreDAL.Repository;

namespace ConsoleApp;

public static class Program
{
    public static void Main()
    {
        AbstractDataFactory dataFactory = new TestDataFactory();
        StoreDbFactory factory = new (dataFactory);
        StoreDbContext dbContext = factory.CreateContext();

        var session = new UserSession();

        var passwordHasher = new PasswordHasher();

        var userRepository = new UserRepository(dbContext);
        var productRepository = new ProductRepository(dbContext);
        var orderRepository = new CustomerOrderRepository(dbContext);
        var orderDetailRepository = new OrderDetailRepository(dbContext);

        var userService = new UserService(userRepository, passwordHasher);
        var productsService = new ProductService(productRepository);
        var customerOrderService = new CustomerOrderService(orderRepository, orderDetailRepository, productRepository);

        var productsMenuController = new ProductsMenuController(productsService);
        var productsListMenuController = new ProductsListMenuController(productsService, session, customerOrderService);
        var ordersMenuController = new OrdersMenuController(session, customerOrderService);
        var mainMenuController = new MainMenuController(session, userService, passwordHasher);

        var productsListMenu = new ProductsListMenu(session, productsListMenuController);
        var productsMenu = new ProductsMenu(session, productsMenuController, productsListMenu);
        var ordersMenu = new OrdersMenu(session, ordersMenuController);
        var mainMenu = new MainMenu(session, mainMenuController, productsMenu, ordersMenu);

        new MenuNavigator(mainMenu).Run();
    }
}