namespace StoreBLL.Helpers.Security;

/// <summary>
/// Provides functionality for generating cryptographic hashes of passwords.
/// </summary>
public interface IPasswordHasher
{
    /// <summary>
    /// Generates a cryptographic hash from the specified password.
    /// </summary>
    /// <param name="password">The password to hash.</param>
    /// <returns>A string representation of the password hash.</returns>
    string GenerateHash(string password);
}
