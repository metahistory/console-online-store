using ConsoleApp.MenuCore;
using StoreBLL.Models;
using StoreBLL.Services;

namespace ConsoleApp.Controllers;

public class ProductsListMenuController
{
    private readonly int perPage = 4;

    private readonly ProductService productService;

    public ProductsListMenuController(ProductService productService)
    {
        this.productService = productService;
    }

    public int Page { get; private set; } = 1;

    public int TotalPages { get; private set; } = 1;

    public IEnumerable<MenuItem> Items()
    {
        ProductsVm result = this.productService.GetAll(this.Page, this.perPage);

        this.TotalPages = result.TotalPages;

        foreach (ProductModel item in result.Products)
        {
            yield return new MenuItem($"{item.Title} {item.UnitPrice:C}", () => PrintProductDetails(item), null);
        }
    }

    public MenuResult NextPage()
    {
        if (this.Page < this.TotalPages)
        {
            this.Page++;
        }

        return MenuResult.Stay();
    }

    public MenuResult PrevPage()
    {
        if (this.Page > 1)
        {
            this.Page--;
        }

        return MenuResult.Stay();
    }

    private static MenuResult PrintProductDetails(ProductModel product)
    {
        Console.Clear();

        Console.WriteLine($"Title: {product.Title}");
        Console.WriteLine($"Price: {product.UnitPrice}");
        Console.WriteLine($"Manufacturer: {product.Manufacturer}");

        Console.WriteLine("Press any key to continue..");
        Console.ReadKey();

        return MenuResult.Stay();
    }
}
