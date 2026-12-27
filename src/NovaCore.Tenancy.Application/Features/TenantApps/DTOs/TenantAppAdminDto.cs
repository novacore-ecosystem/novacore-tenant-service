namespace NovaCore.Tenancy.Application.Features.TenantApps.DTOs;

public sealed record TenantAppAdminDto(
    Guid Id,
    string Email,
    string Name,
    string Status);
