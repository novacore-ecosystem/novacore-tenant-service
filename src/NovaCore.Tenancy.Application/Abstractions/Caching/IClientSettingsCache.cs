using NovaCore.Tenancy.Application.Features.Bootstrap.DTOs;

namespace NovaCore.Tenancy.Application.Abstractions.Caching;

public interface IClientSettingsCache
{
    /// <summary>
    /// Caches the settings of a client.
    /// </summary>
    /// <param name="clientKey">Public key of the client</param>
    /// <param name="document">Settings document</param>
    Task SetAsync(
        string clientKey,
        ClientSettingsDocument document,
        CancellationToken ct = default);

    /// <summary>
    /// Drops the settings of a client.
    /// </summary>
    /// <param name="clientKey">Public key of the client</param>
    Task RemoveAsync(
        string clientKey,
        CancellationToken ct = default);
}
