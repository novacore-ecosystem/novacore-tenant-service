using NovaCore.BuildingBlock.Domain.ValueObjects;
using NovaCore.Tenancy.Application.Abstractions.Persistence.Apps;
using NovaCore.Tenancy.Application.Features.Common;

namespace NovaCore.Tenancy.Application.Features.Apps.Queries.GetAppResource;

public sealed class GetAppResourceHandler(
    IAppReadService readService) : IQueryHandler<GetAppResourceQuery, ResourceDto>
{
    public async Task<ResourceDto> Handle(
        GetAppResourceQuery request,
        CancellationToken ct = default)
    {
        var language = string.IsNullOrWhiteSpace(request.Language)
            ? null
            : LanguageCode.Create(request.Language);

        return await readService.GetResourceAsync(request.Id, language, ct);
    }
}
