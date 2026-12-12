using NovaCore.Tenancy.Application.Features.TenantApps.DTOs;

namespace NovaCore.Tenancy.Application.Features.TenantApps.Commands.CreateTenantAppClient;

public sealed record CreateTenantAppClientCommand(
    Guid TenantAppId,
    string Name,
    DateTime? ExpiresAt) : ICommand<TenantAppClientCreatedDto>;
