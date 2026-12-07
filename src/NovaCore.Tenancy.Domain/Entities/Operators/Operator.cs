using NovaCore.BuildingBlock.Domain.Attributes;

namespace NovaCore.Tenancy.Domain.Entities.Operators;

/// <summary>
/// Account that administers the tenant catalog.
/// </summary>
/// <remarks>
/// Temporary: goes away once the auth service issues operator tokens.
/// </remarks>
public sealed class Operator : AggregateRoot<Guid>, IAuditable
{
    /// <summary>Sign-in name.</summary>
    public string Username { get; private set; } = string.Empty;
    /// <summary>Contact address.</summary>
    public Email Email { get; private set; } = null!;
    /// <summary>Hashed password.</summary>
    [AuditIgnore]
    public string PasswordHash { get; private set; } = string.Empty;
    /// <summary>Whether the operator has every permission.</summary>
    public bool IsRoot { get; private set; }
    /// <summary>Whether the operator can sign in.</summary>
    public bool IsActive { get; private set; }
    /// <summary>Last successful sign in.</summary>
    public DateTime? LastLoginAt { get; private set; }

    private Operator()
    {
    }

    /// <summary>
    /// Creates an active operator.
    /// </summary>
    /// <param name="id">Operator id</param>
    /// <param name="username">Sign-in name</param>
    /// <param name="email">Email</param>
    /// <param name="passwordHash">Hashed password</param>
    /// <param name="isRoot">Is root</param>
    /// <returns>The operator</returns>
    public static Operator Create(
        Guid id,
        string username,
        Email email,
        string passwordHash,
        bool isRoot)
    {
        Guard.NotEmpty(id, "Operator id");
        Guard.NotEmpty(username, "Username");
        Guard.NotEmpty(passwordHash, "Password hash");

        return new Operator
        {
            Id = id,
            Username = NormalizeUsername(username),
            Email = email,
            PasswordHash = passwordHash,
            IsRoot = isRoot,
            IsActive = true,
        };
    }

    // ============================================================================
    // Access
    // Credentials and sign-in state.
    // ============================================================================
    #region Access

    /// <summary>
    /// Normalizes a sign-in name for storage and lookup.
    /// </summary>
    /// <param name="username">Sign-in name</param>
    /// <returns>Trimmed lowercase name</returns>
    public static string NormalizeUsername(string username)
        => username.Trim().ToLowerInvariant();

    /// <summary>
    /// Replaces the password.
    /// </summary>
    /// <param name="passwordHash">Hashed password</param>
    public void ChangePassword(string passwordHash)
    {
        Guard.NotEmpty(passwordHash, "Password hash");

        PasswordHash = passwordHash;
    }

    /// <summary>
    /// Records a successful sign in.
    /// </summary>
    public void RecordLogin() => LastLoginAt = DateTime.UtcNow;

    /// <summary>
    /// Allows sign in.
    /// </summary>
    public void Activate() => IsActive = true;

    /// <summary>
    /// Blocks sign in.
    /// </summary>
    public void Deactivate() => IsActive = false;

    #endregion
}
