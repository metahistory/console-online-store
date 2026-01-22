using ConsoleApp.Helpers;
using ConsoleApp.MenuCore;
using StoreBLL.Models;
using StoreBLL.Services;
using StoreBLL.ViewModels;

namespace ConsoleApp.Controllers;

/// <summary>
/// Controller for managing product details menu operations.
/// </summary>
public class ProductDetailsMenuController
{
    private readonly UserSession session;
    private readonly CustomerOrderService customerOrderService;
    private readonly ProductService productService;

    /// <summary>
    /// Initializes a new instance of the <see cref="ProductDetailsMenuController"/> class.
    /// </summary>
    /// <param name="product">The product model being viewed.</param>
    /// <param name="dbContext">The database context for order operations.</param>
    public ProductDetailsMenuController(UserSession session, CustomerOrderService customerOrderService, ProductService productService)
    {
        this.session = session;
        this.customerOrderService = customerOrderService;
        this.productService = productService;
    }

    public ProductModel? GetProduct(int productId)
    {
        return (ProductModel?)this.productService.GetById(productId);
    }

    public MenuResult Order(int productId)
    {
        string? quantityInput = InputHelper.ConsoleInput("Enter quantity (or press Enter to cancel):");

        if (string.IsNullOrWhiteSpace(quantityInput))
        {
            return MenuResult.Stay();
        }

        if (!int.TryParse(quantityInput, out int quantity) || quantity <= 0)
        {
            Console.WriteLine("Invalid quantity. Please enter a positive number.");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            return MenuResult.Stay();
        }

        if (quantity <= 0)
        {
            Console.WriteLine("Quantity must be greater than 0.");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            return MenuResult.Stay();
        }

        try
        {
            var createOrder = new CreateOrderVm
            {
                UserId = this.session.User.Id,
                ProductId = productId,
                Quantity = quantity,
            };

            this.customerOrderService.CreateOrderWithDetail(createOrder);

            Console.Clear();
            Console.WriteLine($"Order created successfully!");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();

            return MenuResult.Back();
        }
        catch (Exception ex)
        {
            Console.Clear();
            Console.WriteLine($"Error creating order: {ex.Message}");
            Console.WriteLine($"Error creating order: {ex.InnerException}");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            return MenuResult.Stay();
        }
    }
}