using NovaCore.Tenancy.Application.Features.Bootstrap.DTOs;
using NovaCore.Tenancy.Domain.ValueObjects;

namespace NovaCore.Tenancy.Application.Abstractions.Persistence.Bootstrap;

public interface IBootstrapReadService
{
    /// <summary>
    /// Reads the levels an app client sees, from the app down to the client.
    /// </summary>
    /// <param name="clientKey">Key the client presents</param>
    /// <param name="now">Moment to judge validity</param>
    /// <returns>The levels, or null when the key is unknown or anything above it is not usable</returns>
    Task<BootstrapLayerDto[]?> FindLayersAsync(
        ClientPublicKey clientKey,
        DateTime now,
        CancellationToken ct = default);
}
