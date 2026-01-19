namespace StoreBLL.Models;

/// <summary>
/// Abstract base class for all model entities that provides a common identifier property.
/// </summary>
public abstract class AbstractModel
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AbstractModel"/> class with the specified identifier.
    /// </summary>
    /// <param name="id">The unique identifier for the model instance.</param>
    protected AbstractModel(int id)
    {
        this.Id = id;
    }

    /// <summary>
    /// Gets or sets the unique identifier for the model instance.
    /// </summary>
    public int Id { get; set; }
}
