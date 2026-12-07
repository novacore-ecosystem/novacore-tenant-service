using NovaCore.Tenancy.Domain.Entities.Tenants;
using NovaCore.Tenancy.Domain.Enums;
using NovaCore.Tenancy.Domain.ValueObjects;

namespace NovaCore.Tenancy.UnitTests.Domain.Entities.Tenants;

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
}
