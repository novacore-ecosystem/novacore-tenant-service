using NovaCore.Tenancy.Domain.Tenants.Enums;

namespace NovaCore.Tenancy.Application.Features.Tenants.Commands.SetTenantStatus;

public sealed record SetTenantStatusCommand(
    Guid Id,
    TenantStatus Status) : ICommand;
