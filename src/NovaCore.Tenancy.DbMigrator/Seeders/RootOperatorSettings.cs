namespace NovaCore.Tenancy.DbMigrator.Seeders;

public sealed class RootOperatorSettings
{
    /// <summary>Configuration section name.</summary>
    public const string Section = "Root";

    /// <summary>Fixed id of the root operator.</summary>
    public Guid Id { get; set; }
    /// <summary>Sign-in name.</summary>
    public string Username { get; set; } = string.Empty;
    /// <summary>Contact address.</summary>
    public string Email { get; set; } = string.Empty;
    /// <summary>Initial password.</summary>
    public string Password { get; set; } = string.Empty;
}
