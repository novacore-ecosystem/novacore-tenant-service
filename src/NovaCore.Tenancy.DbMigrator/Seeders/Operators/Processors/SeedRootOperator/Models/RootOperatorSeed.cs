namespace NovaCore.Tenancy.DbMigrator.Seeders.Operators.Processors.SeedRootOperator.Models;

public sealed class RootOperatorSeed
{
    /// <summary>Fixed id of the root operator; generated when empty.</summary>
    public string? Id { get; set; }
    /// <summary>Sign-in name.</summary>
    public string Username { get; set; } = string.Empty;
    /// <summary>Contact address.</summary>
    public string Email { get; set; } = string.Empty;
    /// <summary>Initial password.</summary>
    public string Password { get; set; } = string.Empty;
}