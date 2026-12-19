using NovaCore.Tenancy.Domain.Tenants;

namespace NovaCore.Tenancy.UnitTests.Domain.Tenants;

public sealed class TenantSettingsTests
{
    private static Tenant CreateTenant()
        => Tenant.Create(TenantCode.Create("acme"), "Acme");

    [Fact]
    public void PatchStorage_KeepsPropertiesThatAreNotSent()
    {
        var tenant = CreateTenant();
        tenant.PatchStorage(new StorageSettings
        {
            QuotaBytes = 1000,
            MaxFileSizeBytes = 100,
        });

        tenant.PatchStorage(new StorageSettings { QuotaBytes = 2000 });

        tenant.Metadata.Storage!.QuotaBytes.ShouldBe(2000);
        tenant.Metadata.Storage.MaxFileSizeBytes.ShouldBe(100);
    }

    [Fact]
    public void PatchStorage_RaisesVersion()
    {
        var tenant = CreateTenant();

        tenant.PatchStorage(new StorageSettings { QuotaBytes = 1000 });

        tenant.Version.ShouldBe(2);
    }

    [Fact]
    public void PatchStorage_FileLargerThanQuota_Throws()
    {
        var tenant = CreateTenant();
        tenant.PatchStorage(new StorageSettings { QuotaBytes = 1000 });

        Should.Throw<Exception>(() => tenant.PatchStorage(
            new StorageSettings { MaxFileSizeBytes = 5000 }));
    }

    [Fact]
    public void PatchStorage_RejectedChange_LeavesSettingsAndVersion()
    {
        var tenant = CreateTenant();
        tenant.PatchStorage(new StorageSettings { QuotaBytes = 1000 });

        Should.Throw<Exception>(() => tenant.PatchStorage(
            new StorageSettings { QuotaBytes = -1 }));

        tenant.Metadata.Storage!.QuotaBytes.ShouldBe(1000);
        tenant.Version.ShouldBe(2);
    }

    [Fact]
    public void ResetStorage_RemovesTheGroupFromJson()
    {
        var tenant = CreateTenant();
        tenant.PatchStorage(new StorageSettings { QuotaBytes = 1000 });

        tenant.ResetStorage();

        tenant.Metadata.Storage.ShouldBeNull();
        tenant.Metadata.ToJson().ShouldNotContain("storage");
        tenant.Version.ShouldBe(3);
    }
}
