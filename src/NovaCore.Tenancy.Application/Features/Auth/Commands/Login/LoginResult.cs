namespace NovaCore.Tenancy.Application.Features.Auth.Commands.Login;

public sealed record LoginResult(
    string AccessToken,
    DateTime ExpiresAt);
