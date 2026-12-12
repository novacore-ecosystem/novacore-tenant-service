using NovaCore.Tenancy.Application.Features.Apps.DTOs;

namespace NovaCore.Tenancy.Application.Features.Apps.Queries.ListApps;

public sealed record ListAppsQuery : IQuery<AppListItemDto[]>;
