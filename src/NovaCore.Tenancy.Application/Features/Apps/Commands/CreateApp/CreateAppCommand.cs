namespace NovaCore.Tenancy.Application.Features.Apps.Commands.CreateApp;

public sealed record CreateAppCommand(
    string Code,
    string Name,
    string? Description) : ICommand<Guid>;
