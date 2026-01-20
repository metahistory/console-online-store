namespace StoreBLL.Models;

/// <summary>
/// Represents a product model in the business logic layer.
/// </summary>
public class ProductModel : AbstractModel
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ProductModel"/> class.
    /// </summary>
    /// <param name="id">The unique identifier for the product.</param>
    /// <param name="title">The title text of the product title.</param>
    /// <param name="titleId">The identifier of the product title.</param>
    /// <param name="manufacturer">The name of the manufacturer.</param>
    /// <param name="manufacturerId">The identifier of the manufacturer.</param>
    /// <param name="description">The product description.</param>
    /// <param name="unitPrice">The unit price of the product.</param>
    public ProductModel(int id, string title, int titleId, string manufacturer, int manufacturerId, string description, decimal unitPrice)
        : base(id)
    {
        this.Title = title;
        this.TitleId = titleId;
        this.Manufacturer = manufacturer;
        this.ManufacturerId = manufacturerId;
        this.Description = description;
        this.UnitPrice = unitPrice;
    }

    /// <summary>
    /// Gets or sets the title text of the product title.
    /// </summary>
    public string Title { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the product title.
    /// </summary>
    public int TitleId { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the manufacturer.
    /// </summary>
    public int ManufacturerId { get; set; }

    /// <summary>
    /// Gets or sets the name of the manufacturer.
    /// </summary>
    public string Manufacturer { get; set; }

    /// <summary>
    /// Gets or sets the product description.
    /// </summary>
    public string Description { get; set; }

    /// <summary>
    /// Gets or sets the unit price of the product.
    /// </summary>
    public decimal UnitPrice { get; set; }
}
