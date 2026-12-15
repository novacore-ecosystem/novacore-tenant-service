namespace NovaCore.Tenancy.DbMigrator.Seeders.Apps.Processors.SeedApps.Models;

public sealed class AppClientSeed
{
    /// <summary>Display name, unique inside the app.</summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>Fixed key for local use; generated and logged when empty.</summary>
    public string? PublicKey { get; set; }
}