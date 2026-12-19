using NovaCore.Tenancy.Application.Abstractions.Persistence.TenantApps;
using NovaCore.Tenancy.Application.Features.Common;

namespace NovaCore.Tenancy.Application.Features.TenantApps.Queries.GetTenantAppResource;

public sealed class GetTenantAppResourceHandler(
    ITenantAppReadService readService,
    LanguageResolver languageResolver) : IQueryHandler<GetTenantAppResourceQuery, ResourceDto>
{
    public async Task<ResourceDto> Handle(
        GetTenantAppResourceQuery request,
        CancellationToken ct = default)
    {
        var ownerDefault = await readService.GetDefaultLanguageAsync(request.Id, ct);
        var language = languageResolver.Resolve(request.AcceptLanguage, ownerDefault);

        return await readService.GetResourceAsync(request.Id, language, ct);
    }
}
