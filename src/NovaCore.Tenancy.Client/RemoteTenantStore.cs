using Microsoft.Extensions.Options;

using NovaCore.BuildingBlock.MultiTenancy;
using NovaCore.Tenancy.Contracts.Configuration;

namespace NovaCore.Tenancy.Client;

// TEMP-BB: move to NovaCore.BuildingBlock.MultiTenancy (remote catalog)
/// <summary>
/// Tenant store backed by the central catalog.
/// </summary>
/// <remarks>
/// The selected connection is keyed by the service name; the others by "service:connection".
/// </remarks>
public sealed class RemoteTenantStore(
    TenantDocumentReader reader,
    IOptions<TenantCatalogSettings> settings,
    IOptions<MultiTenancyOptions> multiTenancy) : ITenantStore
{
    public async Task<TenantConfiguration?> FindByIdAsync(
        Guid id,
        CancellationToken ct = default)
        => ToConfiguration(await reader.FindByIdAsync(id, ct));

    public async Task<TenantConfiguration?> FindByKeyAsync(
        string key,
        CancellationToken ct = default)
        => ToConfiguration(await reader.FindByCodeAsync(key, ct));

    public async Task<IReadOnlyList<TenantConfiguration>> ListAsync(CancellationToken ct = default)
    {
        var documents = await reader.ListAsync(ct);

        return [.. documents.Select(x => ToConfiguration(x)!)];
    }

    /// <summary>
    /// Maps a document, decrypting its connections.
    /// </summary>
    /// <param name="document">Configuration document</param>
    /// <returns>The tenant, or null when there is no document</returns>
    private TenantConfiguration? ToConfiguration(TenantConfigurationDocument? document)
    {
        if (document is null) return null;

        var serviceName = multiTenancy.Value.ServiceName;
        var connectionStrings = document.Connections.ToDictionary(
            x => x.Name.Equals(settings.Value.ConnectionName, StringComparison.OrdinalIgnoreCase)
                ? serviceName
                : $"{serviceName}:{x.Name}",
            x => reader.Decrypt(x.EncryptedValue),
            StringComparer.OrdinalIgnoreCase);

        return new TenantConfiguration
        {
            Id = document.TenantId,
            Key = document.TenantCode,
            Name = document.Name,
            Status = (TenantStatus)document.Status,
            Version = document.Version,
            ConnectionStrings = connectionStrings,
        };
    }
}
