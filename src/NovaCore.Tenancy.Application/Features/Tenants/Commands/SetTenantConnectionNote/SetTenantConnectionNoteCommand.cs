namespace NovaCore.Tenancy.Application.Features.Tenants.Commands.SetTenantConnectionNote;

public sealed record SetTenantConnectionNoteCommand(
    Guid TenantId,
    string ServiceCode,
    string Name,
    string? Note) : ICommand;
