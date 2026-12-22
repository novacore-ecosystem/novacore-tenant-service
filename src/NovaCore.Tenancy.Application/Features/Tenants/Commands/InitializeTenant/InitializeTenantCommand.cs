namespace NovaCore.Tenancy.Application.Features.Tenants.Commands.InitializeTenant;

public sealed record InitializeTenantCommand(Guid TenantId) : ICommand;
