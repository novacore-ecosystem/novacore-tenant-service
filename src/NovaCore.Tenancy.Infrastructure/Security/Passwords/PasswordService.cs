using Microsoft.AspNetCore.Identity;

using NovaCore.Tenancy.Application.Abstractions.Security;

namespace NovaCore.Tenancy.Infrastructure.Security.Passwords;

public sealed class PasswordService : IPasswordService
{
    private static readonly object _user = new();

    private readonly PasswordHasher<object> _hasher = new();

    public string Hash(string password) => _hasher.HashPassword(_user, password);

    public bool Verify(
        string passwordHash,
        string password)
        => _hasher.VerifyHashedPassword(
            _user,
            passwordHash,
            password) != PasswordVerificationResult.Failed;
}
