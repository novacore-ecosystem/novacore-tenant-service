using System.Collections.Concurrent;

using Grpc.Core;
using Grpc.Net.ClientFactory;

using Microsoft.Extensions.Options;

using NovaCore.BuildingBlock.Application.Abstractions.Services;
using NovaCore.BuildingBlock.MultiTenancy;
using NovaCore.Tenancy.Contracts.Configuration;
using NovaCore.Tenancy.Contracts.Grpc;
using NovaCore.Tenancy.Contracts.Security;

namespace NovaCore.Tenancy.Client;

// TEMP-BB: move to NovaCore.BuildingBlock.MultiTenancy (remote catalog)
/// <summary>
/// Reads configuration from the shared cache and asks the catalog on a miss.
/// </summary>
/// <remarks>
/// Never writes the cache, so a cached value survives a catalog outage until it expires.
/// </remarks>
public sealed class TenantDocumentReader(
    ICacheService cacheService,
    GrpcClientFactory clientFactory,
    IOptions<TenantCatalogSettings> settings,
    IOptions<MultiTenancyOptions> multiTenancy)
{
    private readonly ConcurrentDictionary<Guid, string> _codes = new();

    /// <summary>
    /// Gets the document of a tenant by code.
    /// </summary>
    /// <param name="tenantCode">Tenant code</param>
    /// <returns>The document, or null when unknown</returns>
    public async Task<TenantConfigurationDocument?> FindByCodeAsync(
        string tenantCode,
        CancellationToken ct = default)
    {
        var code = tenantCode.Trim().ToLowerInvariant();

        return await FindCachedAsync(code, ct)
            ?? await FetchAsync(
                new GetTenantConfigurationRequest { TenantCode = code },
                ct);
    }

    /// <summary>
    /// Gets the document of a tenant by id.
    /// </summary>
    /// <param name="tenantId">Tenant id</param>
    /// <returns>The document, or null when unknown</returns>
    public async Task<TenantConfigurationDocument?> FindByIdAsync(
        Guid tenantId,
        CancellationToken ct = default)
        => _codes.TryGetValue(tenantId, out var code)
            ? await FindByCodeAsync(code, ct)
            : await FetchAsync(
                new GetTenantConfigurationRequest { TenantId = tenantId.ToString() },
                ct);

    /// <summary>
    /// Lists documents of every tenant, always from the catalog.
    /// </summary>
    /// <returns>A collection of documents</returns>
    public async Task<IReadOnlyList<TenantConfigurationDocument>> ListAsync(
        CancellationToken ct = default)
    {
        var reply = await CreateClient().ListTenantConfigurationsAsync(
            new ListTenantConfigurationsRequest { ServiceCode = multiTenancy.Value.ServiceName },
            CreateHeaders(),
            cancellationToken: ct);

        return [.. reply.Tenants.Select(ToDocument)];
    }

    /// <summary>
    /// Decrypts a distributed secret.
    /// </summary>
    /// <param name="cipherText">Encrypted value</param>
    /// <returns>The plain value</returns>
    public string Decrypt(string cipherText)
        => SecretCipher.Decrypt(cipherText, SecretCipher.ParseKey(settings.Value.DistributionKey));

    /// <summary>
    /// Reads the shared cache, ignoring outdated documents.
    /// </summary>
    /// <param name="tenantCode">Tenant code</param>
    /// <returns>The document, or null on a miss</returns>
    private async Task<TenantConfigurationDocument?> FindCachedAsync(
        string tenantCode,
        CancellationToken ct = default)
    {
        var document = await cacheService.GetAsync<TenantConfigurationDocument>(
            TenantCacheKeys.Configuration(multiTenancy.Value.ServiceName, tenantCode),
            ct);
        if (document is null) return null;

        var version = await cacheService.GetAsync<int?>(TenantCacheKeys.Version(tenantCode), ct);
        if (document.Version < version) return null;

        _codes[document.TenantId] = document.TenantCode;

        return document;
    }

    /// <summary>
    /// Asks the catalog, which also refreshes the shared cache.
    /// </summary>
    /// <param name="request">Tenant to get</param>
    /// <returns>The document, or null when unknown</returns>
    private async Task<TenantConfigurationDocument?> FetchAsync(
        GetTenantConfigurationRequest request,
        CancellationToken ct = default)
    {
        request.ServiceCode = multiTenancy.Value.ServiceName;

        try
        {
            var reply = await CreateClient().GetTenantConfigurationAsync(
                request,
                CreateHeaders(),
                cancellationToken: ct);
            var document = ToDocument(reply);
            _codes[document.TenantId] = document.TenantCode;

            return document;
        }
        catch (RpcException ex) when (ex.StatusCode is StatusCode.NotFound or StatusCode.InvalidArgument)
        {
            return null;
        }
    }

    /// <summary>
    /// Creates a client over a managed channel.
    /// </summary>
    /// <returns>The client</returns>
    private TenantCatalog.TenantCatalogClient CreateClient()
        => clientFactory.CreateClient<TenantCatalog.TenantCatalogClient>(nameof(TenantCatalog));

    /// <summary>
    /// Builds the headers of a call.
    /// </summary>
    /// <returns>The headers</returns>
    private Metadata CreateHeaders() => new() { { ServiceAccessHeaders.ApiKey, settings.Value.ApiKey } };

    /// <summary>
    /// Maps a reply to the cached form.
    /// </summary>
    /// <param name="reply">Catalog reply</param>
    /// <returns>The document</returns>
    private static TenantConfigurationDocument ToDocument(TenantConfigurationReply reply)
        => new(
            Guid.Parse(reply.TenantId),
            reply.TenantCode,
            reply.Name,
            reply.Status,
            reply.Version,
            [.. reply.Connections.Select(x => new TenantConnectionDocument(
                x.Name,
                x.Provider,
                x.EncryptedValue))],
            [.. reply.Settings.Select(x => new TenantSettingDocument(
                x.Key,
                x.Value,
                x.IsSecret))]);
}
