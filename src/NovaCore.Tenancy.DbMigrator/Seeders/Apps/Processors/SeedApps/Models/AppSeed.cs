namespace NovaCore.Tenancy.DbMigrator.Seeders.Apps.Processors.SeedApps.Models;

public sealed class AppSeed
{
    /// <summary>App code.</summary>
    public string Code { get; set; } = string.Empty;
    /// <summary>Display name.</summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>What the app is for.</summary>
    public string? Description { get; set; }
    /// <summary>Clients of the app that belong to no tenant.</summary>
    public List<AppClientSeed> Clients { get; set; } = [];
}