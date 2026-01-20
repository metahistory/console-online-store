using ConsoleApp.MenuCore;
using StoreBLL.Models;
using StoreBLL.Services;

namespace ConsoleApp.Controllers;

public class ProductsMenuController
{
    private readonly ProductService productService;

    public ProductsMenuController(ProductService productService)
    {
        this.productService = productService;
    }

    public MenuResult ListProducts()
    {
        foreach (ProductModel item in this.productService.GetAll())
        {
            Console.WriteLine(item.Title);
        }

        Console.ReadKey();

        return MenuResult.Stay();
    }
}
