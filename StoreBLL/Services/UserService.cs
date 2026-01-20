namespace StoreBLL.Services;

using StoreBLL.Helpers.Security;
using StoreBLL.Interfaces;
using StoreBLL.Models;
using StoreDAL.Entities;
using StoreDAL.Interfaces;

/// <summary>
/// Provides business logic for user management operations, including password hashing.
/// </summary>
public class UserService : ICrud
{
    private readonly IUserRepository userRepository;
    private readonly IPasswordHasher passwordHasher;

    /// <summary>
    /// Initializes a new instance of the <see cref="UserService"/> class.
    /// </summary>
    /// <param name="repository">The user repository for data access operations.</param>
    /// <param name="passwordHasher">The password hasher for securing user passwords.</param>
    public UserService(IUserRepository repository, IPasswordHasher passwordHasher)
    {
        this.userRepository = repository;
        this.passwordHasher = passwordHasher;
    }

    /// <summary>
    /// Adds a new user to the system. The password is automatically hashed before storage.
    /// </summary>
    /// <param name="model">The user model to add. Must be of type <see cref="UserModel"/>.</param>
    /// <exception cref="ArgumentNullException">Thrown when any required property (Name, LastName, Login, or Password) in the model is null.</exception>
    public void Add(AbstractModel model)
    {
        var userModel = (UserModel)model;

        ArgumentNullException.ThrowIfNull(userModel.Password);

        var passwordHash = this.passwordHasher.GenerateHash(userModel.Password);

        userModel.Password = passwordHash;

        this.userRepository.Add(MapToEntity(userModel));
    }

    /// <summary>
    /// Deletes a user from the system by their unique identifier.
    /// </summary>
    /// <param name="modelId">The unique identifier of the user to delete.</param>
    public void Delete(int modelId)
    {
        this.userRepository.DeleteById(modelId);
    }

    /// <summary>
    /// Retrieves all users from the system.
    /// </summary>
    /// <returns>An enumerable collection of all user models.</returns>
    public IEnumerable<AbstractModel> GetAll()
    {
        return this.userRepository.GetAll().Select(MapToModel);
    }

    /// <summary>
    /// Retrieves a user by their unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the user to retrieve.</param>
    /// <returns>The user model with the specified identifier.</returns>
    public AbstractModel GetById(int id)
    {
        var user = this.userRepository.GetById(id);
        return MapToModel(user);
    }

    public AbstractModel? GetByLogin(string login)
    {
        var user = this.userRepository.GetByLogin(login);

        if (user == null)
        {
            return null;
        }

        return MapToModel(user);
    }

    /// <summary>
    /// Updates an existing user in the system.
    /// </summary>
    /// <param name="model">The user model containing updated information. Must be of type <see cref="UserModel"/>.</param>
    /// <exception cref="ArgumentNullException">Thrown when any required property (Name, LastName, Login, or Password) in the model is null.</exception>
    public void Update(AbstractModel model)
    {
        this.userRepository.Update(MapToEntity((UserModel)model));
    }

    /// <summary>
    /// Maps a user entity to a user model.
    /// </summary>
    /// <param name="user">The user entity to map.</param>
    /// <returns>A user model representing the entity.</returns>
    private static UserModel MapToModel(User user)
    {
        return new UserModel(user.Id)
        {
            Name = user.Name,
            LastName = user.LastName,
            Login = user.Login,
            Password = user.Password,
            RoleId = user.RoleId,
        };
    }

    /// <summary>
    /// Maps a user model to a user entity.
    /// </summary>
    /// <param name="user">The user model to map.</param>
    /// <returns>A user entity representing the model.</returns>
    /// <exception cref="ArgumentNullException">Thrown when Name, LastName, Login, or Password is null.</exception>
    private static User MapToEntity(UserModel user)
    {
        ArgumentNullException.ThrowIfNull(user.Name);
        ArgumentNullException.ThrowIfNull(user.LastName);
        ArgumentNullException.ThrowIfNull(user.Login);
        ArgumentNullException.ThrowIfNull(user.Password);

        return new User(
            user.Id,
            user.Name,
            user.LastName,
            user.Login,
            user.Password,
            user.RoleId);
    }
}
