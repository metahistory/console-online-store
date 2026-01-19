namespace StoreBLL.Helpers.Security;

using System.Globalization;
using System.Security.Cryptography;
using System.Text;

/// <summary>
/// Provides SHA256-based password hashing functionality.
/// </summary>
public class PasswordHasher : IPasswordHasher
{
    /// <summary>
    /// Generates a SHA256 hash from the specified password and returns it as a hexadecimal string.
    /// </summary>
    /// <param name="password">The password to hash.</param>
    /// <returns>A hexadecimal string representation of the SHA256 hash (32 characters).</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="password"/> is null.</exception>
    public string GenerateHash(string password)
    {
        ArgumentNullException.ThrowIfNull(password);

        var hashBytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        var hashStringBuilder = new StringBuilder(32);

        for (var i = 0; i < 16; i++)
        {
            hashStringBuilder.Append(hashBytes[i].ToString("x2", CultureInfo.InvariantCulture));
        }

        return hashStringBuilder.ToString();
    }
}
