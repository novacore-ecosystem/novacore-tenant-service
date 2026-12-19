using NovaCore.BuildingBlock.Domain.ValueObjects;
using NovaCore.Tenancy.Application.Abstractions.Persistence.TenantApps;
using NovaCore.Tenancy.Application.Features.Common;

namespace NovaCore.Tenancy.Application.Features.TenantApps.Queries.GetTenantAppResource;

public sealed class GetTenantAppResourceHandler(
    ITenantAppReadService readService) : IQueryHandler<GetTenantAppResourceQuery, ResourceDto>
{
    public async Task<ResourceDto> Handle(
        GetTenantAppResourceQuery request,
        CancellationToken ct = default)
    {
        var language = string.IsNullOrWhiteSpace(request.Language)
            ? null
            : LanguageCode.Create(request.Language);

        return await readService.GetResourceAsync(request.Id, language, ct);
    }
}
