namespace NovaCore.Tenancy.Application.Features.TenantApps.Commands.SetTenantAppResource;

public sealed record SetTenantAppResourceCommand(
    Guid Id,
    string? Language,
    string? ConfigurationJson,
    string? DictionaryJson) : ICommand;
