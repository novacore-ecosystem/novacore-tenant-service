namespace NovaCore.Tenancy.Application.Features.TenantApps.Commands.SetTenantAppNote;

public sealed record SetTenantAppNoteCommand(
    Guid Id,
    string? Note) : ICommand;
