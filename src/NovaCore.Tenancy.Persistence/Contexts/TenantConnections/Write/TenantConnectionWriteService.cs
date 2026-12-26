using NovaCore.BuildingBlock.Application.Exceptions;
using NovaCore.Tenancy.Application.Abstractions.Persistence.TenantConnections;
using NovaCore.Tenancy.Domain.Common;
using NovaCore.Tenancy.Domain.Clients.Enums;
using NovaCore.Tenancy.Domain.TenantApps.Enums;
using NovaCore.Tenancy.Domain.Tenants.Enums;
using NovaCore.Tenancy.Domain.Bootstrap.Enums;
using NovaCore.Tenancy.Persistence.Contexts.TenantConnections.Repositories;

namespace NovaCore.Tenancy.Persistence.Contexts.TenantConnections.Write;

public sealed class TenantConnectionWriteService(
    ITenantConnectionRepository repository)
    : ITenantConnectionWriteService, IPersistenceService
{
    public async Task SetAsync(
        Guid tenantId,
        Guid serviceId,
        ConnectionName name,
        DataProvider provider,
        EncryptedValue value,
        CancellationToken ct = default)
    {
        var existing = await repository.GetAsync(
            x => x.TenantId == tenantId && x.ServiceId == serviceId && x.Name == name,
            ct);
        if (existing is not null)
        {
            existing.Repoint(provider, value);
            return;
        }

        await repository.AddAsync(
            TenantConnection.Create(
                tenantId,
                serviceId,
                name,
                provider,
                value),
            ct);
    }

    public async Task SetNoteAsync(
        Guid tenantId,
        Guid serviceId,
        ConnectionName name,
        string? note,
        CancellationToken ct = default)
    {
        var connection = await repository.GetAsync(
            x => x.TenantId == tenantId && x.ServiceId == serviceId && x.Name == name,
            ct)
            ?? throw new NotFoundException("Connection", name.Value);

        connection.ChangeNote(note);
    }

    public async Task RecordCheckAsync(
        Guid connectionId,
        ConnectionCheckStatus status,
        DateTime checkedAt,
        string? error,
        CancellationToken ct = default)
    {
        var connection = await repository.GetAsync(
            x => x.Id == connectionId,
            ct)
            ?? throw new NotFoundException("Connection", connectionId);

        connection.RecordCheck(status, checkedAt, error);
    }
}
