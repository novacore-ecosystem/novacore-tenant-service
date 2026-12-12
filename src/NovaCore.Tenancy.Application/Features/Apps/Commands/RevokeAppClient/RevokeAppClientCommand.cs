namespace NovaCore.Tenancy.Application.Features.Apps.Commands.RevokeAppClient;

public sealed record RevokeAppClientCommand(Guid Id) : ICommand;
