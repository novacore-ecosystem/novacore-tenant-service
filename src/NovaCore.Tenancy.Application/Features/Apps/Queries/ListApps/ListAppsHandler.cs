using NovaCore.Tenancy.Application.Abstractions.Persistence.Apps;
using NovaCore.Tenancy.Application.Features.Apps.DTOs;

namespace NovaCore.Tenancy.Application.Features.Apps.Queries.ListApps;

public sealed class ListAppsHandler(
    IAppReadService appReadService) : IQueryHandler<ListAppsQuery, AppListItemDto[]>
{
    public async Task<AppListItemDto[]> Handle(
        ListAppsQuery request,
        CancellationToken ct = default)
    {
        return await appReadService.ListAsync(ct);
    }
}
