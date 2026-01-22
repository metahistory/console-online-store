using ConsoleApp.Controllers;
using ConsoleApp.MenuCore;
using StoreDAL.Enums;

namespace ConsoleApp.MenuStates;

/// <summary>
/// Menu for displaying product details.
/// </summary>
public class ProductDetailsMenu : AbstractMenu, IInitializableMenu
{
    private readonly ProductDetailsMenuController controller;
    private int productId;

    /// <summary>
    /// Initializes a new instance of the <see cref="ProductDetailsMenu"/> class.
    /// </summary>
    /// <param name="session">The user session.</param>
    /// <param name="controller">The product details menu controller.</param>
    public ProductDetailsMenu(UserSession session, ProductDetailsMenuController controller)
        : base(session)
    {
        this.controller = controller;
    }

    /// <summary>
    /// Gets the title of the product details menu.
    /// </summary>
    public override string Title => $"Product Details";

    public void Initialize(object? parameter)
    {
        this.productId = (int)parameter;
    }

    protected override void Load()
    {
        var product = this.controller.GetProduct(this.productId);

        Console.WriteLine($"{product.Title} {product.UnitPrice:C}");

        this.Items.Add(new MenuItem(
            "Make Order",
            () => this.controller.Order(this.productId),
            null,
            UserRoles.Registered,
            UserRoles.Admin));

        this.Items.Add(new MenuItem(
            "Go Back",
            MenuResult.Back,
            ConsoleKey.Escape));
    }
}
