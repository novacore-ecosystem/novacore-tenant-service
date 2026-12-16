using NovaCore.BuildingBlock.Migration;
using NovaCore.BuildingBlock.Migration.Seeds;
using NovaCore.Tenancy.DbMigrator.Seeders.Services.Processors.SeedServices.Models;
using NovaCore.Tenancy.Domain.Enums;

namespace NovaCore.Tenancy.UnitTests.DbMigrator;

public sealed class ServiceSeedTests
{
    [Fact]
    public async Task Read_ProviderGivenByName_IsParsed()
    {
        var path = Path.Combine(
            Path.GetTempPath(),
            $"{Guid.NewGuid():N}.seed.json");
        await File.WriteAllTextAsync(
            path,
            """[{ "code": "order", "name": "Order", "connections": [{ "name": "default", "provider": "PostgreSql", "template": "t" }] }]""");

        try
        {
            var file = new SeedFile(
                "services",
                path,
                false);

            var seeds = await SeedFiles.ReadAsync<List<ServiceSeed>>(
                file,
                CancellationToken.None);

            seeds[0].Connections[0].Provider.ShouldBe(DataProvider.PostgreSql);
        }
        finally
        {
            File.Delete(path);
        }
    }
}
