using NovaCore.Tenancy.Domain.Tenants.ValueObjects;

namespace NovaCore.Tenancy.Application.Features.Tenants.Commands.PatchTenantStorage;

public sealed record PatchTenantStorageCommand(
    Guid Id,
    StorageSettings Patch) : ICommand;
