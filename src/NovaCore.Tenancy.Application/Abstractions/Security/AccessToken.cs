namespace NovaCore.Tenancy.Application.Abstractions.Security;

public sealed record AccessToken(
    string Value,
    DateTime ExpiresAt);
