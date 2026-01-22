using ConsoleApp.MenuCore;
using ConsoleApp.MenuStates;
using StoreBLL.Models;
using StoreBLL.Services;

namespace ConsoleApp.Controllers;

/// <summary>
/// Controller for managing products list menu operations.
/// </summary>
public class ProductsListMenuController
{
    private readonly int perPage = 4;

    private readonly ProductService productService;
    private readonly ProductDetailsMenu productDetailsMenu;

    /// <summary>
    /// Initializes a new instance of the <see cref="ProductsListMenuController"/> class.
    /// </summary>
    /// <param name="productService">The product service for retrieving products.</param>
    /// <param name="session">The user session.</param>
    /// <param name="dbContext">The database context for creating product details menu.</param>
    public ProductsListMenuController(ProductService productService, ProductDetailsMenu productDetailsMenu)
    {
        this.productService = productService;
        this.productDetailsMenu = productDetailsMenu;
    }

    /// <summary>
    /// Gets the current page number.
    /// </summary>
    public int Page { get; private set; } = 1;

    /// <summary>
    /// Gets the total number of pages.
    /// </summary>
    public int TotalPages { get; private set; } = 1;

    /// <summary>
    /// Gets the menu items for the current page of products.
    /// </summary>
    /// <returns>An enumerable collection of menu items representing products.</returns>
    public IEnumerable<MenuItem> Items()
    {
        ProductsVm result = this.productService.GetAll(this.Page, this.perPage);

        this.TotalPages = result.TotalPages;

        foreach (ProductModel item in result.Products)
        {
            yield return new MenuItem(
                $"{item.Title} {item.UnitPrice:C}",
                () => MenuResult.Navigate(this.productDetailsMenu, item.Id),
                null);
        }
    }

    /// <summary>
    /// Moves to the next page of products.
    /// </summary>
    /// <returns>A menu result indicating to stay on the current menu.</returns>
    public MenuResult NextPage()
    {
        if (this.Page < this.TotalPages)
        {
            this.Page++;
        }

        return MenuResult.Stay();
    }

    /// <summary>
    /// Moves to the previous page of products.
    /// </summary>
    /// <returns>A menu result indicating to stay on the current menu.</returns>
    public MenuResult PrevPage()
    {
        if (this.Page > 1)
        {
            this.Page--;
        }

        return MenuResult.Stay();
    }
}
