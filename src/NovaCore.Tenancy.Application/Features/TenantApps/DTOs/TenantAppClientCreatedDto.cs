namespace NovaCore.Tenancy.Application.Features.TenantApps.DTOs;

public sealed record TenantAppClientCreatedDto(
    Guid Id,
    string PublicKey);
