using NovaCore.BuildingBlock.Application.Exceptions;
using NovaCore.Tenancy.Application.Abstractions.Persistence.TenantApps;
using NovaCore.Tenancy.Application.Features.TenantApps.DTOs;
using NovaCore.Tenancy.Application.Features.TenantApps.Queries.ListTenantAppClients;
using NovaCore.Tenancy.Domain.Clients.Enums;

namespace NovaCore.Tenancy.UnitTests.Application.Features.TenantApps;

public sealed class ListTenantAppClientsHandlerTests
{
    private readonly ITenantAppReadService _reads = Substitute.For<ITenantAppReadService>();
    private readonly ListTenantAppClientsHandler _handler;

    public ListTenantAppClientsHandlerTests()
    {
        _handler = new ListTenantAppClientsHandler(_reads);
    }

    [Fact]
    public async Task UnknownTenantApp_IsNotFound()
    {
        _reads
            .GetDetailAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
            .Returns((TenantAppDetailDto?)null);

        await Should.ThrowAsync<NotFoundException>(
            () => _handler.Handle(new ListTenantAppClientsQuery(Guid.NewGuid())));
    }

    [Fact]
    public async Task KnownTenantApp_ReturnsItsClients()
    {
        var id = Guid.NewGuid();
        var detail = new TenantAppDetailDto(
            id,
            Guid.NewGuid(),
            Guid.NewGuid(),
            "crm",
            default,
            null,
            1,
            "{}",
            [],
            null);
        TenantAppClientListItemDto[] clients =
        [
            new(Guid.NewGuid(), "admin site", "key", ClientStatus.Active, null),
        ];
        _reads.GetDetailAsync(id, Arg.Any<CancellationToken>()).Returns(detail);
        _reads.ListClientsAsync(id, Arg.Any<CancellationToken>()).Returns(clients);

        var result = await _handler.Handle(new ListTenantAppClientsQuery(id));

        result.ShouldBe(clients);
    }
}
