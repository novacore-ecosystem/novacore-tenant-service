using NovaCore.BuildingBlock.Migration.Processors;
using NovaCore.Tenancy.Domain.Enums;

namespace NovaCore.Tenancy.DbMigrator.Seeders.Services.Processors;

public sealed class SeedServicesOptions : ProcessorOptions
{
    /// <summary>Services to register.</summary>
    public List<ServiceSeed> Items { get; set; } = [];
}

public sealed class ServiceSeed
{
    /// <summary>Service code.</summary>
    public string Code { get; set; } = string.Empty;
    /// <summary>Display name.</summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>Default connections.</summary>
    public List<ConnectionSeed> Connections { get; set; } = [];
}

public sealed class ConnectionSeed
{
    /// <summary>Connection name.</summary>
    public string Name { get; set; } = "default";
    /// <summary>Target technology.</summary>
    public DataProvider Provider { get; set; }
    /// <summary>Plain template with placeholders.</summary>
    public string Template { get; set; } = string.Empty;
}
