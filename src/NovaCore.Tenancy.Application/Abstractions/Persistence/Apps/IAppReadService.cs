using NovaCore.BuildingBlock.Domain.ValueObjects;
using NovaCore.Tenancy.Application.Features.Common;
using NovaCore.Tenancy.Application.Features.Apps.DTOs;

namespace NovaCore.Tenancy.Application.Abstractions.Persistence.Apps;

public interface IAppReadService
{
    /// <summary>
    /// Lists every app
    /// </summary>
    /// <returns>A collection of apps ordered by code</returns>
    Task<AppListItemDto[]> ListAsync(CancellationToken ct = default);

    /// <summary>
    /// Gets an app with its settings and the languages it has content for
    /// </summary>
    /// <param name="id">App id</param>
    /// <returns>The app, or null</returns>
    Task<AppDetailDto?> GetDetailAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Whether a code is taken
    /// </summary>
    /// <param name="code">App code</param>
    /// <returns>True when taken</returns>
    /// <summary>
    /// Reads the content stored at this level for a language
    /// </summary>
    /// <param name="id">App id</param>
    /// <param name="language">Language to read</param>
    /// <returns>The content; empty objects when nothing is stored</returns>
    /// <summary>
    /// Reads the default language that applies to the owner
    /// </summary>
    /// <param name="id">Owner id</param>
    /// <returns>The language set at the owner or above it, or null</returns>
    Task<string?> GetDefaultLanguageAsync(
        Guid id,
        CancellationToken ct = default);

    Task<ResourceDto> GetResourceAsync(
        Guid id,
        LanguageCode language,
        CancellationToken ct = default);

    Task<bool> IsCodeTakenAsync(
        AppCode code,
        CancellationToken ct = default);
}
