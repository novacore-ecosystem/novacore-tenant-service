namespace NovaCore.Tenancy.Application.Features.Tenants.Commands.ResetTenantStorage;

public sealed record ResetTenantStorageCommand(Guid Id) : ICommand;
