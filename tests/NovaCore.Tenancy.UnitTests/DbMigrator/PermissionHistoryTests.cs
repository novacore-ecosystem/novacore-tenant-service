using NovaCore.BuildingBlock.Migration;
using NovaCore.Tenancy.Application.Common.Permissions;
using NovaCore.Tenancy.DbMigrator.Seeders.Permissions.Processors.PublishPermissionCatalog.History;
using NovaCore.Tenancy.DbMigrator.Seeders.Permissions.Processors.PublishPermissionCatalog.Models;

namespace NovaCore.Tenancy.UnitTests.DbMigrator;

public sealed class PermissionHistoryTests
{
    private static PermissionEntry Entry(string key) => new(
        key,
        "g",
        ["Role"]);

    private static PermissionHistoryFile File(
        string name,
        string[] added,
        string[] removed)
    {
        var entries = added
            .Select(Entry);

        return new PermissionHistoryFile(
            name,
            [.. entries],
            removed);
    }

    [Fact]
    public void Fold_RemovedThenAddedAgain_IsPresentAndNotRemoved()
    {
        var catalog = PermissionCatalogFolder.Fold(
        [
            File("20261212000000_a.json", ["a"], []),
            File("20261213000000_b.json", [], ["a"]),
            File("20261214000000_c.json", ["a"], []),
        ]);

        catalog.Present.ShouldContainKey("a");
        catalog.Removed.ShouldBeEmpty();
    }

    [Fact]
    public void Verify_NotDeclaredInCode_Throws()
    {
        var catalog = PermissionCatalogFolder.Fold([File(
            "20261212000000_a.json",
            ["a", "gone"],
            [])]);

        Should.Throw<InvalidOperationException>(() => PermissionCatalogVerifier.Verify(
            catalog,
            ["a"]));
    }

    [Fact]
    public void ShippedHistory_MatchesDeclaredPermissions()
    {
        var folder = PermissionHistoryLoader.SeedsFolder;
        var catalog = PermissionCatalogFolder.Fold(
            PermissionHistoryLoader.Load(folder));
        var declared = typeof(TenancyPermissions)
            .GetNestedTypes()
            .SelectMany(x => x.GetFields())
            .Where(x => x.IsLiteral)
            .Select(x => (string)x.GetRawConstantValue()!);

        Should.NotThrow(() => PermissionCatalogVerifier.Verify(
            catalog,
            declared));
    }
}
