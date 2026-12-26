using NovaCore.Tenancy.Domain.Clients.Enums;

namespace NovaCore.Tenancy.Application.Features.TenantApps.DTOs;

public sealed record TenantAppClientListItemDto(
    Guid Id,
    string Name,
    string PublicKey,
    ClientStatus Status,
    DateTime? ExpiresAt);
