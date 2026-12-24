using NovaCore.Tenancy.Application.Features.Tenants.Common;
using NovaCore.Tenancy.Domain.Common;
using NovaCore.Tenancy.Domain.Clients.Enums;
using NovaCore.Tenancy.Domain.TenantApps.Enums;
using NovaCore.Tenancy.Domain.Tenants.Enums;
using NovaCore.Tenancy.Domain.Bootstrap.Enums;

namespace NovaCore.Tenancy.Application.Features.Tenants.Commands.SetTenantConnection;

public sealed record SetTenantConnectionCommand(
    Guid TenantId,
    string ServiceCode,
    string Name,
    DataProvider Provider,
    string? ConnectionString,
    ConnectionPartsInput? Parts = null) : ICommand;
