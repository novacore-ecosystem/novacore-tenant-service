namespace NovaCore.Tenancy.Application.Features.TenantApps.Commands.GrantTenantApp;

public sealed record GrantTenantAppCommand(
    Guid TenantId,
    Guid AppId,
    DateTime? ExpiresAt) : ICommand<Guid>;
