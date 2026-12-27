namespace NovaCore.Tenancy.Application.Features.TenantApps.Commands.CreateTenantAppAdmin;

public sealed record CreateTenantAppAdminCommand(
    Guid TenantAppId,
    string Email,
    string Name) : ICommand<Guid>;
