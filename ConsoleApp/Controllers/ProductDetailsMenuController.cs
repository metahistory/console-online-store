using ConsoleApp.Helpers;
using ConsoleApp.MenuCore;
using StoreBLL.Models;
using StoreDAL.Data;
using StoreDAL.Entities;
using StoreDAL.Repository;

namespace ConsoleApp.Controllers;

/// <summary>
/// Controller for managing product details menu operations.
/// </summary>
public class ProductDetailsMenuController
{
    private readonly ProductModel product;
    private readonly StoreDbContext dbContext;
    private readonly CustomerOrderRepository orderRepository;
    private readonly OrderDetailRepository orderDetailRepository;

    /// <summary>
    /// Initializes a new instance of the <see cref="ProductDetailsMenuController"/> class.
    /// </summary>
    /// <param name="product">The product model being viewed.</param>
    /// <param name="dbContext">The database context for order operations.</param>
    public ProductDetailsMenuController(ProductModel product, StoreDbContext dbContext)
    {
        this.product = product;
        this.dbContext = dbContext;
        this.orderRepository = new CustomerOrderRepository(dbContext);
        this.orderDetailRepository = new OrderDetailRepository(dbContext);
    }

    /// <summary>
    /// Gets the product being viewed.
    /// </summary>
    public ProductModel Product => this.product;

    /// <summary>
    /// Creates a new order for the current user with the specified quantity.
    /// </summary>
    /// <param name="userId">The ID of the user creating the order.</param>
    /// <param name="quantity">The quantity of the product to order.</param>
    /// <returns>A menu result indicating success or failure.</returns>
    public MenuResult MakeOrder(int userId, int quantity)
    {
        if (quantity <= 0)
        {
            Console.WriteLine("Quantity must be greater than 0.");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            return MenuResult.Stay();
        }

        try
        {
            // Create new order with status "New" (ID = 1)
            var operationTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            var newOrder = new CustomerOrder
            {
                OperationTime = operationTime,
                UserId = userId,
                OrderStateId = 1, // "New Order" state
            };
            this.orderRepository.Add(newOrder);

            // Get the order ID (it should be auto-generated after SaveChanges)
            var orderId = newOrder.Id;

            // Create order detail
            var orderDetail = new OrderDetail
            {
                OrderId = orderId,
                ProductId = this.product.Id,
                Price = this.product.UnitPrice,
                ProductAmount = quantity,
            };
            this.orderDetailRepository.Add(orderDetail);

            Console.Clear();
            Console.WriteLine($"Order created successfully!");
            Console.WriteLine($"Order ID: {orderId}");
            Console.WriteLine($"Product: {this.product.Title}");
            Console.WriteLine($"Quantity: {quantity}");
            Console.WriteLine($"Total Price: {this.product.UnitPrice * quantity:C}");
            Console.WriteLine();
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();

            return MenuResult.Back();
        }
        catch (Exception ex)
        {
            Console.Clear();
            Console.WriteLine($"Error creating order: {ex.Message}");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            return MenuResult.Stay();
        }
    }

    /// <summary>
    /// Prompts the user for quantity and creates an order.
    /// </summary>
    /// <param name="userId">The ID of the user creating the order.</param>
    /// <returns>A menu result indicating the action to take.</returns>
    public MenuResult MakeOrderWithPrompt(int userId)
    {
        Console.Clear();
        Console.WriteLine($"Product: {this.product.Title}");
        Console.WriteLine($"Price: {this.product.UnitPrice:C}");
        Console.WriteLine();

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

        return this.MakeOrder(userId, quantity);
    }
}