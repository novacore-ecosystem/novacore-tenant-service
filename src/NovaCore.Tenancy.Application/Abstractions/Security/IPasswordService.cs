namespace NovaCore.Tenancy.Application.Abstractions.Security;

public interface IPasswordService
{
    /// <summary>
    /// Hashes a password.
    /// </summary>
    /// <param name="password">Password</param>
    /// <returns>The hash</returns>
    string Hash(string password);

    /// <summary>
    /// Checks a password against a hash.
    /// </summary>
    /// <param name="passwordHash">Stored hash</param>
    /// <param name="password">Password</param>
    /// <returns>True when they match</returns>
    bool Verify(
        string passwordHash,
        string password);
}
