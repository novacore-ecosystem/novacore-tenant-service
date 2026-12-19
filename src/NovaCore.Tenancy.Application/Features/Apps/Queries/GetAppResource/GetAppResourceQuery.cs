using NovaCore.Tenancy.Application.Features.Common;

namespace NovaCore.Tenancy.Application.Features.Apps.Queries.GetAppResource;

public sealed record GetAppResourceQuery(
    Guid Id,
    string? Language) : IQuery<ResourceDto>;
