using NovaCore.BuildingBlock.Migration.Processors;

namespace NovaCore.Tenancy.DbMigrator.Seeders.Apps.Processors.SeedApps;

public sealed class SeedAppsOptions : ProcessorOptions
{
    /// <summary>Apps to create.</summary>
    public List<AppSeed> Items { get; set; } = [];
}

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

public sealed class AppClientSeed
{
    /// <summary>Display name, unique inside the app.</summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>Fixed key for local use; generated and logged when empty.</summary>
    public string? PublicKey { get; set; }
}
