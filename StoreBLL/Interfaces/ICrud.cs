namespace StoreBLL.Interfaces;

using System.Collections.Generic;
using StoreBLL.Models;

/// <summary>
/// Defines the contract for basic CRUD (Create, Read, Update, Delete) operations
/// on entities that inherit from <see cref="AbstractModel"/>.
/// </summary>
public interface ICrud
{
    /// <summary>
    /// Retrieves all entities of the model type.
    /// </summary>
    /// <returns>An enumerable collection of all entities.</returns>
    IEnumerable<AbstractModel> GetAll();

    /// <summary>
    /// Retrieves a single entity by its unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the entity to retrieve.</param>
    /// <returns>The entity with the specified ID, or <c>null</c> if not found.</returns>
    AbstractModel? GetById(int id);

    /// <summary>
    /// Adds a new entity to the data store.
    /// </summary>
    /// <param name="model">The model instance to add.</param>
    void Add(AbstractModel model);

    /// <summary>
    /// Updates an existing entity in the data store.
    /// </summary>
    /// <param name="model">The model instance with updated data to save.</param>
    void Update(AbstractModel model);

    /// <summary>
    /// Deletes an entity from the data store by its unique identifier.
    /// </summary>
    /// <param name="modelId">The unique identifier of the entity to delete.</param>
    void Delete(int modelId);
}
