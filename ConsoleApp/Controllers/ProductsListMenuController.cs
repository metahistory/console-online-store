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
    private readonly UserSession session;
    private readonly CustomerOrderService customerOrderService;

    /// <summary>
    /// Initializes a new instance of the <see cref="ProductsListMenuController"/> class.
    /// </summary>
    /// <param name="productService">The product service for retrieving products.</param>
    /// <param name="session">The user session.</param>
    /// <param name="dbContext">The database context for creating product details menu.</param>
    public ProductsListMenuController(ProductService productService, UserSession session, CustomerOrderService customerOrderService)
    {
        this.productService = productService;
        this.session = session;
        this.customerOrderService = customerOrderService;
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
            yield return new MenuItem($"{item.Title} {item.UnitPrice:C}", () => this.NavigateToProductDetails(item), null);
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

    /// <summary>
    /// Navigates to the product details menu for the specified product.
    /// </summary>
    /// <param name="product">The product model to display details for.</param>
    /// <returns>A menu result indicating navigation to the product details menu.</returns>
    private MenuResult NavigateToProductDetails(ProductModel product)
    {
        var productDetailsController = new ProductDetailsMenuController(product, this.session, this.customerOrderService);
        var productDetailsMenu = new ProductDetailsMenu(this.session, productDetailsController);
        return MenuResult.Navigate(productDetailsMenu);
    }
}
