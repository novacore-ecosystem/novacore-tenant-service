using NovaCore.BuildingBlock.Migration.Processors;

namespace NovaCore.Tenancy.DbMigrator.Seeders.Operators.Processors.SeedRootOperator;

public sealed class SeedRootOperatorOptions : ProcessorOptions
{
    /// <summary>Fixed id of the root operator.</summary>
    public Guid Id { get; set; }
    /// <summary>Sign-in name.</summary>
    public string Username { get; set; } = string.Empty;
    /// <summary>Contact address.</summary>
    public string Email { get; set; } = string.Empty;
    /// <summary>Initial password.</summary>
    public string Password { get; set; } = string.Empty;
}
