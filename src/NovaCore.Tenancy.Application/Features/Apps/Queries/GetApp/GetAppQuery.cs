using NovaCore.Tenancy.Application.Features.Apps.DTOs;

namespace NovaCore.Tenancy.Application.Features.Apps.Queries.GetApp;

public sealed record GetAppQuery(Guid Id) : IQuery<AppDetailDto>;
