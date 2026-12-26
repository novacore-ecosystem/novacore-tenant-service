namespace NovaCore.Tenancy.Application.Features.TenantApps.Commands.CreateTenantAppFirstAdmin;

public sealed record CreateTenantAppFirstAdminCommand(
    Guid TenantAppId,
    string Email,
    string Name) : ICommand<Guid>;
