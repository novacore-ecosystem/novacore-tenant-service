namespace NovaCore.Tenancy.Application.Features.Apps.Commands.UpdateApp;

public sealed record UpdateAppCommand(
    Guid Id,
    string Name,
    string? Description,
    bool IsActive) : ICommand;
