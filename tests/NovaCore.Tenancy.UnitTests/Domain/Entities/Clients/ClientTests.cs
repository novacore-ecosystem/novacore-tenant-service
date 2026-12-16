using NovaCore.Tenancy.Domain.Entities.Apps;
using NovaCore.Tenancy.Domain.Entities.TenantApps;
using NovaCore.Tenancy.Domain.Enums;

namespace NovaCore.Tenancy.UnitTests.Domain.Entities.Clients;

public sealed class ClientTests
{
    [Fact]
    public void AppClient_Create_IsActiveWithGeneratedKey()
    {
        var client = AppClient.Create(Guid.CreateVersion7(), "root site");

        client.IsUsable(DateTime.UtcNow).ShouldBeTrue();
        client.PublicKey.Value.Length.ShouldBe(64);
    }

    [Fact]
    public void TenantAppClient_Create_RequiresTenantApp()
        => Should.Throw<Exception>(() => TenantAppClient.Create(
            Guid.Empty,
            "admin"));

    [Fact]
    public void Revoke_StopsUsageAndKeepsReason()
    {
        var client = TenantAppClient.Create(Guid.CreateVersion7(), "admin");

        client.Revoke(ClientRevocationReason.Superseded);

        client.IsUsable(DateTime.UtcNow).ShouldBeFalse();
        client.RevokedReason.ShouldBe(ClientRevocationReason.Superseded);
    }

    [Fact]
    public void IsUsable_AfterExpiry_IsFalse()
    {
        var client = AppClient.Create(
            Guid.CreateVersion7(),
            "site",
            DateTime.UtcNow.AddMinutes(1));

        client.IsUsable(DateTime.UtcNow.AddMinutes(2)).ShouldBeFalse();
    }

    [Fact]
    public void Create_WithoutName_Throws()
        => Should.Throw<Exception>(() => AppClient.Create(
            Guid.CreateVersion7(),
            " "));
}
