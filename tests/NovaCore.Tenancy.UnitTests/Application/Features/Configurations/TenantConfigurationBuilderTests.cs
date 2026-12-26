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
    public void Build_ExposesThePermissionScopeOfEachAppAsReservedSettings()
    {
        var appId = Guid.NewGuid();
        var source = Source([], []) with
        {
            PermissionScopes = [new AppPermissionScopeDto(appId, true, ["a:b:view"], 3)],
            Settings = [new StoredSettingDto($"Permissions:{appId:D}:Boundary:Enabled", "false", false, false)],
        };

        var document = _builder.Build("account-service", source);

        document.Settings.Single(x => x.Key == $"Permissions:{appId:D}:Boundary:Enabled").Value.ShouldBe("true");
        document.Settings.Single(x => x.Key == $"Permissions:{appId:D}:Boundary:Keys").Value.ShouldBe("[\"a:b:view\"]");
        document.Settings.Single(x => x.Key == $"Permissions:{appId:D}:Version").Value.ShouldBe("3");
    }
}
