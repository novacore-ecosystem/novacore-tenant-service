using NovaCore.Tenancy.Application.Features.Apps.DTOs;
using NovaCore.Tenancy.Domain.ValueObjects;

namespace NovaCore.Tenancy.Application.Abstractions.Persistence.Apps;

public interface IAppReadService
{
    /// <summary>
    /// Lists every app.
    /// </summary>
    /// <returns>A collection of apps ordered by code</returns>
    Task<AppListItemDto[]> ListAsync(CancellationToken ct = default);

    /// <summary>
    /// Gets an app with its settings and the languages it has content for.
    /// </summary>
    /// <param name="id">App id</param>
    /// <returns>The app, or null</returns>
    Task<AppDetailDto?> GetDetailAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Whether a code is taken.
    /// </summary>
    /// <param name="code">App code</param>
    /// <returns>True when taken</returns>
    Task<bool> IsCodeTakenAsync(
        AppCode code,
        CancellationToken ct = default);
}
