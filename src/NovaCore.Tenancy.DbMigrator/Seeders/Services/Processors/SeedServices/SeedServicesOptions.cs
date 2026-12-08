using NovaCore.BuildingBlock.Migration.Processors;

namespace NovaCore.Tenancy.DbMigrator.Seeders.Services.Processors.SeedServices;

public sealed class SeedServicesOptions : ProcessorOptions
{
    /// <summary>Services to register.</summary>
    public List<ServiceSeed> Items { get; set; } = [];
}
