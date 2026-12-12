namespace NovaCore.Tenancy.Application.Features.Apps.Commands.RemoveAppResource;

public sealed record RemoveAppResourceCommand(
    Guid Id,
    string? Language) : ICommand;
