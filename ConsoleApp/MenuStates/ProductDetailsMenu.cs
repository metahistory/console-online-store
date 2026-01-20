using ConsoleApp.Controllers;
using ConsoleApp.MenuCore;
using StoreBLL.Models;
using StoreDAL.Enums;

namespace ConsoleApp.MenuStates;

// Features:
// - See details
// - Make order
// - Go back
/// <summary>
/// Menu for displaying product details and creating orders for registered users.
/// </summary>
public class ProductDetailsMenu : AbstractMenu
{
    private readonly ProductDetailsMenuController controller;

    /// <summary>
    /// Initializes a new instance of the <see cref="ProductDetailsMenu"/> class.
    /// </summary>
    /// <param name="session">The user session.</param>
    /// <param name="controller">The product details menu controller.</param>
    public ProductDetailsMenu(UserSession session, ProductDetailsMenuController controller)
        : base(session)
    {
        this.controller = controller;

        // Make order option - only for registered users
        this.Items.Add(new MenuItem(
            "Make Order",
            () => this.MakeOrder(),
            null,
            UserRoles.Registered));

        // Go back option
        this.Items.Add(new MenuItem(
            "Go Back",
            MenuResult.Back,
            ConsoleKey.Escape));
    }

    /// <summary>
    /// Gets the title of the product details menu.
    /// </summary>
    public override string Title => $"Product Details - {this.controller.Product.Title}";

    /// <summary>
    /// Renders the product details header.
    /// </summary>
    protected override void RenderHeader()
    {
        var product = this.controller.Product;

        Console.Clear();
        Console.WriteLine(this.Title);
        Console.WriteLine(new string('=', 50));
        Console.WriteLine($"Title: {product.Title}");
        Console.WriteLine($"Manufacturer: {product.Manufacturer}");
        Console.WriteLine($"Price: {product.UnitPrice:C}");
        Console.WriteLine($"Description: {product.Description}");
        Console.WriteLine(new string('=', 50));
        Console.WriteLine();
    }

    /// <summary>
    /// Handles the make order action.
    /// </summary>
    /// <returns>A menu result indicating the action to take.</returns>
    private MenuResult MakeOrder()
    {
        if (this.Session.User == null)
        {
            return MenuResult.Stay();
        }

        return this.controller.MakeOrderWithPrompt(this.Session.User.Id);
    }
}
