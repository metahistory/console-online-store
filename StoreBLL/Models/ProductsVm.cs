namespace StoreBLL.Models;

/// <summary>
/// Represents a view model for displaying a paginated collection of products.
/// </summary>
public record ProductsVm
{
    /// <summary>
    /// Gets or sets the total number of pages available for the product collection.
    /// </summary>
    public int TotalPages { get; set; }

    /// <summary>
    /// Gets or sets the collection of products for the current page.
    /// </summary>
    required public IEnumerable<ProductModel> Products { get; set; }
}
