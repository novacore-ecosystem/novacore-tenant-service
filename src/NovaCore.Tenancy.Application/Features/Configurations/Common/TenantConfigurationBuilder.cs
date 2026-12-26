using System.Text.Json;
using NovaCore.Tenancy.Application.Abstractions.Security;
using NovaCore.Tenancy.Application.Features.Configurations.DTOs;
using NovaCore.BuildingBlock.Contract.Tenants.Cache;

namespace NovaCore.Tenancy.Application.Features.Configurations.Common;

/// <summary>
/// Merges stored configuration of a tenant into the document a service reads
/// </summary>
/// <remarks>
/// A checked tenant connection wins over the service template of its provider; a service setting wins over a global one.
/// </remarks>
public sealed class TenantConfigurationBuilder(
    ITenantSecretProtector secretProtector)
{
    private const string _tenantPlaceholder = "{tenantKey}";
    private const string _servicePlaceholder = "{serviceKey}";

    /// <summary>
    /// Builds the document
    /// </summary>
    /// <param name="serviceCode">Service code</param>
    /// <param name="source">Stored configuration</param>
    /// <returns>The document</returns>
    public TenantConfigurationDocument Build(
        string serviceCode,
        TenantConfigurationSourceDto source)
        => new(
            source.TenantId,
            source.TenantCode,
            source.Name,
            (int)source.Status,
            source.Version,
            BuildConnections(serviceCode, source),
            BuildSettings(source));

    /// <summary>
    /// Resolves one connection per provider
    /// </summary>
    /// <param name="serviceCode">Service code</param>
    /// <param name="source">Stored configuration</param>
    /// <returns>A collection of connections</returns>
    private TenantConnectionDocument[] BuildConnections(
        string serviceCode,
        TenantConfigurationSourceDto source)
    {
        // The name only labels a connection; a tenant connection replaces the template of its provider
        var overrides = source.Overrides
            .GroupBy(x => x.Provider)
            .Select(group => group
                .OrderBy(x => x.Name, StringComparer.Ordinal)
                .First())
            .ToArray();
        var overridden = overrides
            .Select(x => x.Provider)
            .ToHashSet();

        var fromTemplates = source.Templates
            .Where(x => !overridden.Contains(x.Provider))
            .GroupBy(x => x.Provider)
            .Select(group => group
                .OrderBy(x => x.Name, StringComparer.Ordinal)
                .First())
            .Select(x => ToDocument(
                x,
                secretProtector
                    .Unprotect(x.CipherText)
                    .Replace(
                        _tenantPlaceholder,
                        source.TenantCode,
                        StringComparison.Ordinal)
                    .Replace(
                        _servicePlaceholder,
                        serviceCode,
                        StringComparison.Ordinal)));

        var fromOverrides = overrides
            .Select(x => ToDocument(
                x,
                secretProtector.Unprotect(x.CipherText)));

        return [.. fromOverrides, .. fromTemplates];
    }

    /// <summary>
    /// Resolves one value per setting key
    /// </summary>
    /// <param name="source">Stored configuration</param>
    /// <returns>A collection of settings</returns>
    private TenantSettingDocument[] BuildSettings(TenantConfigurationSourceDto source)
    {
        var stored = source.Settings
            .Where(x => !TenantPermissionSettingKeys.IsReserved(x.Key))
            .GroupBy(x => x.Key, StringComparer.OrdinalIgnoreCase)
            .Select(group => group
                .OrderByDescending(x => x.IsServiceSpecific)
                .First())
            .Select(x => new TenantSettingDocument(
                x.Key,
                x.IsSecret
                    ? secretProtector.ProtectForDistribution(
                        secretProtector.Unprotect(x.Value))
                    : x.Value,
                x.IsSecret))
            .ToArray();

        return [.. stored, .. BuildPermissionSettings(source)];
    }

    /// <summary>
    /// Turns the permission scope of each app into reserved settings
    /// </summary>
    /// <param name="source">Stored configuration</param>
    /// <returns>A collection of settings</returns>
    private static TenantSettingDocument[] BuildPermissionSettings(TenantConfigurationSourceDto source)
        => [.. source.PermissionScopes.SelectMany(scope => new TenantSettingDocument[]
        {
            new TenantSettingDocument(
                TenantPermissionSettingKeys.BoundaryEnabled(scope.AppId),
                scope.BoundaryEnabled ? "true" : "false",
                false),
            new TenantSettingDocument(
                TenantPermissionSettingKeys.BoundaryKeys(scope.AppId),
                JsonSerializer.Serialize(scope.PermissionKeys),
                false),
            new TenantSettingDocument(
                TenantPermissionSettingKeys.Version(scope.AppId),
                scope.Version.ToString(),
                false),
        })];

    /// <summary>
    /// Encrypts a resolved connection for consumers
    /// </summary>
    /// <param name="connection">Stored connection</param>
    /// <param name="connectionString">Resolved connection string</param>
    /// <returns>The connection</returns>
    private TenantConnectionDocument ToDocument(
        StoredConnectionDto connection,
        string connectionString)
        => new(
            connection.Name,
            (int)connection.Provider,
            secretProtector.ProtectForDistribution(connectionString));
}
