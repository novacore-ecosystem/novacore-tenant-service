using NovaCore.Tenancy.Domain.TenantApps;

namespace NovaCore.Tenancy.UnitTests.Domain.TenantApps;

public sealed class TenantAppPermissionScopeTests
{
    private static TenantApp NewGrant() => TenantApp.Grant(Guid.CreateVersion7(), Guid.CreateVersion7());

    [Fact]
    public void ChangePermissionScope_GrantAndRevoke_KeepsSortedDistinctKeys()
    {
        var grant = NewGrant();
        grant.ChangePermissionScope(["b:x:view", "a:x:view"], []);

        grant.ChangePermissionScope(["a:x:view", "c:x:view"], ["b:x:view"]);

        grant.PermissionKeys.ShouldBe(["a:x:view", "c:x:view"]);
    }

    [Fact]
    public void ChangePermissionScope_Changed_RaisesTheVersion()
    {
        var grant = NewGrant();

        grant.ChangePermissionScope(["a:x:view"], []);

        grant.PermissionVersion.ShouldBe(1);
    }

    [Fact]
    public void ChangePermissionScope_NothingChanges_KeepsTheVersion()
    {
        var grant = NewGrant();
        grant.ChangePermissionScope(["a:x:view"], []);

        grant.ChangePermissionScope(["a:x:view"], ["z:x:view"]);

        grant.PermissionVersion.ShouldBe(1);
    }

    [Fact]
    public void SetPermissionBoundary_Changed_RaisesTheVersionOnce()
    {
        var grant = NewGrant();

        grant.SetPermissionBoundary(true);
        grant.SetPermissionBoundary(true);

        grant.PermissionBoundaryEnabled.ShouldBeTrue();
        grant.PermissionVersion.ShouldBe(1);
    }
}
