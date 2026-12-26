using NovaCore.BuildingBlock.Application.Abstractions.Security;
using NovaCore.BuildingBlock.Application.Abstractions.Services;
using NovaCore.BuildingBlock.Application.Exceptions;
using NovaCore.BuildingBlock.Contract.Tenants.Events;
using NovaCore.BuildingBlock.Messaging.Outbox.Publishing;
using NovaCore.Tenancy.Application.Abstractions.Persistence.TenantConnections;
using NovaCore.Tenancy.Application.Abstractions.Persistence.Tenants;
using NovaCore.Tenancy.Application.Features.Tenants.Commands.InitializeTenant;
using NovaCore.Tenancy.Application.Features.Tenants.DTOs;
using NovaCore.Tenancy.Application.Features.Tenants.Queries.ListTenantConnections;

namespace NovaCore.Tenancy.UnitTests.Application.Features.Tenants;

public sealed class TenantConnectionsHandlersTests
{
    private readonly Guid _tenantId = Guid.CreateVersion7();
    private readonly ITenantReadService _tenants = Substitute.For<ITenantReadService>();
    private readonly ITenantConnectionReadService _connections = Substitute.For<ITenantConnectionReadService>();
    private readonly ISecretProtector _protector = Substitute.For<ISecretProtector>();
    private readonly IEventOutbox _outbox = Substitute.For<IEventOutbox>();
    private readonly ICurrentUserService _user = Substitute.For<ICurrentUserService>();

    public TenantConnectionsHandlersTests()
    {
        _protector.Unprotect("cipher").Returns("Host=db;Password=secret1234");
        _user.GetCorrelationId().Returns("corr");
    }

    private void GivenTenant() => _tenants
        .GetDetailAsync(_tenantId, Arg.Any<CancellationToken>())
        .Returns(new TenantDetailDto(
            _tenantId,
            "acme",
            "Acme",
            null,
            null,
            TenantStatus.Active,
            1,
            DateTime.UtcNow,
            DateTime.UtcNow));

    private void GivenConnections(params ConnectionCheckStatus?[] statuses) => _connections
        .ListAsync(_tenantId, Arg.Any<CancellationToken>())
        .Returns(statuses
            .Select((status, i) => new TenantConnectionRow(
                $"svc{i}",
                "default",
                DataProvider.PostgreSql,
                "cipher",
                null,
                status,
                null,
                null))
            .ToArray());

    [Fact]
    public async Task List_MasksTheConnectionString()
    {
        GivenTenant();
        GivenConnections(ConnectionCheckStatus.Succeeded);
        var handler = new ListTenantConnectionsHandler(_tenants, _connections, _protector);

        var items = await handler.Handle(new ListTenantConnectionsQuery(_tenantId));

        var item = items.ShouldHaveSingleItem();
        item.MaskedValue.ShouldBe("***234");
        item.MaskedValue.ShouldNotContain("Host");
    }

    [Fact]
    public async Task List_UnknownTenant_ThrowsNotFound()
    {
        var handler = new ListTenantConnectionsHandler(_tenants, _connections, _protector);

        await Should.ThrowAsync<NotFoundException>(() => handler.Handle(new ListTenantConnectionsQuery(_tenantId)));
    }

    private InitializeTenantHandler NewInitializeHandler() => new(_tenants, _connections, _outbox, _user);

    [Fact]
    public async Task Initialize_AllChecksPassed_PublishesTheEvent()
    {
        GivenTenant();
        GivenConnections(ConnectionCheckStatus.Succeeded, ConnectionCheckStatus.Succeeded);

        await NewInitializeHandler().Handle(new InitializeTenantCommand(_tenantId));

        var call = _outbox.ReceivedCalls().ShouldHaveSingleItem();
        var published = call.GetArguments()[0].ShouldBeOfType<TenantInitializeRequestedIntegrationEvent>();
        published.TenantId.ShouldBe(_tenantId);
        published.TenantKey.ShouldBe("acme");
    }

    [Theory]
    [InlineData(null)]
    [InlineData(ConnectionCheckStatus.Failed)]
    public async Task Initialize_UncheckedOrFailedConnection_Conflicts(ConnectionCheckStatus? status)
    {
        GivenTenant();
        GivenConnections(ConnectionCheckStatus.Succeeded, status);

        await Should.ThrowAsync<ConflictException>(() => NewInitializeHandler().Handle(new InitializeTenantCommand(_tenantId)));

        _outbox.ReceivedCalls().ShouldBeEmpty();
    }

    [Fact]
    public async Task Initialize_NoConnections_Conflicts()
    {
        GivenTenant();
        GivenConnections();

        await Should.ThrowAsync<ConflictException>(() => NewInitializeHandler().Handle(new InitializeTenantCommand(_tenantId)));
    }
}
