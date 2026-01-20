namespace StoreBLL.Services;

using System;
using System.Collections.Generic;
using System.Linq;
using StoreBLL.Interfaces;
using StoreBLL.Models;
using StoreDAL.Entities;
using StoreDAL.Interfaces;

/// <summary>
/// Provides business logic for product management operations.
/// </summary>
public class ProductService : ICrud
{
    private readonly IProductRepository productRepository;

    /// <summary>
    /// Initializes a new instance of the <see cref="ProductService"/> class.
    /// </summary>
    /// <param name="productRepository">The product repository for data access operations.</param>
    public ProductService(IProductRepository productRepository)
    {
        this.productRepository = productRepository;
    }

    /// <summary>
    /// Adds a new product to the system.
    /// </summary>
    /// <param name="model">The product model to add. Must be of type <see cref="ProductModel"/>.</param>
    /// <exception cref="ArgumentNullException">Thrown when the model or any required property is null.</exception>
    public void Add(AbstractModel model)
    {
        var productModel = (ProductModel)model;
        ArgumentNullException.ThrowIfNull(productModel);
        ArgumentNullException.ThrowIfNull(productModel.Description);

        this.productRepository.Add(MapToEntity(productModel));
    }

    /// <summary>
    /// Deletes a product from the system by its unique identifier.
    /// </summary>
    /// <param name="modelId">The unique identifier of the product to delete.</param>
    public void Delete(int modelId)
    {
        this.productRepository.DeleteById(modelId);
    }

    /// <summary>
    /// Retrieves all products from the system.
    /// </summary>
    /// <returns>An enumerable collection of all product models.</returns>
    public IEnumerable<AbstractModel> GetAll()
    {
        return this.productRepository.GetAll().Select(MapToModel);
    }

    public ProductsVm GetAll(int page, int perPage)
    {
        var products = this.productRepository.GetAll(page, perPage).Select(MapToModel);
        var count = this.productRepository.Count();

        var totalPages = (count / perPage) + 1;

        return new ProductsVm
        {
            Products = products,
            TotalPages = totalPages,
        };
    }

    /// <summary>
    /// Retrieves a product by its unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the product to retrieve.</param>
    /// <returns>The product model with the specified identifier, or null if not found.</returns>
    public AbstractModel? GetById(int id)
    {
        var product = this.productRepository.GetById(id);
        if (product == null)
        {
            return null;
        }

        return MapToModel(product);
    }

    /// <summary>
    /// Updates an existing product in the system.
    /// </summary>
    /// <param name="model">The product model containing updated information. Must be of type <see cref="ProductModel"/>.</param>
    /// <exception cref="ArgumentNullException">Thrown when the model or any required property is null.</exception>
    public void Update(AbstractModel model)
    {
        var productModel = (ProductModel)model;
        ArgumentNullException.ThrowIfNull(productModel);
        ArgumentNullException.ThrowIfNull(productModel.Description);

        this.productRepository.Update(MapToEntity(productModel));
    }

    /// <summary>
    /// Maps a product entity to a product model.
    /// </summary>
    /// <param name="product">The product entity to map.</param>
    /// <returns>A product model representing the entity.</returns>
    private static ProductModel MapToModel(Product product)
    {
        ArgumentNullException.ThrowIfNull(product);

        return new ProductModel(
            product.Id,
            product.Title.Title,
            product.TitleId,
            product.Manufacturer.Name,
            product.ManufacturerId,
            product.Description,
            product.UnitPrice);
    }

    /// <summary>
    /// Maps a product model to a product entity.
    /// </summary>
    /// <param name="product">The product model to map.</param>
    /// <returns>A product entity representing the model.</returns>
    /// <exception cref="ArgumentNullException">Thrown when Description is null.</exception>
    private static Product MapToEntity(ProductModel product)
    {
        ArgumentNullException.ThrowIfNull(product);
        ArgumentNullException.ThrowIfNull(product.Description);

        return new Product(
            product.Id,
            product.TitleId,
            product.ManufacturerId,
            product.Description,
            product.UnitPrice);
    }
}
