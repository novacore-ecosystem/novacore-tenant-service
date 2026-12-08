using NovaCore.BuildingBlock.Infrastructure.Security.Jwt;

namespace NovaCore.Tenancy.Infrastructure.Security.Jwt;

public sealed class JwtSettings : JwtSettingBase
{
    /// <summary>Configuration section name.</summary>
    public const string Section = "Jwt";

    /// <summary>Lifetime of an access token.</summary>
    public int AccessTokenExpirationMinutes { get; set; } = 60;
}
