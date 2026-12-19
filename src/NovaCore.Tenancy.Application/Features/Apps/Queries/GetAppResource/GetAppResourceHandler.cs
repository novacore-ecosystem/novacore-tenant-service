using NovaCore.Tenancy.Application.Abstractions.Persistence.Apps;
using NovaCore.Tenancy.Application.Features.Common;

namespace NovaCore.Tenancy.Application.Features.Apps.Queries.GetAppResource;

public sealed class GetAppResourceHandler(
    IAppReadService readService,
    LanguageResolver languageResolver) : IQueryHandler<GetAppResourceQuery, ResourceDto>
{
    public async Task<ResourceDto> Handle(
        GetAppResourceQuery request,
        CancellationToken ct = default)
    {
        var ownerDefault = await readService.GetDefaultLanguageAsync(request.Id, ct);
        var language = languageResolver.Resolve(request.AcceptLanguage, ownerDefault);

        return await readService.GetResourceAsync(request.Id, language, ct);
    }
}
