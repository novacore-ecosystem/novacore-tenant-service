using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using NovaCore.BuildingBlock.Application.Abstractions.Security;
using NovaCore.BuildingBlock.Caching.Redis.DependencyInjection;
using NovaCore.BuildingBlock.Infrastructure.Extensions;
using NovaCore.BuildingBlock.Infrastructure.Security;
using NovaCore.BuildingBlock.Infrastructure.Security.Encryption;
using NovaCore.Tenancy.Application.Abstractions.Accounts;
using NovaCore.Tenancy.Application.Abstractions.Caching;
using NovaCore.Tenancy.Infrastructure.Accounts;
using NovaCore.Tenancy.Infrastructure.Messaging;
using NovaCore.Tenancy.Application.Abstractions.Security;
using NovaCore.Tenancy.Infrastructure.Caching;
using NovaCore.Tenancy.Infrastructure.Security.Encryption;
using NovaCore.Tenancy.Infrastructure.Security.Jwt;

namespace NovaCore.Tenancy.Infrastructure;

public static class DependencyInjection
{
    private const string _serviceName = "tenancy-service";

    /// <summary>
    /// Registers external concerns of the API
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddAppLogger()
            .AddRedisCache(options => configuration
                .GetSection("Redis")
                .Bind(options))
            .AddSecurity(configuration)
            .AddTokenIssuing(configuration)
            .AddConfigurationCache(configuration)
            .AddAccountProvisioning(configuration)
            .AddMessaging(configuration, _serviceName);

        return services;
    }

    /// <summary>
    /// Registers the call to the account service that prepares the accounts of a tenant app
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddAccountProvisioning(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddOptions<AccountProvisioningOptions>()
            .Bind(configuration.GetSection("AccountProvisioning"))
            .PostConfigure(options =>
            {
                // Services share one key unless this call has its own
                if (string.IsNullOrWhiteSpace(options.ServiceKey))
                    options.ServiceKey = configuration["ServiceAccess:ApiKey"] ?? string.Empty;
            });
        services.AddSingleton<IAccountProvisioning, AccountProvisioningClient>();

        return services;
    }

    /// <summary>
    /// Registers Kafka and the outbox so a tool outside the API can queue events
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    public static IServiceCollection AddEventMessaging(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddMessaging(configuration, _serviceName);

        return services;
    }

    /// <summary>
    /// Registers secret encryption and password hashing
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    public static IServiceCollection AddSecurity(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddOptions<EncryptionSettings>()
            .Bind(configuration.GetSection(EncryptionSettings.Section))
            .Validate(
                IsComplete,
                "Encryption needs ActiveKeyId, its entry in Keys and DistributionKey, as base64 256-bit keys.")
            .ValidateOnStart();

        services.AddSingleton<ITenantSecretProtector, SecretProtector>();
        services.AddSingleton<ISecretProtector>(provider => provider.GetRequiredService<ITenantSecretProtector>());
        services.AddPasswordService();

        return services;
    }

    /// <summary>
    /// Registers operator token issuing
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddTokenIssuing(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddOptions<JwtSettings>()
            .Bind(configuration.GetSection(JwtSettings.Section))
            .Validate(
                HasSigningSettings,
                "Jwt needs SecretKey of at least 32 characters, Issuer and Audience.")
            .ValidateOnStart();
        services.AddSingleton<IAccessTokenIssuer, JwtAccessTokenIssuer>();

        return services;
    }

    /// <summary>
    /// Registers the shared configuration cache
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddConfigurationCache(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<TenantCacheSettings>(
            configuration.GetSection(TenantCacheSettings.Section));
        services.AddScoped<ITenantConfigurationCache, TenantConfigurationCache>();
        services.AddScoped<IClientSettingsCache, ClientSettingsCache>();
        services.AddHostedService<ClientSettingsWarmup>();

        return services;
    }

    /// <summary>
    /// Whether the signing settings are complete
    /// </summary>
    /// <param name="settings">JWT settings</param>
    /// <returns>True when complete</returns>
    private static bool HasSigningSettings(JwtSettings settings)
        => settings.SecretKey.Length >= 32
            && !string.IsNullOrWhiteSpace(settings.Issuer)
            && !string.IsNullOrWhiteSpace(settings.Audience);

    /// <summary>
    /// Whether every required key is present and usable
    /// </summary>
    /// <param name="settings">Encryption settings</param>
    /// <returns>True when usable</returns>
    private static bool IsComplete(EncryptionSettings settings)
        => settings.Keys.TryGetValue(settings.ActiveKeyId, out var activeKey)
            && IsKey(activeKey)
            && IsKey(settings.DistributionKey);

    /// <summary>
    /// Whether the text is a base64 key of the right size
    /// </summary>
    /// <param name="value">Base64 text</param>
    /// <returns>True when usable</returns>
    private static bool IsKey(string value)
    {
        Span<byte> buffer = stackalloc byte[SecretCipher.KeySize + 1];

        return Convert.TryFromBase64String(
            value,
            buffer,
            out var written) && written == SecretCipher.KeySize;
    }
}
