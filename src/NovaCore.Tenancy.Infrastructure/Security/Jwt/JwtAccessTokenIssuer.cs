using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

using NovaCore.BuildingBlock.SharedKernel.Constants;
using NovaCore.BuildingBlock.SharedKernel.Security;
using NovaCore.Tenancy.Application.Abstractions.Security;
using NovaCore.Tenancy.Domain.Entities.Operators;

namespace NovaCore.Tenancy.Infrastructure.Security.Jwt;

/// <summary>
/// Issues operator tokens that other services can validate with the shared settings.
/// </summary>
/// <remarks>
/// Temporary: goes away once the auth service issues operator tokens.
/// </remarks>
public sealed class JwtAccessTokenIssuer(IOptions<JwtSettings> options) : IAccessTokenIssuer
{
    private readonly JwtSettings _settings = options.Value;

    /// <summary>
    /// Issues a signed token.
    /// </summary>
    /// <param name="account">Operator</param>
    /// <returns>Token and its expiry</returns>
    public AccessToken Issue(Operator account)
    {
        var expiresAt = DateTime.UtcNow.AddMinutes(_settings.AccessTokenExpirationMinutes);
        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.SecretKey)),
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            _settings.Issuer,
            _settings.Audience,
            BuildClaims(account),
            expires: expiresAt,
            signingCredentials: credentials);

        return new AccessToken(new JwtSecurityTokenHandler().WriteToken(token), expiresAt);
    }

    /// <summary>
    /// Describes the operator as claims.
    /// </summary>
    /// <param name="account">Operator</param>
    /// <returns>A collection of claims</returns>
    private static List<Claim> BuildClaims(Operator account)
    {
        List<Claim> claims =
        [
            new(JwtRegisteredClaimNames.Jti, Guid.CreateVersion7().ToString()),
            new(ClaimTypes.NameIdentifier, account.Id.ToString()),
            new(ClaimTypes.Name, account.Username),
            new(ClaimTypes.Email, account.Email.Value),
        ];

        if (!account.IsRoot) return claims;

        claims.Add(new(ClaimTypes.Role, AppRoleConstant.Root));
        claims.Add(new(AppClaimTypes.IsRoot, bool.TrueString));
        claims.Add(new(AppClaimTypes.Permission, Permissions.Root));

        return claims;
    }
}
