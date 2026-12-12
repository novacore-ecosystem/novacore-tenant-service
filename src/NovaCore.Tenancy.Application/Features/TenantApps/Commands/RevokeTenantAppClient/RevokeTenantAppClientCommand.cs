namespace NovaCore.Tenancy.Application.Features.TenantApps.Commands.RevokeTenantAppClient;

public sealed record RevokeTenantAppClientCommand(Guid Id) : ICommand;
