using NovaCore.Tenancy.Application.Features.Common;
using NovaCore.Tenancy.Application.Abstractions.Persistence.Apps;
using NovaCore.Tenancy.Application.Features.Apps.DTOs;

namespace NovaCore.Tenancy.Persistence.Contexts.Apps.Read;

public sealed class AppReadService(
    TenancyDbContext dbContext) : IAppReadService, IPersistenceService
{
    public async Task<AppListItemDto[]> ListAsync(
        CancellationToken ct = default)
    {
        var apps = await dbContext.Apps
            .AsNoTracking()
            .ToListAsync(ct);

        return [.. apps
            .OrderBy(x => x.Code.Value, StringComparer.Ordinal)
            .Select(x => new AppListItemDto(
                x.Id,
                x.Code.Value,
                x.Name,
                x.IsActive,
                x.IsSystem,
                x.CreatedAt,
                x.Revision))];
    }

    public async Task<AppDetailDto?> GetDetailAsync(
        Guid id,
        CancellationToken ct = default)
    {
        var app = await dbContext.Apps
            .AsNoTracking()
            .Include(x => x.Resources)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        return app is null
            ? null
            : new AppDetailDto(
                app.Id,
                app.Code.Value,
                app.Name,
                app.Description,
                app.IsActive,
                app.IsSystem,
                app.CreatedAt,
                app.Revision,
                app.Metadata.ToJson(),
                [.. app.Resources.Select(x => x.LanguageCode?.Value)]);
    }

    public async Task<string?> GetDefaultLanguageAsync(
        Guid id,
        CancellationToken ct = default)
    {
        var app = await dbContext.Apps
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        return app?.Metadata.Language?.DefaultLanguage;
    }

    public async Task<ResourceDto> GetResourceAsync(
        Guid id,
        LanguageCode language,
        CancellationToken ct = default)
    {
        var resources = await dbContext.AppResources
            .AsNoTracking()
            .Where(x => x.OwnerId == id
                && (x.LanguageCode == null || x.LanguageCode == language))
            .ToListAsync(ct);

        var shared = resources.FirstOrDefault(x => x.LanguageCode is null);
        var specific = resources.FirstOrDefault(x => x.LanguageCode is not null);

        return new ResourceDto(
            language.Value,
            specific?.ConfigurationJson ?? "{}",
            specific?.DictionaryJson ?? "{}",
            shared?.ConfigurationJson ?? "{}",
            shared?.DictionaryJson ?? "{}");
    }

    public Task<bool> IsCodeTakenAsync(
        AppCode code,
        CancellationToken ct = default)
        => dbContext.Apps.AnyAsync(x => x.Code == code, ct);
}
