using NovaCore.Tenancy.Domain.Tenants;

namespace NovaCore.Tenancy.UnitTests.Domain.Tenants;

public sealed class TenantTests
{
    [Fact]
    public void Suspend_ActiveTenant_RaisesVersion()
    {
        var tenant = Tenant.Create(TenantCode.Create("acme"), "Acme");

        tenant.Suspend();

        tenant.Status.ShouldBe(TenantStatus.Suspended);
        tenant.Version.ShouldBe(2);
    }

    [Fact]
    public void ChangePermissionScope_GrantAndRevoke_KeepsSortedDistinctKeys()
    {
        var tenant = Tenant.Create(TenantCode.Create("acme"), "Acme");
        tenant.ChangePermissionScope(["b:x:view", "a:x:view"], []);

        tenant.ChangePermissionScope(["a:x:view", "c:x:view"], ["b:x:view"]);

        tenant.PermissionKeys.ShouldBe(["a:x:view", "c:x:view"]);
    }

    [Fact]
    public void ChangePermissionScope_NothingChanges_KeepsVersion()
    {
        var tenant = Tenant.Create(TenantCode.Create("acme"), "Acme");
        tenant.ChangePermissionScope(["a:x:view"], []);
        var version = tenant.Version;

        tenant.ChangePermissionScope(["a:x:view"], ["z:x:view"]);

        tenant.Version.ShouldBe(version);
    }

    [Fact]
    public void SetPermissionBoundary_Changed_RaisesVersion()
    {
        var tenant = Tenant.Create(TenantCode.Create("acme"), "Acme");

        tenant.SetPermissionBoundary(true);
        tenant.SetPermissionBoundary(true);

        tenant.PermissionBoundaryEnabled.ShouldBeTrue();
        tenant.Version.ShouldBe(2);
    }
}
