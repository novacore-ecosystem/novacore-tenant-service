namespace NovaCore.Tenancy.Application.Features.TenantApps.Commands.RemoveTenantAppResource;

public sealed record RemoveTenantAppResourceCommand(
    Guid Id,
    string? Language) : ICommand;
