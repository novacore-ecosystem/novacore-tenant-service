using NovaCore.Tenancy.Domain.ValueObjects;

namespace NovaCore.Tenancy.Application.Abstractions.Persistence.Services;

public interface IServiceReadService
{
    /// <summary>
    /// Finds the id of an active service.
    /// </summary>
    /// <param name="code">Service code</param>
    /// <returns>The id, or null</returns>
    Task<Guid?> FindActiveIdAsync(
        ServiceCode code,
        CancellationToken ct = default);
}
