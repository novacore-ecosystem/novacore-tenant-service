using NovaCore.Tenancy.Domain.Enums;

namespace NovaCore.Tenancy.Application.Features.Tenants.Commands.SetTenantConnection;

public sealed record SetTenantConnectionCommand(
    Guid TenantId,
    string ServiceCode,
    string Name,
    DataProvider Provider,
    string ConnectionString) : ICommand;
