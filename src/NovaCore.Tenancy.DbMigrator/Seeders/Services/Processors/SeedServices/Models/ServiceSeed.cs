namespace NovaCore.Tenancy.DbMigrator.Seeders.Services.Processors.SeedServices.Models;

public sealed class ServiceSeed
{
    /// <summary>Service code.</summary>
    public string Code { get; set; } = string.Empty;
    /// <summary>Display name.</summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>Default connections.</summary>
    public List<ConnectionSeed> Connections { get; set; } = [];
}
