namespace NovaCore.Tenancy.Application.Features.Auth.Commands.Login;

public sealed record LoginCommand(
    string Username,
    string Password) : ICommand<LoginResult>;
