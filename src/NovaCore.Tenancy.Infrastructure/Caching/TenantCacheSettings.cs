namespace NovaCore.Tenancy.Infrastructure.Caching;

public sealed class TenantCacheSettings
{
    /// <summary>Configuration section name.</summary>
    public const string Section = "TenantCache";

    /// <summary>How long a configuration document stays cached.</summary>
    public TimeSpan Ttl { get; set; } = TimeSpan.FromHours(12);
}
