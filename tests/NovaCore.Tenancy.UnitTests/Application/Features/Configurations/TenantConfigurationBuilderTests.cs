using NovaCore.Tenancy.Application.Abstractions.Security;
using NovaCore.Tenancy.Application.Features.Configurations.Common;
using NovaCore.Tenancy.Application.Features.Configurations.DTOs;
using NovaCore.Tenancy.Domain.Tenants.Enums;

namespace NovaCore.Tenancy.UnitTests.Application.Features.Configurations;

public sealed class TenantConfigurationBuilderTests
{
    private readonly TenantConfigurationBuilder _builder;

    public TenantConfigurationBuilderTests()
    {
        var protector = Substitute.For<ITenantSecretProtector>();
        protector.Unprotect(Arg.Any<string>()).Returns(call => call.Arg<string>());
        protector.ProtectForDistribution(Arg.Any<string>()).Returns(call => call.Arg<string>());
        _builder = new TenantConfigurationBuilder(protector);
    }

    private static TenantConfigurationSourceDto Source(
        StoredConnectionDto[] overrides,
        StoredConnectionDto[] templates) => new(
            Guid.CreateVersion7(),
            "acme",
            "Acme",
            TenantStatus.Active,
            1,
            overrides,
            templates,
            [],
            false,
            []);

    [Fact]
    public void Build_TenantConnectionReplacesTheTemplateOfTheSameProviderWhateverItsName()
    {
        var source = Source(
            [new("Main Db", DataProvider.PostgreSql, "Host=own")],
            [new("default", DataProvider.PostgreSql, "Host=template;Database={serviceKey}_{tenantKey}")]);

        var document = _builder.Build("chat-service", source);

        var connection = document.Connections.ShouldHaveSingleItem();
        connection.EncryptedValue.ShouldBe("Host=own");
    }

    [Fact]
    public void Build_NoTenantConnection_FallsBackToTheTemplateWithPlaceholdersFilled()
    {
        var source = Source(
            [],
            [new("default", DataProvider.PostgreSql, "Database={serviceKey}_{tenantKey}")]);

        var document = _builder.Build("chat-service", source);

        document.Connections.ShouldHaveSingleItem()
            .EncryptedValue.ShouldBe("Database=chat-service_acme");
    }

    [Fact]
    public void Build_TwoTenantConnectionsOfOneProvider_KeepsOnlyOne()
    {
        var source = Source(
            [
                new("b", DataProvider.PostgreSql, "Host=b"),
                new("a", DataProvider.PostgreSql, "Host=a"),
            ],
            []);

        var document = _builder.Build("chat-service", source);

        document.Connections.ShouldHaveSingleItem()
            .EncryptedValue.ShouldBe("Host=a");
    }

    [Fact]
    public void Build_ExposesThePermissionScopeAsReservedSettings()
    {
        var source = Source([], []) with
        {
            PermissionBoundaryEnabled = true,
            PermissionKeys = ["a:b:view"],
            Settings = [new StoredSettingDto("Permissions:Boundary:Enabled", "false", false, false)],
        };

        var document = _builder.Build("account-service", source);

        var enabled = document.Settings.Single(x => x.Key == "Permissions:Boundary:Enabled");
        var keys = document.Settings.Single(x => x.Key == "Permissions:Boundary:Keys");
        enabled.Value.ShouldBe("true");
        keys.Value.ShouldBe("[\"a:b:view\"]");
    }
}
