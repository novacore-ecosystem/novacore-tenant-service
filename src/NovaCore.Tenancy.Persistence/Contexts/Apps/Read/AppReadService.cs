using NovaCore.BuildingBlock.Persistence;
using NovaCore.Tenancy.Application.Abstractions.Persistence.Apps;
using NovaCore.Tenancy.Application.Features.Apps.DTOs;
using NovaCore.Tenancy.Persistence.Engine;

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
                app.Revision,
                app.Metadata.ToJson(),
                [.. app.Resources.Select(x => x.LanguageCode?.Value)]);
    }

    public Task<bool> IsCodeTakenAsync(
        AppCode code,
        CancellationToken ct = default)
        => dbContext.Apps.AnyAsync(x => x.Code == code, ct);
}
