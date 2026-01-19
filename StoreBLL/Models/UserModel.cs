namespace StoreBLL.Models;

/// <summary>
/// Represents a user entity in the system with authentication and role information.
/// </summary>
public class UserModel : AbstractModel
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UserModel"/> class with the specified identifier.
    /// </summary>
    /// <param name="id">The unique identifier for the user.</param>
    public UserModel(int id)
        : base(id)
    {
    }

    /// <summary>
    /// Gets or sets the first name of the user.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Gets or sets the last name of the user.
    /// </summary>
    public string? LastName { get; set; }

    /// <summary>
    /// Gets or sets the login username for authentication.
    /// </summary>
    public string? Login { get; set; }

    /// <summary>
    /// Gets or sets the password hash for authentication.
    /// </summary>
    public string? Password { get; set; }

    /// <summary>
    /// Gets or sets the id of the role assigned to the user.
    /// </summary>
    public int RoleId { get; set; }
}
